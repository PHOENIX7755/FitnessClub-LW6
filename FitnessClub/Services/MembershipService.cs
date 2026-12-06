namespace FitnessClub.Api.Services;

public class MembershipService(IMembershipRepository repo, IMapper mapper) : IMembershipService
{
    public async Task<List<MembershipResponseDto>> GetAllAsync() =>
        mapper.Map<List<MembershipResponseDto>>(await repo.GetAllAsync());

    public async Task<MembershipResponseDto> GetByIdAsync(string id) =>
        mapper.Map<MembershipResponseDto>(await Load(id));

    public async Task<MembershipResponseDto> CreateAsync(CreateMembershipDto dto)
    {
        Validate(dto);
        var entity = mapper.Map<ClientMembership>(dto);
        entity.ValidFrom = TimeHelper.ToUtc(dto.ValidFrom);
        entity.ValidTo = TimeHelper.ToUtc(dto.ValidTo);
        await repo.CreateAsync(entity);
        return mapper.Map<MembershipResponseDto>(entity);
    }

    public async Task<MembershipResponseDto> UpdateAsync(string id, UpdateMembershipDto dto)
    {
        Validate(dto);
        var entity = await Load(id);
        mapper.Map(dto, entity);
        entity.ValidFrom = TimeHelper.ToUtc(dto.ValidFrom);
        entity.ValidTo = TimeHelper.ToUtc(dto.ValidTo);
        await repo.UpdateAsync(entity);
        return mapper.Map<MembershipResponseDto>(entity);
    }

    public async Task DeleteAsync(string id)
    {
        if (!await repo.DeleteAsync(id)) throw new NotFoundException($"Абонемент {id} не знайдено.");
    }

    private static void Validate(CreateMembershipDto dto)
    {
        if (dto.ValidTo <= dto.ValidFrom)
            throw new BadRequestException("ValidTo має бути пізніше за ValidFrom.");
    }

    private async Task<ClientMembership> Load(string id) =>
        await repo.GetByIdAsync(id) ?? throw new NotFoundException($"Абонемент {id} не знайдено.");
}
