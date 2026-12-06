namespace FitnessClub.Api.Controllers;

[ApiController, Route("api/sessions"), Authorize]
public class SessionsController(ITrainingService service) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<List<SessionResponseDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id}")] public async Task<ActionResult<SessionResponseDto>> Get(string id) => Ok(await service.GetByIdAsync(id));

    [HttpDelete("{id}"), Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(string id) { await service.DeleteAsync(id); return NoContent(); }

    /// <summary>Задача 1: запис на тренування.</summary>
    [HttpPost("book")]
    public async Task<ActionResult<SessionResponseDto>> Book(BookSessionRequestDto dto)
    {
        var session = await service.BookSessionAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = session.Id }, session);
    }

    /// <summary>Задача 2: розрахунок вартості.</summary>
    [HttpPost("{id}/calculate-cost")]
    public async Task<ActionResult<CostResponseDto>> CalculateCost(string id) =>
        Ok(await service.CalculateSessionCostAsync(id));

    /// <summary>Задача 3: завершення / скасування / неявка.</summary>
    [HttpPost("{id}/finish")]
    public async Task<ActionResult<FinishSessionResponseDto>> Finish(string id, FinishSessionRequestDto dto) =>
        Ok(await service.FinishSessionAsync(id, dto));
}
