namespace GitTalk.Models;

public sealed record GitStatusInfo
{
    public int Added { get; init; }
    public int Modified { get; init; }
    public int Deleted { get; init; }
    public int Untracked { get; init; }
    public List<string> Files { get; init; } = [];
    public string CurrentBranch { get; init; } = string.Empty;
    public bool IsClean { get; init; }
}
