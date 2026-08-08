using System;

namespace LegalFlow.Core.Features.Courts.Commands.Models
{
    public class EditCourtCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Location { get; set; }
    }
}
