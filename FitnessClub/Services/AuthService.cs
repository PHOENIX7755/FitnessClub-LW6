namespace FitnessClub.Api.Services;

public class AuthService(
    IUserRepository users, ITokenService tokens, IMapper mapper,
    IOptions<JwtSettings> jwt, TimeProvider time) : IAuthService
{
    public async Task<UserResponseDto> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLower();
        if (await users.GetByEmailAsync(email) != null)
            throw new ConflictException("Користувач з таким email уже існує.");

        var user = mapper.Map<User>(dto);
        user.Email = email;
        user.Role = Roles.User;
        user.PasswordHash = PasswordHasher.Hash(dto.Password);
        await users.CreateAsync(user);
        return mapper.Map<UserResponseDto>(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await users.GetByEmailAsync(dto.Email.Trim().ToLower());
        if (user == null || !PasswordHasher.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAppException("Невірний email або пароль.");
        return await IssueTokens(user);
    }

    public async Task<AuthResponseDto> RefreshAsync(RefreshDto dto)
    {
        var user = await users.GetByRefreshTokenAsync(dto.RefreshToken);
        if (user == null || user.RefreshTokenExpiry == null ||
            user.RefreshTokenExpiry <= time.GetUtcNow().UtcDateTime)
            throw new UnauthorizedAppException("Refresh token недійсний або прострочений.");
        return await IssueTokens(user);   // ротація: старий токен замінюється новим
    }

    private async Task<AuthResponseDto> IssueTokens(User user)
    {
        user.RefreshToken = tokens.GenerateRefreshToken();
        user.RefreshTokenExpiry = time.GetUtcNow().UtcDateTime.AddDays(jwt.Value.RefreshTokenDays);
        await users.UpdateAsync(user);
        return new AuthResponseDto
        {
            AccessToken = tokens.GenerateAccessToken(user),
            RefreshToken = user.RefreshToken,
            RefreshTokenExpiry = user.RefreshTokenExpiry.Value
        };
    }
}
