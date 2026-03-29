namespace MaisonLuxe.Web.Patterns.Singleton;

/// <summary>
/// Singleton (Lazy + thread-safe): cấu hình thương hiệu dùng chung toàn ứng dụng.
/// </summary>
public sealed class MaisonLuxeSettings
{
    private static readonly Lazy<MaisonLuxeSettings> Lazy = new(() => new MaisonLuxeSettings());

    public static MaisonLuxeSettings Instance => Lazy.Value;

    private MaisonLuxeSettings() { }

    public string SiteName => "Maison Luxe";
    public string Tagline => "Luxury & Classic";
    public string CurrencySymbol => "₫";
}
