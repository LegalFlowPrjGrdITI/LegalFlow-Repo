namespace LegalFlow.Entities.Models
{
    public class Document:BaseEntity
    {
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public long Size { get; set; }
        //public string? Version { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public bool IsConfidential { get; set; } = false;
        public Guid UploadedByUserId { get; set; }
        public User UploadedByUser { get; set; } = null!;
        public Guid? CaseId { get; set; }
        public Case? Case { get; set; }

         public Guid? SessionId { get; set; }
        public Session? Session { get; set; }

        public Guid? DocumentCategoryId { get; set; }
        public DocumentCategory? DocumentCategory { get; set; }

       public Guid? ConsultationId { get; set; }
        public Consultation? Consultation { get; set; }
    }
}
