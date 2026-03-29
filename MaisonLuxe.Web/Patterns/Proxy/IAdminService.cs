using MaisonLuxe.Web.Models;

namespace MaisonLuxe.Web.Patterns.Proxy;

public interface IAdminService
{
    Task<IReadOnlyList<AppUser>> GetCustomersAsync(CancellationToken ct = default);
    Task DeleteCustomerAsync(int userId, CancellationToken ct = default);
    string GetSecretDashboardNote();
}
