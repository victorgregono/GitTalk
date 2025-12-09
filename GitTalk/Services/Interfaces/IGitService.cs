using GitTalk.Models;

namespace GitTalk.Services.Interfaces;

public interface IGitService
{
    Task<GitOperationResult> InitializeRepositoryAsync(string path);
    Task<GitOperationResult> CloneRepositoryAsync(string url, string localPath, string? branch = null);
    Task<GitStatusInfo> GetStatusAsync(string repositoryPath);
    Task<GitOperationResult> StageFilesAsync(string repositoryPath, params string[] files);
    Task<GitOperationResult> StageAllAsync(string repositoryPath);
    Task<GitOperationResult> CommitAsync(string repositoryPath, string message, string? author = null, string? email = null);
    Task<GitOperationResult> PushAsync(string repositoryPath, string? remote = null, string? branch = null);
    Task<GitOperationResult> PullAsync(string repositoryPath, string? remote = null, string? branch = null);
    Task<GitOperationResult> CreateBranchAsync(string repositoryPath, string branchName, bool checkout = false);
    Task<GitOperationResult> CheckoutBranchAsync(string repositoryPath, string branchName);
    Task<GitOperationResult> MergeBranchAsync(string repositoryPath, string branchName);
    Task<IReadOnlyList<BranchInfo>> GetBranchesAsync(string repositoryPath, bool includeRemote = false);
    Task<IReadOnlyList<CommitInfo>> GetCommitHistoryAsync(string repositoryPath, int count = 10);
    Task<GitOperationResult> ResetAsync(string repositoryPath, string mode = "mixed", string? commit = null);
    Task<GitOperationResult> StashAsync(string repositoryPath, string? message = null);
    Task<GitOperationResult> StashPopAsync(string repositoryPath);
    Task<GitOperationResult> AddRemoteAsync(string repositoryPath, string name, string url);
    Task<GitOperationResult> FetchAsync(string repositoryPath, string? remote = null);
    Task<string> GetDiffAsync(string repositoryPath, bool staged = false);
}
