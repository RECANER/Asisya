namespace Asisya.ProviderOptimizer.Domain.Entities;

public class CaseStatusLog
{
    public Guid Id { get; private set; }
    public Guid CaseId { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public string? Notes { get; private set; }
    public DateTime Timestamp { get; private set; }

    private CaseStatusLog() { }

    public CaseStatusLog(Guid id, Guid caseId, string status, string? notes = null)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        CaseId = caseId;
        Status = status;
        Notes = notes;
        Timestamp = DateTime.UtcNow;
    }
}
