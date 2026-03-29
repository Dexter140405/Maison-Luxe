using System.Net;
using System.Text;
using MaisonLuxe.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace MaisonLuxe.Web.Patterns.TemplateMethod;

/// <summary>
/// Template Method: khung báo cáo HTML; lớp con định nghĩa phần nội dung.
/// </summary>
public abstract class AdminReportTemplateBase
{
    public async Task<string> BuildHtmlReportAsync(MaisonLuxeDbContext db, CancellationToken ct = default)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<div class=\"report-block\">");
        sb.AppendFormat("<h2 class=\"report-title\">{0}</h2>", WebUtility.HtmlEncode(GetTitle()));
        sb.AppendLine("<div class=\"report-body\">");
        sb.Append(await CollectBodyAsync(db, ct));
        sb.AppendLine("</div>");
        sb.AppendFormat("<p class=\"report-footer\">{0}</p>", WebUtility.HtmlEncode(GetFooterNote()));
        sb.AppendLine("</div>");
        return sb.ToString();
    }

    protected abstract string GetTitle();
    protected abstract Task<string> CollectBodyAsync(MaisonLuxeDbContext db, CancellationToken ct);

    protected virtual string GetFooterNote() =>
        "";
}

public class RevenueReportGenerator : AdminReportTemplateBase
{
    protected override string GetTitle() => "Thống kê doanh thu";

    protected override async Task<string> CollectBodyAsync(MaisonLuxeDbContext db, CancellationToken ct)
    {
        var done = new[] { "Đã giao", "Hoàn tất" };
        var orders = await db.Orders.AsNoTracking()
            .Where(o => done.Contains(o.Status))
            .ToListAsync(ct);
        var total = orders.Sum(o => o.Total);
        var byMonth = orders
            .GroupBy(o => o.PlacedAtUtc.ToString("yyyy-MM"))
            .OrderBy(g => g.Key)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendFormat("<p><strong>Tổng doanh thu (đơn đã giao / hoàn tất):</strong> {0:N0} ₫</p>", total);
        sb.Append("<table class=\"table lux-table mt-3\"><thead><tr><th class=\"text-gold\" >Tháng</th><th class=\"text-gold\" > Doanh thu</th></tr></thead><tbody>");
        foreach (var g in byMonth)
        {
            var sum = g.Sum(x => x.Total);
            sb.AppendFormat("<tr><td>{0}</td><td class=\"text-end\">{1:N0} ₫</td></tr>",
                WebUtility.HtmlEncode(g.Key), sum);
        }
        sb.Append("</tbody></table>");
        if (byMonth.Count == 0)
            sb.Append("<p class=\"lux-muted\">Chưa có đơn hoàn tất để thống kê.</p>");
        return sb.ToString();
    }
}

public class OverviewReportGenerator : AdminReportTemplateBase
{
    protected override string GetTitle() => "Tổng quan hệ thống";

    protected override async Task<string> CollectBodyAsync(MaisonLuxeDbContext db, CancellationToken ct)
    {
        var pc = await db.Products.CountAsync(ct);
        var uc = await db.Users.CountAsync(ct);
        var oc = await db.Orders.CountAsync(ct);
        var pending = await db.Orders.CountAsync(o =>
            o.Status == "Đang xử lý" || o.Status == "Chờ xác nhận", ct);

        var sb = new StringBuilder();
        sb.Append("<ul class=\"list-unstyled lux-list\">");
        sb.AppendFormat("<li>Sản phẩm: <strong>{0}</strong></li>", pc);
        sb.AppendFormat("<li>Tài khoản: <strong>{0}</strong></li>", uc);
        sb.AppendFormat("<li>Đơn hàng: <strong>{0}</strong></li></ul>", oc);
        sb.AppendFormat("<p class=\"mb-0\">Đơn đang xử lý / chờ xác nhận: <strong>{0}</strong></p>", pending);
        return sb.ToString();
    }

    protected override string GetFooterNote() =>
        "";
}
