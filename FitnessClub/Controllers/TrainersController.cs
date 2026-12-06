namespace FitnessClub.Api.Controllers;

[ApiController, Route("api/trainers"), Authorize]
public class TrainersController(ITrainerService service) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<List<TrainerResponseDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id}")] public async Task<ActionResult<TrainerResponseDto>> Get(string id) => Ok(await service.GetByIdAsync(id));

    // ---- ЛР5: бізнес-ендпойнти ----
    [HttpGet("stats")]
    public async Task<ActionResult<TrainerStatsDto>> GetStats() => Ok(await service.GetStatsAsync());

    [HttpGet("top")]
    public async Task<ActionResult<TrainerResponseDto>> GetTopPaid([FromQuery] string? specialization) =>
        Ok(await service.GetTopPaidAsync(specialization));

    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<TrainerResponseDto>> Create(CreateTrainerDto dto)
    {
        var created = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}"), Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<TrainerResponseDto>> Update(string id, UpdateTrainerDto dto) =>
        Ok(await service.UpdateAsync(id, dto));

    [HttpDelete("{id}"), Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(string id) { await service.DeleteAsync(id); return NoContent(); }
}
