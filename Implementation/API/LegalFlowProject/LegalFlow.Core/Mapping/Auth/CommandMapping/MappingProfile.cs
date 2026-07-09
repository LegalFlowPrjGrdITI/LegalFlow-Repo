namespace LegalFlow.Core.Mapping.Products;

public partial class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<AddUserCommand, Client>()
            .ForMember(des => des.UserName, src => src.MapFrom(opt => opt.Email));
    }
}
