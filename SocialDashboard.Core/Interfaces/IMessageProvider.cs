using SocialDashboard.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SocialDashboard.Core.Interfaces;

public interface IMessageProvider
{
    string ProviderName { get; }
    Task<List<Message>> GetMessagesAsync();
    Task SubscribeAsync(string channelOrLabel);
}
