using System;

namespace SocialDashboard.Core.Models;

public class Message
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Source { get; set; } = string.Empty; // Gmail, Slack, Discord
    public string Sender { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string ThreadId { get; set; } = string.Empty; // For context
}
