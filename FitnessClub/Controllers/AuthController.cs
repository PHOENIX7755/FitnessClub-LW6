namespace FitnessClub.Api.Controllers;

[ApiController, Route("api/auth"), AllowAnonymous]
public class AuthController(IAuthService service) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<UserResponseDto>> Register(RegisterDto dto) =>
        StatusCode(StatusCodes.Status201Created, await service.RegisterAsync(dto));

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto) => Ok(await service.LoginAsync(dto));

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponseDto>> Refresh(RefreshDto dto) => Ok(await service.RefreshAsync(dto));
}
