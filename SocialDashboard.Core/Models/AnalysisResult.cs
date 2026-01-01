using System;

namespace SocialDashboard.Core.Models;

public class AnalysisResult
{
    public string Summary { get; set; } = string.Empty;
    public UrgencyLevel Urgency { get; set; }
    public List<string> Topics { get; set; } = new();
    public string SuggestedPersonaId { get; set; } = string.Empty;
    public List<string> RelatedMessageIds { get; set; } = new();
}
