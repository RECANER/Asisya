using Asisya.ProviderOptimizer.Application.Interfaces;
using MediatR;

namespace Asisya.ProviderOptimizer.Application.Commands;

public record DeleteProviderCommand(Guid ProviderId) : IRequest<bool>;

public class DeleteProviderCommandHandler : IRequestHandler<DeleteProviderCommand, bool>
{
    private readonly IProviderRepository _repository;

    public DeleteProviderCommandHandler(IProviderRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteProviderCommand request, CancellationToken cancellationToken)
    {
        var provider = await _repository.GetByIdAsync(request.ProviderId, cancellationToken);
        if (provider == null)
        {
            return false;
        }

        await _repository.DeleteAsync(request.ProviderId, cancellationToken);
        return true;
    }
}
