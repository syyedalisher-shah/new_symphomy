using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SymphonyLimited.Api.DTOs;
using SymphonyLimited.Api.Services;
namespace SymphonyLimited.Api.Controllers;

// ─────────────────────────────────────────────────────────────
// § 1  PUBLIC — Student-facing endpoints (no authentication)
// ─────────────────────────────────────────────────────────────

[ApiController]
[Route("api/results")]
public sealed class ResultsController(IResultsService service) : ControllerBase
{
    [HttpGet("{rollNumber}")]
    [ProducesResponseType(typeof(ExamResultPublicDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByRollNumber(
        [FromRoute] string rollNumber,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(rollNumber))
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid roll number.",
                Detail = "Roll number cannot be empty.",
                Status = StatusCodes.Status400BadRequest,
            });

        var result = await service.GetPublicResultByRollNumberAsync(rollNumber, ct);

        if (result is null)
            return NotFound(new ProblemDetails
            {
                Title = "Result not found.",
                Detail = $"No result found for roll number '{rollNumber.ToUpperInvariant()}'. " +
                         "Please check your acknowledgement card and try again.",
                Status = StatusCodes.Status404NotFound,
            });

        return Ok(result);
    }
}


// ─────────────────────────────────────────────────────────────
// § 2  PUBLIC — Upcoming exam info (no authentication)
// ─────────────────────────────────────────────────────────────

[ApiController]
[Route("api/exams")]
public sealed class ExamsController(IResultsService service) : ControllerBase
{
    [HttpGet("upcoming")]
    [ProducesResponseType(typeof(UpcomingExamDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetUpcoming(CancellationToken ct = default)
    {
        var exam = await service.GetUpcomingExamAsync(ct);
        return exam is null ? NoContent() : Ok(exam);
    }
}


// ─────────────────────────────────────────────────────────────
// § 3  ADMIN — Results management  [Authorize] ✅ FIXED
// ─────────────────────────────────────────────────────────────

[ApiController]
[Route("api/admin/results")]
[Authorize(Roles = "Admin")]
public sealed class AdminResultsController(IResultsService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ExamResultAdminDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int examId,
        CancellationToken ct = default)
    {
        var results = await service.GetAllResultsByExamAsync(examId, ct);
        return Ok(results);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ExamResultAdminDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct = default)
    {
        var result = await service.GetResultByIdAsync(id, ct);

        return result is null
            ? NotFound(NotFoundProblem("Result", id))
            : Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ExamResultAdminDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateExamResultDto dto,
        CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            var created = await service.CreateResultAsync(dto, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Duplicate roll number.",
                Detail = ex.Message,
                Status = StatusCodes.Status409Conflict,
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Referenced exam not found.",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound,
            });
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ExamResultAdminDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateExamResultDto dto,
        CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            var updated = await service.UpdateResultAsync(id, dto, ct);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Result not found.",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound,
            });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        try
        {
            await service.DeleteResultAsync(id, ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Result not found.",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound,
            });
        }
    }

    private static ProblemDetails NotFoundProblem(string entity, int id) => new()
    {
        Title = $"{entity} not found.",
        Detail = $"{entity} with ID {id} does not exist.",
        Status = StatusCodes.Status404NotFound,
    };
}


// ─────────────────────────────────────────────────────────────
// § 4  ADMIN — Exam schedule management  [Authorize] ✅ FIXED
// ─────────────────────────────────────────────────────────────

[ApiController]
[Route("api/admin/exams")]
[Authorize(Roles = "Admin")]
public sealed class AdminExamsController(IResultsService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ExamAdminDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct = default)
        => Ok(await service.GetAllExamsAsync(ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ExamAdminDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct = default)
    {
        var exam = await service.GetExamByIdAsync(id, ct);
        return exam is null ? NotFound() : Ok(exam);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ExamAdminDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateExamDto dto,
        CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var created = await service.CreateExamAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ExamAdminDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateExamDto dto,
        CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            return Ok(await service.UpdateExamAsync(id, dto, ct));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails { Title = "Exam not found.", Detail = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        try
        {
            await service.DeleteExamAsync(id, ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails { Title = "Exam not found.", Detail = ex.Message });
        }
    }

    [HttpPatch("{id:int}/publish")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Publish(int id, CancellationToken ct = default)
    {
        try
        {
            await service.PublishExamAsync(id, ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails { Title = "Exam not found.", Detail = ex.Message });
        }
    }

    [HttpPatch("{id:int}/unpublish")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Unpublish(int id, CancellationToken ct = default)
    {
        try
        {
            await service.UnpublishExamAsync(id, ct);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails { Title = "Exam not found.", Detail = ex.Message });
        }
    }
}
