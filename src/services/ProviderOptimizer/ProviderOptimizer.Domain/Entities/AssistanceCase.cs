namespace Asisya.ProviderOptimizer.Domain.Entities;

public class AssistanceCase
{
    public Guid Id { get; private set; }
    public string CaseNumber { get; private set; } = string.Empty;
    public string AssistanceRequestId { get; private set; } = string.Empty;
    public Guid ProviderId { get; private set; }
    public string ServiceType { get; private set; } = string.Empty;
    public double ClientLatitude { get; private set; }
    public double ClientLongitude { get; private set; }
    public double DistanceKm { get; private set; }
    public int EstimatedEtaMinutes { get; private set; }
    public string Status { get; private set; } = "Assigned"; // Assigned, EnRoute, Arrived, Completed, Cancelled
    public bool NotificationSent { get; private set; }
    public DateTime NotificationSentAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public Provider? Provider { get; private set; }
    private readonly List<CaseStatusLog> _statusLogs = new();
    public IReadOnlyCollection<CaseStatusLog> StatusLogs => _statusLogs.AsReadOnly();

    private AssistanceCase() { }

    public AssistanceCase(
        Guid id,
        string caseNumber,
        string assistanceRequestId,
        Guid providerId,
        string serviceType,
        double clientLatitude,
        double clientLongitude,
        double distanceKm,
        int estimatedEtaMinutes)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        CaseNumber = !string.IsNullOrWhiteSpace(caseNumber) ? caseNumber : $"CAS-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";
        AssistanceRequestId = assistanceRequestId;
        ProviderId = providerId;
        ServiceType = serviceType;
        ClientLatitude = clientLatitude;
        ClientLongitude = clientLongitude;
        DistanceKm = Math.Round(distanceKm, 2);
        EstimatedEtaMinutes = estimatedEtaMinutes;
        Status = "Assigned";
        NotificationSent = true;
        NotificationSentAt = DateTime.UtcNow;
        CreatedAt = DateTime.UtcNow;

        _statusLogs.Add(new CaseStatusLog(Guid.NewGuid(), Id, "Assigned", "Caso creado y proveedor notificado automáticamente vía Webhook/SMS"));
    }

    public void UpdateStatus(string newStatus, string? notes = null)
    {
        if (Status == "Completed" || Status == "Cancelled")
        {
            throw new InvalidOperationException($"Cannot change status of a case that is already {Status}.");
        }

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;

        if (newStatus == "Completed")
        {
            CompletedAt = DateTime.UtcNow;
        }

        _statusLogs.Add(new CaseStatusLog(Guid.NewGuid(), Id, newStatus, notes ?? $"Estado actualizado a {newStatus}"));
    }

    public void MarkNotificationSent()
    {
        NotificationSent = true;
        NotificationSentAt = DateTime.UtcNow;
    }
}
