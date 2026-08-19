using Asisya.ProviderOptimizer.Application.DTOs;
using FluentValidation;

namespace Asisya.ProviderOptimizer.Application.Validators;

public class OptimizeProviderRequestValidator : AbstractValidator<OptimizeProviderRequestDto>
{
    public OptimizeProviderRequestValidator()
    {
        RuleFor(x => x.AssistanceRequestId)
            .NotEmpty().WithMessage("AssistanceRequestId cannot be empty.");

        RuleFor(x => x.ServiceType)
            .NotEmpty().WithMessage("ServiceType is required.");

        RuleFor(x => x.ClientLatitude)
            .InclusiveBetween(-90.0, 90.0).WithMessage("ClientLatitude must be between -90 and 90.");

        RuleFor(x => x.ClientLongitude)
            .InclusiveBetween(-180.0, 180.0).WithMessage("ClientLongitude must be between -180 and 180.");

        RuleFor(x => x.SearchRadiusKm)
            .GreaterThan(0).WithMessage("SearchRadiusKm must be greater than 0.")
            .LessThanOrEqualTo(100).WithMessage("SearchRadiusKm cannot exceed 100 km.");
    }
}
