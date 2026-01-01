using SocialDashboard.Core.Models;
using System.Threading.Tasks;

namespace SocialDashboard.Core.Interfaces;

public interface INotificationProvider
{
    Task SendNotificationAsync(string recipient, string message, UrgencyLevel urgency);
}
