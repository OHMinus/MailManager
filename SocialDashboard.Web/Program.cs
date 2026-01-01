using SocialDashboard.Core.Interfaces;
using SocialDashboard.Web.Components;
using SocialDashboard.Web.Services.MockServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register Core Services
builder.Services.AddScoped<IAIProvider, MockGeminiProvider>();
builder.Services.AddScoped<INotificationProvider, MockLineProvider>();
builder.Services.AddScoped<IDashboardService, MockDashboardService>();

// Register Message Providers (multiple implementations)
// We need to register them as a collection
builder.Services.AddScoped<IMessageProvider>(sp => new MockMessageProvider("Gmail"));
builder.Services.AddScoped<IMessageProvider>(sp => new MockMessageProvider("Slack"));
builder.Services.AddScoped<IMessageProvider>(sp => new MockMessageProvider("Discord"));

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
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
