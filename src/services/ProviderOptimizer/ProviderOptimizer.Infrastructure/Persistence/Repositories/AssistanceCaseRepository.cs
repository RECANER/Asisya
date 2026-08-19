using Asisya.ProviderOptimizer.Application.Interfaces;
using Asisya.ProviderOptimizer.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Asisya.ProviderOptimizer.Infrastructure.Persistence.Repositories;

public class AssistanceCaseRepository : IAssistanceCaseRepository
{
    private readonly ProviderDbContext _context;

    public AssistanceCaseRepository(ProviderDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AssistanceCase>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var cases = await _context.AssistanceCases
            .Include(c => c.StatusLogs)
            .AsNoTracking()
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);

        // Fetch providers for display
        var providerIds = cases.Select(c => c.ProviderId).Distinct().ToList();
        var providers = await _context.Providers
            .AsNoTracking()
            .Where(p => providerIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        foreach (var c in cases)
        {
            if (providers.TryGetValue(c.ProviderId, out var p))
            {
                _context.Entry(c).Reference(x => x.Provider).CurrentValue = p;
            }
        }

        return cases;
    }

    public async Task<AssistanceCase?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _context.AssistanceCases
            .Include(c => c.StatusLogs)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (item == null)
        {
            var allCases = await _context.AssistanceCases
                .Include(c => c.StatusLogs)
                .ToListAsync(cancellationToken);

            item = allCases.FirstOrDefault(c => c.Id == id || c.Id.ToString().Equals(id.ToString(), StringComparison.OrdinalIgnoreCase));
        }

        if (item != null && item.Provider == null && item.ProviderId != Guid.Empty)
        {
            var provider = await _context.Providers.AsNoTracking().FirstOrDefaultAsync(p => p.Id == item.ProviderId, cancellationToken);
            if (provider != null)
            {
                _context.Entry(item).Reference(x => x.Provider).CurrentValue = provider;
            }
        }

        return item;
    }

    public async Task AddAsync(AssistanceCase assistanceCase, CancellationToken cancellationToken = default)
    {
        await _context.AssistanceCases.AddAsync(assistanceCase, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(AssistanceCase assistanceCase, CancellationToken cancellationToken = default)
    {
        // EF Core 8 Direct Atomic Bulk Update bypassing Change Tracker concurrency exceptions
        var rowsAffected = await _context.AssistanceCases
            .Where(c => c.Id == assistanceCase.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.Status, assistanceCase.Status)
                .SetProperty(c => c.UpdatedAt, DateTime.UtcNow)
                .SetProperty(c => c.CompletedAt, assistanceCase.CompletedAt),
                cancellationToken);

        if (rowsAffected == 0)
        {
            // Fallback for Guid case-formatting differences
            var targetCase = await _context.AssistanceCases.FirstOrDefaultAsync(c => c.Id.ToString().ToLower() == assistanceCase.Id.ToString().ToLower(), cancellationToken);
            if (targetCase != null)
            {
                targetCase.UpdateStatus(assistanceCase.Status);
                await _context.SaveChangesAsync(cancellationToken);
            }
            else
            {
                throw new KeyNotFoundException($"El caso {assistanceCase.CaseNumber} no fue encontrado en PostgreSQL.");
            }
        }

        // Persist the new status log in case_status_logs
        var latestLog = assistanceCase.StatusLogs.LastOrDefault();
        if (latestLog != null)
        {
            var exists = await _context.CaseStatusLogs.AnyAsync(l => l.Id == latestLog.Id, cancellationToken);
            if (!exists)
            {
                await _context.CaseStatusLogs.AddAsync(latestLog, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
