namespace MyStudyMigration.Models.MultiDb;

/// <summary>
/// Entrada de auditoria armazenada em banco dedicado.
/// </summary>
public class AuditLog
{
    public long Id { get; set; }
    public string Event { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; }
    public string? Payload { get; set; }
}
