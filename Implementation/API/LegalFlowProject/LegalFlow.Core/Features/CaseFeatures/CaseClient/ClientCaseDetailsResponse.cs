using LegalFlow.Entities.Enums;

namespace LegalFlow.Core.Features.ClientCaseDetails.Queries.Results;

public sealed class ClientCaseDetailsResponse
{
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? RiskLevel { get; set; }
    public CaseStatus Status { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Notes { get; set; }

    public ClientCaseLawyerResponse? Lawyer { get; set; }

    public ClientCaseCourtResponse? Court { get; set; }

    public IReadOnlyList<ClientCaseSessionResponse> Sessions { get; set; }
        = [];

    public ClientCaseClaimResponse? Claim { get; set; }

    public ClientCaseDocumentsResponse Documents { get; set; }
        = new();
}

public sealed class ClientCaseLawyerResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
}

public sealed class ClientCaseCourtResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
}
public sealed class ClientCaseSessionResponse
{
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }

    public string? Notes { get; set; }
    public string Title { get; set; } = string.Empty;

    public int Type { get; set; }
    public string? Location { get; set; }
    public int Status { get; set; }
}
public sealed class ClientCaseClaimResponse
{
    public Guid Id { get; set; }

    public string Subject { get; set; } = string.Empty;

    public string? Facts { get; set; }

    public string? Requests { get; set; }

    public decimal? Amount { get; set; }
}
public sealed class ClientCaseDocumentsResponse
{
    public int TotalCount { get; set; }

    public IReadOnlyList<ClientCaseDocumentResponse> Items { get; set; }
        = [];
}
public sealed class ClientCaseDocumentResponse
{
    public Guid Id { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public bool IsConfidential { get; set; }

    public DateTime CreatedAt { get; set; }
}