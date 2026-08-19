using Asisya.ProviderOptimizer.Application.Commands;
using Asisya.ProviderOptimizer.Application.DTOs;
using Asisya.ProviderOptimizer.Application.Queries;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Asisya.ProviderOptimizer.Api.Controllers;

[ApiController]
[Authorize] // Requires valid JWT Bearer token
[Route("api/v1/[controller]")]
public class ProviderOptimizerController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<OptimizeProviderRequestDto> _validator;
    private readonly ILogger<ProviderOptimizerController> _logger;

    public ProviderOptimizerController(
        IMediator mediator,
        IValidator<OptimizeProviderRequestDto> validator,
        ILogger<ProviderOptimizerController> logger)
    {
        _mediator = mediator;
        _validator = validator;
        _logger = logger;
    }

    /// <summary>
    /// Calculates and assigns the optimal provider based on multi-criteria score (ETA, Distance, Rating, Availability).
    /// </summary>
    [HttpPost("optimize")]
    [ProducesResponseType(typeof(ProviderResponseDto), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
    public async Task<IActionResult> OptimizeAndAssign(
        [FromBody] OptimizeProviderRequestDto request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(new
            {
                Message = "Validation failed for optimization request.",
                Errors = validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
            });
        }

        var result = await _mediator.Send(new OptimizeProviderCommand(request), cancellationToken);
        
        if (result == null)
        {
            return NotFound(new
            {
                Message = "No available providers found matching the criteria in the specified search radius.",
                SearchRadiusKm = request.SearchRadiusKm,
                ServiceType = request.ServiceType
            });
        }

        return Ok(result);
    }

    /// <summary>
    /// Returns the list of currently available providers with optional geo-spatial and service filtering.
    /// </summary>
    [HttpGet("providers/available")]
    [AllowAnonymous] // Public reading allowed for status dashboard
    [ProducesResponseType(typeof(IEnumerable<AvailableProviderDto>), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetAvailableProviders(
        [FromQuery] string? serviceType,
        [FromQuery] double? latitude,
        [FromQuery] double? longitude,
        [FromQuery] double? radiusKm,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAvailableProvidersQuery(serviceType, latitude, longitude, radiusKm), cancellationToken);
        return Ok(result);
    }
}
