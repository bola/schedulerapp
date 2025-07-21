namespace WellnessSpa.API.Controllers.Services
{
    public interface ITenantContext
    {
        int? TenantId { get; }
        string? Subdomain { get; }
        bool IsResolved { get; }
        void SetTenant(int tenantId, string subdomain);
        void Clear();
    }
}