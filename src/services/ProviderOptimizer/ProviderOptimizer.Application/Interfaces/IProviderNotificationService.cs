using Asisya.ProviderOptimizer.Domain.Entities;

namespace Asisya.ProviderOptimizer.Application.Interfaces;

public interface IProviderNotificationService
{
    Task<bool> NotifyProviderAsync(Provider provider, AssistanceCase assistanceCase, CancellationToken cancellationToken = default);
}
