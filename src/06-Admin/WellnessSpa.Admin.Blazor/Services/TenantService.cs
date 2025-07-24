using Microsoft.AspNetCore.Components;

namespace WellnessSpa.Admin.Blazor.Services;

public class TenantService
{
    private readonly NavigationManager _navigationManager;

    public TenantService(NavigationManager navigationManager)
    {
        _navigationManager = navigationManager;
    }

    public Task<string?> ExtractTenantDomainFromCurrentUrl()
    {
        try
        {
            // Use NavigationManager only - reliable in both static and interactive rendering
            var uri = new Uri(_navigationManager.Uri);
            var currentUrl = uri.Host + (uri.Port != 80 && uri.Port != 443 && uri.Port != -1 ? $":{uri.Port}" : "");
            
            if (string.IsNullOrEmpty(currentUrl))
                return Task.FromResult<string?>("localhost");

            // Remove port if present (e.g., "localhost:5000" -> "localhost")
            var hostWithoutPort = currentUrl.Split(':')[0];

            // For development localhost, return localhost (will use default tenant)
            if (hostWithoutPort.Equals("localhost", StringComparison.OrdinalIgnoreCase))
                return Task.FromResult<string?>("localhost");

            // Check if it's an IP address (contains only digits and dots)
            if (System.Net.IPAddress.TryParse(hostWithoutPort, out _))
            {
                // For IP addresses, return the full IP as tenant domain
                return Task.FromResult<string?>(hostWithoutPort);
            }
            
            // For production domains like "myspa.wellnessspa.app", extract "myspa"
            var parts = hostWithoutPort.Split('.');
            if (parts.Length > 2)
            {
                return Task.FromResult<string?>(parts[0]); // Return the subdomain part
            }

            // If no subdomain pattern detected, return the full host
            return Task.FromResult<string?>(hostWithoutPort);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error extracting tenant domain: {ex.Message}");
            return Task.FromResult<string?>("localhost"); // Fallback to localhost
        }
    }

    public Task<string> GetCurrentHostAsync()
    {
        try
        {
            // Use NavigationManager only - reliable in both static and interactive rendering
            var uri = new Uri(_navigationManager.Uri);
            var currentUrl = uri.Host + (uri.Port != 80 && uri.Port != 443 && uri.Port != -1 ? $":{uri.Port}" : "");
            
            return Task.FromResult(currentUrl ?? "localhost:5000");
        }
        catch
        {
            return Task.FromResult("localhost:5000");
        }
    }
}