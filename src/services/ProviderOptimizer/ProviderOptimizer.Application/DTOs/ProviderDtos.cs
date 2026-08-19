namespace Asisya.ProviderOptimizer.Application.DTOs;

public record OptimizeProviderRequestDto(
    string AssistanceRequestId,
    string ServiceType,
    double ClientLatitude,
    double ClientLongitude,
    double SearchRadiusKm = 25.0
);

public record ProviderResponseDto(
    Guid ProviderId,
    string Name,
    string Phone,
    string ServiceType,
    double DistanceKm,
    int EstimatedEtaMinutes,
    double Rating,
    double OptimizationScore,
    DateTime AssignedAt,
    Guid? CaseId = null,
    string? CaseNumber = null,
    bool NotificationSent = true
);

public record AvailableProviderDto(
    Guid ProviderId,
    string Name,
    string Phone,
    string ServiceType,
    double Latitude,
    double Longitude,
    bool IsAvailable,
    double Rating
);

public record CreateProviderRequestDto(
    string Name,
    string Phone,
    string ServiceType,
    double Latitude,
    double Longitude,
    double Rating = 5.0
);

public record UpdateProviderRequestDto(
    string Name,
    string Phone,
    string ServiceType,
    double Latitude,
    double Longitude,
    double Rating,
    bool IsAvailable
);

public record ProviderDetailResponseDto(
    Guid ProviderId,
    string Name,
    string Phone,
    string ServiceType,
    double Latitude,
    double Longitude,
    bool IsAvailable,
    double Rating,
    DateTime CreatedAt,
    DateTime? LastAssignedAt
);

public record CaseStatusLogDto(
    Guid Id,
    string Status,
    string? Notes,
    DateTime Timestamp
);

public record AssistanceCaseResponseDto(
    Guid CaseId,
    string CaseNumber,
    string AssistanceRequestId,
    Guid ProviderId,
    string ProviderName,
    string ProviderPhone,
    string ServiceType,
    double ClientLatitude,
    double ClientLongitude,
    double DistanceKm,
    int EstimatedEtaMinutes,
    string Status,
    bool NotificationSent,
    DateTime NotificationSentAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? CompletedAt,
    IEnumerable<CaseStatusLogDto> StatusLogs
);

public record UpdateCaseStatusRequestDto(
    string Status,
    string? Notes
);
