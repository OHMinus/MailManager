using SocialDashboard.Core.Interfaces;
using SocialDashboard.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SocialDashboard.Client.Services.MockServices;

public class MockGeminiProvider : IAIProvider
{
    public Task<AnalysisResult> AnalyzeMessageAsync(Message message, List<Message> context)
    {
        var result = new AnalysisResult
        {
            Summary = $"Analyzed: {message.Content}",
            Urgency = message.Content.Contains("urgent") ? UrgencyLevel.High : UrgencyLevel.Low,
            Topics = new List<string> { "General", "Mock" },
            SuggestedPersonaId = "persona1"
        };
        return Task.FromResult(result);
    }

    public Task<Persona> EstimatePersonaAsync(List<Message> messages)
    {
        return Task.FromResult(new Persona
        {
            Name = "Estimated Persona",
            Description = "Based on mock data",
            Interests = new List<string> { "Coding", "AI" }
        });
    }

    public Task<List<Topic>> ExtractTopicsAsync(List<Message> messages)
    {
        return Task.FromResult(new List<Topic>
        {
            new Topic { Title = "Project Alpha", Summary = "Updates on Project Alpha", Urgency = UrgencyLevel.Medium },
            new Topic { Title = "Team Lunch", Summary = "Lunch plans", Urgency = UrgencyLevel.Low }
        });
    }
}
