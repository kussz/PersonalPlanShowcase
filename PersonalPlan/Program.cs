using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using PersonalPlan.Components;
using PersonalPlan.Data;
using PersonalPlan.Models;
using PersonalPlan.Services;
using PersonalPlan.Services.Importers;
using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;

var builder = WebApplication.CreateBuilder(args);
var supportedCultures = new[] { new CultureInfo("ru-RU") };
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("ru-RU");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddAntiforgery();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? $"Data Source={Path.Combine(builder.Environment.ContentRootPath, "personalplan.db")}";
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDefaultIdentity<User>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<AppDbContext>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.LoginPath = "/Account/Login";      
    options.LogoutPath = "/Account/Logout";    
    options.AccessDeniedPath = "/Account/AccessDenied"; 
});
builder.Services.AddCascadingAuthenticationState();

var proxySection = builder.Configuration.GetSection("ProxySettings");
bool useProxy = proxySection.GetValue<bool>("UseProxy");

builder.Services.AddHttpClient();

builder.Services.AddScoped<DatabaseInitializer>();
builder.Services.AddScoped<ExcelExporter>();
builder.Services.AddScoped<ExcelImportRouter>();
builder.Services.AddScoped<DataCalculator>();
builder.Services.AddScoped<ScheduleImporter>();

builder.Services.AddScoped<PlanService>();
builder.Services.AddScoped<TeacherService>();
builder.Services.AddScoped<AccountService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await initializer.InitializeAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseRequestLocalization();
app.UseAuthentication();
app.UseAuthorization();

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapPost("/Account/Logout", async (SignInManager<User> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Redirect("/");
});
app.Run();
