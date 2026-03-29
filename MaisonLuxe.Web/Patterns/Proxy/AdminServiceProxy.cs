using MaisonLuxe.Web.Models;

namespace MaisonLuxe.Web.Patterns.Proxy;

/// <summary>
/// Proxy: kiểm tra quyền trước khi ủy quyền cho Real subject.
/// </summary>
public class AdminServiceProxy : IAdminService
{
    private readonly IAdminService _real;
    private readonly Func<bool> _isAdmin;

    public AdminServiceProxy(IAdminService real, Func<bool> isAdmin)
    {
        _real = real;
        _isAdmin = isAdmin;
    }

    private void EnsureAdmin()
    {
        if (!_isAdmin())
            throw new UnauthorizedAccessException("Chỉ quản trị viên mới được thực hiện thao tác này.");
    }

    public async Task<IReadOnlyList<AppUser>> GetCustomersAsync(CancellationToken ct = default)
    {
        EnsureAdmin();
        return await _real.GetCustomersAsync(ct);
    }

    public async Task DeleteCustomerAsync(int userId, CancellationToken ct = default)
    {
        EnsureAdmin();
        await _real.DeleteCustomerAsync(userId, ct);
    }

    public string GetSecretDashboardNote()
    {
        if (!_isAdmin())
            return "Bạn cần đăng nhập bằng tài khoản quản trị để xem ghi chú nội bộ.";
        return _real.GetSecretDashboardNote();
    }
}
