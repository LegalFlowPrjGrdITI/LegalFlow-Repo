
namespace LegalFlow.Core.Mapping.Documents
{
    public class DocumentMappingProfile : Profile
    {
        public DocumentMappingProfile()
        {
            CreateMap<LegalFlow.Entities.Models.Document, LegalFlow.Core.Features.Documents.Queries.Results.DocumentResponse>()
                 .ForMember(d => d.DocumentCategoryName,
                     o => o.MapFrom(s => s.DocumentCategory != null ? s.DocumentCategory.Name : null));
        }
    }
}
