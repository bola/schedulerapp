using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;
using WellnessSpa.Admin.Blazor.Components;
using WellnessSpa.Admin.Blazor.Services;
using Serilog;

// Configure Serilog for file logging
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/wellness-spa-blazor-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Use Serilog
builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add HTTP client
builder.Services.AddHttpClient();

// Add HTTP context accessor for session-based authentication
builder.Services.AddHttpContextAccessor();

// Add local storage (still needed for some services)
builder.Services.AddBlazoredLocalStorage();

// Add authentication services
builder.Services.AddScoped<CustomAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(provider => provider.GetRequiredService<CustomAuthenticationStateProvider>());
builder.Services.AddScoped<SessionAuthenticationService>();

// Add API services
builder.Services.AddScoped<TenantService>();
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

// Add authentication and authorization with session-based auth
builder.Services.AddAuthentication()
    .AddCookie("Identity.Application", options => 
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/access-denied";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
        options.SlidingExpiration = true;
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
