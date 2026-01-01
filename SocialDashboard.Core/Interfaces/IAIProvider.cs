using SocialDashboard.Core.Models;
using System.Threading.Tasks;

namespace SocialDashboard.Core.Interfaces;

public interface IAIProvider
{
    Task<AnalysisResult> AnalyzeMessageAsync(Message message, List<Message> context);
    Task<Persona> EstimatePersonaAsync(List<Message> messages);
    Task<List<Topic>> ExtractTopicsAsync(List<Message> messages);
}
