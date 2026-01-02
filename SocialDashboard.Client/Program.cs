using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SocialDashboard.Client;
using MudBlazor.Services;
using SocialDashboard.Core.Interfaces;
using SocialDashboard.Client.Services.MockServices;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddMudServices();

// Register Core Services
builder.Services.AddScoped<IAIProvider, MockGeminiProvider>();
builder.Services.AddScoped<INotificationProvider, MockLineProvider>();
builder.Services.AddScoped<IDashboardService, MockDashboardService>();

// Register Message Providers (multiple implementations)
builder.Services.AddScoped<IMessageProvider>(sp => new MockMessageProvider("Gmail"));
builder.Services.AddScoped<IMessageProvider>(sp => new MockMessageProvider("Slack"));
builder.Services.AddScoped<IMessageProvider>(sp => new MockMessageProvider("Discord"));

await builder.Build().RunAsync();
