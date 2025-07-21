namespace WellnessSpa.API.Controllers.Services
{
    public class TenantContext : ITenantContext
    {
        private int? _tenantId;
        private string? _subdomain;

        public int? TenantId => _tenantId;
        public string? Subdomain => _subdomain;
        public bool IsResolved => _tenantId.HasValue;

        public void SetTenant(int tenantId, string subdomain)
        {
            _tenantId = tenantId;
            _subdomain = subdomain;
        }

        public void Clear()
        {
            _tenantId = null;
            _subdomain = null;
        }
    }
}