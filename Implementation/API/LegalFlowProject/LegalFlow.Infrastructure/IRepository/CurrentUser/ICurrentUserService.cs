namespace LegalFlow.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
    bool IsAuthenticated { get; }

    string? Role { get; }

    bool IsInRole(string role);

}