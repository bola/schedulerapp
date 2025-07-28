using WellnessSpa.Business.DTOs;
using WellnessSpa.Business.DTOs.Common;

namespace WellnessSpa.Admin.Blazor.Services;

public class SubdomainCheckResponse
{
    public bool sucess { get; set; }
    public string? message { get; set; }
    public SubdomainCheckData data { get; set; } = new();
}

public class SubdomainCheckData
{
    public string subdomain { get; set; } = string.Empty;
    public bool available { get; set; }
    public string? reason { get; set; }
}

public class OnboardingResponse
{
    public bool Success { get; set; }
    public string TenantId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string RedirectUrl { get; set; } = string.Empty;
}

public class OnboardingService
{
    private readonly ApiService _apiService;

    public OnboardingService(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<SubdomainCheckDto?> CheckSubdomainAsync(string subdomain)
    {
        try
        {
            var response = await _apiService.GetAsync<SubdomainCheckResponse>($"/api/v1/tenants/check-subdomain/{Uri.EscapeDataString(subdomain)}");


            if (response != null)
            {
                return new SubdomainCheckDto 
                { 
                    Subdomain = response.data.subdomain, 
                    Available = response.data.available, 
                    Message = response.data.reason ?? (response.data.available ? "Available" : "Not available")
                };
            }
            return new SubdomainCheckDto { Subdomain = subdomain, Available = false, Message = "Unable to check availability" };
        }
        catch (Exception ex)
        {
            return new SubdomainCheckDto 
            { 
                Subdomain = subdomain, 
                Available = false, 
                Message = $"Connection failed: {ex.Message}. Please ensure the API server is running." 
            };
        }
    }

    public async Task<ApiResponse<OnboardingResponse>> CreateTenantAsync(OnboardingDto onboardingData)
    {
        try
        {
            var response = await _apiService.PostAsync<OnboardingResponse>("/api/v1/tenants/onboard", onboardingData);
            return response;
        }
        catch (Exception ex)
        {
            return new ApiResponse<OnboardingResponse>
            {
                Success = false,
                Data = null,
                Message = $"Connection failed: {ex.Message}. Please ensure the API server is running."
            };
        }
    }

    public async Task<List<PlanDto>> GetAvailablePlansAsync()
    {
        try
        {
            var response = await _apiService.GetAsync<List<PlanDto>>("/onboarding/plans");
            return response ?? GetDefaultPlans();
        }
        catch (Exception)
        {
            // Return default plans when API is unavailable
            return GetDefaultPlans();
        }
    }

    private List<PlanDto> GetDefaultPlans()
    {
        return new List<PlanDto>
        {
            new PlanDto
            {
                Id = "starter",
                Name = "Starter",
                Price = "Free",
                Features = new List<string>
                {
                    "Up to 3 staff members",
                    "100 bookings per month",
                    "Basic reporting",
                    "Email support"
                }
            },
            new PlanDto
            {
                Id = "professional",
                Name = "Professional",
                Price = "₦15k/mo",
                IsPopular = true,
                Features = new List<string>
                {
                    "Up to 15 staff members",
                    "Unlimited bookings",
                    "Advanced analytics",
                    "SMS notifications",
                    "Priority support"
                }
            },
            new PlanDto
            {
                Id = "enterprise",
                Name = "Enterprise",
                Price = "₦50k/mo",
                Features = new List<string>
                {
                    "Unlimited staff members",
                    "Unlimited bookings",
                    "Custom integrations",
                    "Dedicated support",
                    "White-label options"
                }
            }
        };
    }
}