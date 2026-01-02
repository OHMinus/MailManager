using SocialDashboard.Core.Interfaces;
using SocialDashboard.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SocialDashboard.Client.Services.MockServices;

public class MockDashboardService : IDashboardService
{
    private readonly IEnumerable<IMessageProvider> _messageProviders;
    private readonly IAIProvider _aiProvider;
    private List<Topic> _topics = new();
    private List<Persona> _personas = new();

    public MockDashboardService(IEnumerable<IMessageProvider> messageProviders, IAIProvider aiProvider)
    {
        _messageProviders = messageProviders;
        _aiProvider = aiProvider;
    }

    public async Task<List<Message>> GetRecentMessagesAsync()
    {
        var allMessages = new List<Message>();
        foreach (var provider in _messageProviders)
        {
            allMessages.AddRange(await provider.GetMessagesAsync());
        }
        return allMessages.OrderByDescending(m => m.Timestamp).ToList();
    }

    public async Task<List<Topic>> GetTopicsAsync()
    {
        if (!_topics.Any())
        {
            var messages = await GetRecentMessagesAsync();
            _topics = await _aiProvider.ExtractTopicsAsync(messages);
        }
        return _topics;
    }

    public async Task<List<Persona>> GetPersonasAsync()
    {
        if (!_personas.Any())
        {
            var messages = await GetRecentMessagesAsync();
            _personas.Add(await _aiProvider.EstimatePersonaAsync(messages));
        }
        return _personas;
    }

    public async Task<Dictionary<string, List<Topic>>> GetTopicsByPersonaAsync()
    {
        var personas = await GetPersonasAsync();
        var topics = await GetTopicsAsync();
        // Mock distribution
        var result = new Dictionary<string, List<Topic>>();
        foreach (var persona in personas)
        {
            result[persona.Id] = topics;
        }
        return result;
    }

    public async Task RefreshDataAsync()
    {
        _topics.Clear();
        _personas.Clear();
        await GetTopicsAsync();
    }
}
