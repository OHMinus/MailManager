using SocialDashboard.Core.Interfaces;
using SocialDashboard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SocialDashboard.Client.Services.MockServices;

public class MockMessageProvider : IMessageProvider
{
    private readonly string _name;
    private readonly List<Message> _messages = new();

    public MockMessageProvider(string name)
    {
        _name = name;
        // Seed some data
        _messages.Add(new Message
        {
            Source = _name,
            Sender = "user1@example.com",
            Content = $"This is a test message from {_name}.",
            Timestamp = DateTime.UtcNow.AddMinutes(-10)
        });
    }

    public string ProviderName => _name;

    public Task<List<Message>> GetMessagesAsync()
    {
        return Task.FromResult(_messages);
    }

    public Task SubscribeAsync(string channelOrLabel)
    {
        // Mock subscription
        _messages.Add(new Message
        {
            Source = _name,
            Sender = "system",
            Content = $"Subscribed to {channelOrLabel}",
            Timestamp = DateTime.UtcNow
        });
        return Task.CompletedTask;
    }
}
