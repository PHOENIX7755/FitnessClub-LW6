namespace FitnessClub.Api.Controllers;

[ApiController, Route("api/memberships"), Authorize]
public class MembershipsController(IMembershipService service) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<List<MembershipResponseDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id}")] public async Task<ActionResult<MembershipResponseDto>> Get(string id) => Ok(await service.GetByIdAsync(id));

    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<MembershipResponseDto>> Create(CreateMembershipDto dto)
    {
        var created = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}"), Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<MembershipResponseDto>> Update(string id, UpdateMembershipDto dto) =>
        Ok(await service.UpdateAsync(id, dto));

    [HttpDelete("{id}"), Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(string id) { await service.DeleteAsync(id); return NoContent(); }
}
