using System;
using System.ComponentModel.DataAnnotations;

namespace WellnessSpa.Business.DTOs;

public class OnboardingDto
{
    [Required(ErrorMessage = "Full name is required")]
    [MinLength(2, ErrorMessage = "Name must be at least 2 characters")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password")]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Business name is required")]
    [MinLength(2, ErrorMessage = "Business name must be at least 2 characters")]
    public string BusinessName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Subdomain is required")]
    [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Subdomain can only contain lowercase letters, numbers, and hyphens")]
    public string Subdomain { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a business type")]
    public string BusinessType { get; set; } = string.Empty;

    public string SelectedPlan { get; set; } = "starter";
}

public class SubdomainCheckDto
{
    public string Subdomain { get; set; } = string.Empty;
    public bool Available { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class PlanDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public List<string> Features { get; set; } = new();
    public bool IsPopular { get; set; } = false;
}