namespace FitnessClub.Api.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Trainer, TrainerResponseDto>();
        CreateMap<CreateTrainerDto, Trainer>()
            .ForMember(d => d.Id, o => o.Ignore()).ForMember(d => d.Balance, o => o.Ignore());
        CreateMap<UpdateTrainerDto, Trainer>()
            .ForMember(d => d.Id, o => o.Ignore()).ForMember(d => d.Balance, o => o.Ignore());

        CreateMap<ClientMembership, MembershipResponseDto>();
        CreateMap<CreateMembershipDto, ClientMembership>().ForMember(d => d.Id, o => o.Ignore());
        CreateMap<UpdateMembershipDto, ClientMembership>().ForMember(d => d.Id, o => o.Ignore());

        CreateMap<TrainingSession, SessionResponseDto>();

        CreateMap<User, UserResponseDto>();
        CreateMap<RegisterDto, User>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.PasswordHash, o => o.Ignore())
            .ForMember(d => d.Role, o => o.Ignore())
            .ForMember(d => d.RefreshToken, o => o.Ignore())
            .ForMember(d => d.RefreshTokenExpiry, o => o.Ignore());
    }
}
