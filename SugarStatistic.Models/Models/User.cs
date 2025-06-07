using SugarStatistic.Models.Interfaces;

namespace SugarStatistic.Models.Models;

/// <summary>
/// Юзер.
/// </summary>
public class User : Entity
{
    public string Email { get; set; } = string.Empty;
    
    public string Password { get; set; } = string.Empty;
    
    public string Salt { get; set; } = string.Empty;
    
    public List<Measurement>? Measurements { get; set; }
}