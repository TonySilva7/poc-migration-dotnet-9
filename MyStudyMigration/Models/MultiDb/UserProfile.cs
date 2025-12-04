namespace MyStudyMigration.Models.MultiDb;

/// <summary>
/// Usuário armazenado em um terceiro banco (identidade/autenticação).
/// </summary>
public class UserProfile
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}
