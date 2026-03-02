namespace Application.Exceptions;

/// <summary>
/// Exception for validation failures
/// </summary>
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message)
    {
    }

    public ValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public ValidationException(Dictionary<string, string[]> failures)
        : base("One or more validation failures have occurred.")
    {
        Failures = failures;
    }

    public Dictionary<string, string[]> Failures { get; } = new();
}
