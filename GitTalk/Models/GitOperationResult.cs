namespace GitTalk.Models;

public sealed record GitOperationResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public string? Details { get; init; }
    public Dictionary<string, object>? Metadata { get; init; }

    public static GitOperationResult CreateSuccess(string message, string? details = null, Dictionary<string, object>? metadata = null)
    {
        return new GitOperationResult
        {
            Success = true,
            Message = message,
            Details = details,
            Metadata = metadata
        };
    }

    public static GitOperationResult CreateFailure(string message, string? details = null)
    {
        return new GitOperationResult
        {
            Success = false,
            Message = message,
            Details = details
        };
    }
}
