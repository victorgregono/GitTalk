namespace GitTalk.Models;

public sealed record CommitInfo
{
    public string Sha { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateTimeOffset Date { get; init; }
}
