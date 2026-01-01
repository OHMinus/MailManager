using SocialDashboard.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SocialDashboard.Core.Interfaces;

public interface IDashboardService
{
    Task<List<Topic>> GetTopicsAsync();
    Task<List<Message>> GetRecentMessagesAsync();
    Task<List<Persona>> GetPersonasAsync();
    Task<Dictionary<string, List<Topic>>> GetTopicsByPersonaAsync();
    Task RefreshDataAsync();
}
