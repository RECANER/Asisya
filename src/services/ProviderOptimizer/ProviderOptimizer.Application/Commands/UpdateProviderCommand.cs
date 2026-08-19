using Asisya.ProviderOptimizer.Application.DTOs;
using Asisya.ProviderOptimizer.Application.Interfaces;
using Asisya.ProviderOptimizer.Domain.ValueObjects;
using FluentValidation;
using MediatR;

namespace Asisya.ProviderOptimizer.Application.Commands;

public record UpdateProviderCommand(Guid ProviderId, UpdateProviderRequestDto ProviderData) : IRequest<ProviderDetailResponseDto>;

public class UpdateProviderCommandValidator : AbstractValidator<UpdateProviderCommand>
{
    public UpdateProviderCommandValidator()
    {
        RuleFor(x => x.ProviderId).NotEmpty();
        RuleFor(x => x.ProviderData.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ProviderData.ServiceType).NotEmpty();
        RuleFor(x => x.ProviderData.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.ProviderData.Longitude).InclusiveBetween(-180, 180);
        RuleFor(x => x.ProviderData.Rating).InclusiveBetween(1.0, 5.0);
    }
}

public class UpdateProviderCommandHandler : IRequestHandler<UpdateProviderCommand, ProviderDetailResponseDto>
{
    private readonly IProviderRepository _repository;

    public UpdateProviderCommandHandler(IProviderRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProviderDetailResponseDto> Handle(UpdateProviderCommand request, CancellationToken cancellationToken)
    {
        var provider = await _repository.GetByIdAsync(request.ProviderId, cancellationToken);
        if (provider == null)
        {
            throw new KeyNotFoundException($"Provider with ID {request.ProviderId} not found.");
        }

        var dto = request.ProviderData;
        provider.UpdateDetails(dto.Name, dto.Phone, dto.ServiceType, new GeoLocation(dto.Latitude, dto.Longitude), dto.Rating);
        
        if (dto.IsAvailable)
        {
            provider.MakeAvailable();
        }
        else
        {
            provider.AssignService();
        }

        await _repository.UpdateAsync(provider, cancellationToken);

        return new ProviderDetailResponseDto(
            provider.Id,
            provider.Name,
            provider.Phone,
            provider.ServiceType,
            provider.Latitude,
            provider.Longitude,
            provider.IsAvailable,
            provider.Rating,
            provider.CreatedAt,
            provider.LastAssignedAt
        );
    }
}
