namespace FitnessSystem.Infrastructure.Entities;

/// <summary>
/// Сущность пользователя системы
/// </summary>
public class User
{
    public int Id { get; set; }
    
    /// <summary>
    /// Полное имя пользователя
    /// </summary>
    public string FullName { get; set; } = string.Empty;
    
    /// <summary>
    /// Email пользователя
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// Роль пользователя: Admin, Trainer, Client
    /// </summary>
    public string Role { get; set; } = string.Empty;
    
    // Навигационные свойства
    public Trainer? Trainer { get; set; }
    public Client? Client { get; set; }
}
