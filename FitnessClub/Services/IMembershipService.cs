namespace FitnessClub.Api.Services;

public interface IMembershipService
{
    Task<List<MembershipResponseDto>> GetAllAsync();
    Task<MembershipResponseDto> GetByIdAsync(string id);
    Task<MembershipResponseDto> CreateAsync(CreateMembershipDto dto);
    Task<MembershipResponseDto> UpdateAsync(string id, UpdateMembershipDto dto);
    Task DeleteAsync(string id);
}
