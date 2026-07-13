
namespace LegalFlow.Core.Mapping.Documents
{
    public class DocumentMappingProfile : Profile
    {
        public DocumentMappingProfile()
        {
            CreateMap<Document, DocumentResponse>()
                 .ForMember(d => d.DocumentCategoryName,
                     o => o.MapFrom(s => s.DocumentCategory != null ? s.DocumentCategory.Name : null));
        }
    }
}
