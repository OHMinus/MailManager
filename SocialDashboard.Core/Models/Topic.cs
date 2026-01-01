using System;

namespace SocialDashboard.Core.Models;

public class Topic
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public UrgencyLevel Urgency { get; set; } = UrgencyLevel.Low;
    public List<string> RelatedTags { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
