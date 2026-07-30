
namespace LegalFlow.Core.Features.Courts.Commands.Models
{
    public class AddCourtCommand : IRequest<Response<string>>
    {
        //public Guid CaseId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Location { get; set; }
       
    }
}
