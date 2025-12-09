namespace GitTalk.Models;

public sealed record BranchInfo
{
    public string Name { get; init; } = string.Empty;
    public bool IsCurrentBranch { get; init; }
    public bool IsRemote { get; init; }
    public string? RemoteName { get; init; }
}
