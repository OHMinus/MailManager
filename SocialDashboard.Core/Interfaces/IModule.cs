namespace SocialDashboard.Core.Interfaces;

public interface IModule
{
    string Name { get; }
    string Description { get; }
    void Initialize();
}
