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
public class AssistanceCasesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AssistanceCasesController> _logger;

    public AssistanceCasesController(IMediator mediator, ILogger<AssistanceCasesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Gets all active and historical assistance cases registered in PostgreSQL.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<AssistanceCaseResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllAssistanceCasesQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Gets specific assistance case details and timeline log by Case ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AssistanceCaseResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAssistanceCaseByIdQuery(id), cancellationToken);
        if (result == null) return NotFound(new { Message = $"Case {id} not found." });
        return Ok(result);
    }

    /// <summary>
    /// Updates assistance case status timeline (Assigned -> EnRoute -> Arrived -> Completed).
    /// </summary>
    [HttpPut("{id:guid}/status")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AssistanceCaseResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateCaseStatusRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(new UpdateCaseStatusCommand(id, request), cancellationToken);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error updating status for case {CaseId}", id);
            var detailMsg = ex.InnerException != null ? $"{ex.Message} -> {ex.InnerException.Message}" : ex.Message;
            return StatusCode(StatusCodes.Status500InternalServerError, new { Message = $"Error interno en servidor: {detailMsg}" });
        }
    }
}
