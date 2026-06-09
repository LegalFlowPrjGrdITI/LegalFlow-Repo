namespace LegalFlow.API.CustomValidationExceptions;

public class CustomValidationException : Exception
{
    public Dictionary<string, List<string>> Errors { get; }

    public CustomValidationException(
        Dictionary<string, List<string>> errors)
        : base("One or more validation failures occurred.")
    {
        Errors = errors;
    }
}
