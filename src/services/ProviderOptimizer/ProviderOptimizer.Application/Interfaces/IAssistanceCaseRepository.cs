using Asisya.ProviderOptimizer.Domain.Entities;

namespace Asisya.ProviderOptimizer.Application.Interfaces;

public interface IAssistanceCaseRepository
{
    Task<IEnumerable<AssistanceCase>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<AssistanceCase?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(AssistanceCase assistanceCase, CancellationToken cancellationToken = default);
    Task UpdateAsync(AssistanceCase assistanceCase, CancellationToken cancellationToken = default);
}
