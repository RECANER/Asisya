using Asisya.ProviderOptimizer.Application.Commands;
using Asisya.ProviderOptimizer.Application.DTOs;
using Asisya.ProviderOptimizer.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asisya.ProviderOptimizer.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ProvidersController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProvidersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets all providers in the system (Available and Unavailable).
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<ProviderDetailResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllProvidersQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Gets details of a specific provider by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ProviderDetailResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetProviderByIdQuery(id), cancellationToken);
        if (result == null) return NotFound(new { Message = $"Provider with ID {id} not found." });
        return Ok(result);
    }

    /// <summary>
    /// Creates a new provider in PostgreSQL (Admin Only).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ProviderDetailResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateProviderRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreateProviderCommand(request), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.ProviderId }, result);
    }

    /// <summary>
    /// Updates an existing provider details and availability in PostgreSQL (Admin Only).
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ProviderDetailResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProviderRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(new UpdateProviderCommand(id, request), cancellationToken);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { Message = $"Provider with ID {id} not found." });
        }
    }

    /// <summary>
    /// Deletes a provider from PostgreSQL (Admin Only).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var success = await _mediator.Send(new DeleteProviderCommand(id), cancellationToken);
        if (!success) return NotFound(new { Message = $"Provider with ID {id} not found." });
        return NoContent();
    }
}
