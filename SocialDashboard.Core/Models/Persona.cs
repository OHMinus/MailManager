using System;

namespace SocialDashboard.Core.Models;

public class Persona
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Interests { get; set; } = new();
}
