using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;
using WellnessSpa.Admin.Blazor.Components;
using WellnessSpa.Admin.Blazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add HTTP client
builder.Services.AddHttpClient();

// Add local storage
builder.Services.AddBlazoredLocalStorage();

// Add authentication services
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationService>();

// Add API services
builder.Services.AddScoped<ApiService>();
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<StaffService>();
builder.Services.AddScoped<ServiceService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<SettingsService>();
builder.Services.AddScoped<OnboardingService>();
builder.Services.AddScoped<DashboardService>();

// Add authentication and authorization
builder.Services.AddAuthentication()
    .AddCookie("Identity.Application", options => 
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/access-denied";
    });

builder.Services.AddAuthorizationCore();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
