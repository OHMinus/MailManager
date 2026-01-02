using SocialDashboard.Core.Interfaces;
using SocialDashboard.Core.Models;
using System;
using System.Threading.Tasks;

namespace SocialDashboard.Client.Services.MockServices;

public class MockLineProvider : INotificationProvider
{
    public Task SendNotificationAsync(string recipient, string message, UrgencyLevel urgency)
    {
        Console.WriteLine($"[LINE MOCK] To: {recipient}, Urgency: {urgency}, Message: {message}");
        return Task.CompletedTask;
    }
}
