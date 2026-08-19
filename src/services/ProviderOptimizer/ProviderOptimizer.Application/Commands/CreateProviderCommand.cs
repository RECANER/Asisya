using Asisya.ProviderOptimizer.Application.DTOs;
using Asisya.ProviderOptimizer.Application.Interfaces;
using Asisya.ProviderOptimizer.Domain.Entities;
using FluentValidation;
using MediatR;

namespace Asisya.ProviderOptimizer.Application.Commands;

public record CreateProviderCommand(CreateProviderRequestDto ProviderData) : IRequest<ProviderDetailResponseDto>;

public class CreateProviderCommandValidator : AbstractValidator<CreateProviderCommand>
{
    public CreateProviderCommandValidator()
    {
        RuleFor(x => x.ProviderData.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ProviderData.ServiceType).NotEmpty();
        RuleFor(x => x.ProviderData.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.ProviderData.Longitude).InclusiveBetween(-180, 180);
        RuleFor(x => x.ProviderData.Rating).InclusiveBetween(1.0, 5.0);
    }
}

public class CreateProviderCommandHandler : IRequestHandler<CreateProviderCommand, ProviderDetailResponseDto>
{
    private readonly IProviderRepository _repository;

    public CreateProviderCommandHandler(IProviderRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProviderDetailResponseDto> Handle(CreateProviderCommand request, CancellationToken cancellationToken)
    {
        var dto = request.ProviderData;
        var newProvider = new Provider(
            Guid.NewGuid(),
            dto.Name,
            dto.Phone,
            dto.ServiceType,
            dto.Latitude,
            dto.Longitude,
            dto.Rating
        );

        await _repository.AddAsync(newProvider, cancellationToken);

        return new ProviderDetailResponseDto(
            newProvider.Id,
            newProvider.Name,
            newProvider.Phone,
            newProvider.ServiceType,
            newProvider.Latitude,
            newProvider.Longitude,
            newProvider.IsAvailable,
            newProvider.Rating,
            newProvider.CreatedAt,
            newProvider.LastAssignedAt
        );
    }
}
