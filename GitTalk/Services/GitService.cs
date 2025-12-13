using LibGit2Sharp;
using Microsoft.Extensions.Logging;
using GitTalk.Models;
using GitTalk.Services.Interfaces;

namespace GitTalk.Services;

public sealed class GitService : IGitService
{
    private readonly ILogger<GitService> _logger;
    private const string DefaultRemote = "origin";
    private const string DefaultResetMode = "mixed";
    private const string DefaultEmail = "user@example.com";
    private const string GitConfigUserName = "user.name";
    private const string GitConfigUserEmail = "user.email";

    public GitService(ILogger<GitService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Task<GitOperationResult> InitializeRepositoryAsync(string path)
    {
        try
        {
            _logger.LogInformation("Initializing repository at {Path}", path);
            Repository.Init(path);
            return Task.FromResult(GitOperationResult.CreateSuccess(
                $"Repository initialized successfully at {path}"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize repository at {Path}", path);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to initialize repository", ex.Message));
        }
    }

    public Task<GitOperationResult> CloneRepositoryAsync(string url, string localPath, string? branch = null)
    {
        try
        {
            _logger.LogInformation("Cloning repository from {Url} to {Path}", url, localPath);
            
            var options = new CloneOptions();
            if (!string.IsNullOrWhiteSpace(branch))
            {
                options.BranchName = branch;
            }

            Repository.Clone(url, localPath, options);
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                $"Repository cloned successfully from {url}",
                $"Local path: {localPath}"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to clone repository from {Url}", url);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to clone repository", ex.Message));
        }
    }

    public Task<GitStatusInfo> GetStatusAsync(string repositoryPath)
    {
        using var repo = OpenRepository(repositoryPath);
        var status = repo.RetrieveStatus();
        
        var (added, modified, deleted, untracked, files) = ProcessStatusFiles(status);

        var statusInfo = new GitStatusInfo
        {
            Added = added,
            Modified = modified,
            Deleted = deleted,
            Untracked = untracked,
            Files = files,
            CurrentBranch = repo.Head.FriendlyName,
            IsClean = !status.IsDirty
        };

        return Task.FromResult(statusInfo);
    }

    private static (int added, int modified, int deleted, int untracked, List<string> files) 
        ProcessStatusFiles(RepositoryStatus status)
    {
        var files = new List<string>();
        var added = 0;
        var modified = 0;
        var deleted = 0;
        var untracked = 0;

        foreach (var item in status)
        {
            files.Add($"{item.State}: {item.FilePath}");
            
            if (item.State.HasFlag(FileStatus.NewInIndex))
                added++;
            if (item.State.HasFlag(FileStatus.ModifiedInIndex) || 
                item.State.HasFlag(FileStatus.ModifiedInWorkdir))
                modified++;
            if (item.State.HasFlag(FileStatus.DeletedFromIndex) || 
                item.State.HasFlag(FileStatus.DeletedFromWorkdir))
                deleted++;
            if (item.State.HasFlag(FileStatus.NewInWorkdir))
                untracked++;
        }

        return (added, modified, deleted, untracked, files);
    }

    public Task<GitOperationResult> StageFilesAsync(string repositoryPath, params string[] files)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            Commands.Stage(repo, files);
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                $"Staged {files.Length} file(s) successfully",
                string.Join(", ", files)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to stage files in {Path}", repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to stage files", ex.Message));
        }
    }

    public Task<GitOperationResult> StageAllAsync(string repositoryPath)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            Commands.Stage(repo, "*");
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                "All changes staged successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to stage all files in {Path}", repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to stage all files", ex.Message));
        }
    }

    public Task<GitOperationResult> CommitAsync(string repositoryPath, string message, 
        string? author = null, string? email = null)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            var signature = GetSignature(repo, author, email);
            var commit = repo.Commit(message, signature, signature);
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                "Commit created successfully",
                $"SHA: {commit.Sha}",
                new Dictionary<string, object>
                {
                    ["sha"] = commit.Sha,
                    ["message"] = message,
                    ["author"] = signature.Name
                }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to commit in {Path}", repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to commit", ex.Message));
        }
    }

    public Task<GitOperationResult> PushAsync(string repositoryPath, string? remote = null, 
        string? branch = null)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            var remoteName = remote ?? DefaultRemote;
            var branchName = branch ?? repo.Head.FriendlyName;
            
            var remoteBranch = repo.Network.Remotes[remoteName];
            if (remoteBranch == null)
            {
                return Task.FromResult(GitOperationResult.CreateFailure(
                    $"Remote '{remoteName}' not found"));
            }

            var options = new PushOptions();
            repo.Network.Push(repo.Branches[branchName], options);
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                $"Pushed to {remoteName}/{branchName} successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to push in {Path}", repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to push", ex.Message));
        }
    }

    public Task<GitOperationResult> PullAsync(string repositoryPath, string? remote = null, 
        string? branch = null)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            var signature = GetSignature(repo, null, null);
            var options = new PullOptions();
            
            var result = Commands.Pull(repo, signature, options);
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                "Pull completed successfully",
                $"Status: {result.Status}"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to pull in {Path}", repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to pull", ex.Message));
        }
    }

    public Task<GitOperationResult> CreateBranchAsync(string repositoryPath, string branchName, 
        bool checkout = false)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            var branch = repo.CreateBranch(branchName);
            
            if (checkout)
            {
                Commands.Checkout(repo, branch);
            }
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                $"Branch '{branchName}' created successfully",
                checkout ? "Checked out to new branch" : null));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create branch {Branch} in {Path}", branchName, repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to create branch", ex.Message));
        }
    }

    public Task<GitOperationResult> CheckoutBranchAsync(string repositoryPath, string branchName)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            Commands.Checkout(repo, branchName);
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                $"Checked out to branch '{branchName}'"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to checkout branch {Branch} in {Path}", branchName, repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to checkout branch", ex.Message));
        }
    }

    public Task<GitOperationResult> MergeBranchAsync(string repositoryPath, string branchName)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            var branch = repo.Branches[branchName];
            if (branch == null)
            {
                return Task.FromResult(GitOperationResult.CreateFailure(
                    $"Branch '{branchName}' not found"));
            }

            var signature = GetSignature(repo, null, null);
            var result = repo.Merge(branch, signature);
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                $"Merge completed with status: {result.Status}"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to merge branch {Branch} in {Path}", branchName, repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to merge branch", ex.Message));
        }
    }

    public Task<IReadOnlyList<BranchInfo>> GetBranchesAsync(string repositoryPath, 
        bool includeRemote = false)
    {
        using var repo = OpenRepository(repositoryPath);
        
        var branches = new List<BranchInfo>();
        var currentBranch = repo.Head.FriendlyName;

        foreach (var branch in repo.Branches)
        {
            if (!includeRemote && branch.IsRemote)
                continue;

            branches.Add(new BranchInfo
            {
                Name = branch.FriendlyName,
                IsCurrentBranch = branch.FriendlyName == currentBranch,
                IsRemote = branch.IsRemote,
                RemoteName = branch.RemoteName
            });
        }

        return Task.FromResult<IReadOnlyList<BranchInfo>>(branches);
    }

    public Task<IReadOnlyList<CommitInfo>> GetCommitHistoryAsync(string repositoryPath, int count = 10)
    {
        using var repo = OpenRepository(repositoryPath);
        
        var commits = repo.Commits
            .Take(count)
            .Select(c => new CommitInfo
            {
                Sha = c.Sha,
                Message = c.MessageShort,
                Author = c.Author.Name,
                Email = c.Author.Email,
                Date = c.Author.When
            })
            .ToList();

        return Task.FromResult<IReadOnlyList<CommitInfo>>(commits);
    }

    public Task<GitOperationResult> ResetAsync(string repositoryPath, string mode = DefaultResetMode, 
        string? commit = null)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            var resetMode = ParseResetMode(mode);
            var targetCommit = GetTargetCommit(repo, commit);

            if (targetCommit == null)
            {
                return Task.FromResult(GitOperationResult.CreateFailure("Commit not found"));
            }

            repo.Reset(resetMode, targetCommit);
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                $"Reset to {mode} mode completed successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to reset in {Path}", repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to reset", ex.Message));
        }
    }

    private static ResetMode ParseResetMode(string mode)
    {
        return mode.ToLower() switch
        {
            "soft" => ResetMode.Soft,
            "hard" => ResetMode.Hard,
            _ => ResetMode.Mixed
        };
    }

    private static Commit? GetTargetCommit(Repository repo, string? commit)
    {
        return string.IsNullOrWhiteSpace(commit) 
            ? repo.Head.Tip 
            : repo.Lookup<Commit>(commit);
    }

    public Task<GitOperationResult> StashAsync(string repositoryPath, string? message = null)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            var signature = GetSignature(repo, null, null);
            var stash = repo.Stashes.Add(signature, message);
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                "Changes stashed successfully",
                stash?.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to stash in {Path}", repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to stash", ex.Message));
        }
    }

    public Task<GitOperationResult> StashPopAsync(string repositoryPath)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            var stash = repo.Stashes.FirstOrDefault();
            if (stash == null)
            {
                return Task.FromResult(GitOperationResult.CreateFailure("No stashes found"));
            }

            repo.Stashes.Pop(0);
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                "Stash popped successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to pop stash in {Path}", repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to pop stash", ex.Message));
        }
    }

    public Task<GitOperationResult> AddRemoteAsync(string repositoryPath, string name, string url)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            repo.Network.Remotes.Add(name, url);
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                $"Remote '{name}' added successfully",
                url));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add remote {Name} in {Path}", name, repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to add remote", ex.Message));
        }
    }

    public Task<GitOperationResult> FetchAsync(string repositoryPath, string? remote = null)
    {
        try
        {
            using var repo = OpenRepository(repositoryPath);
            
            var remoteName = remote ?? DefaultRemote;
            var remoteObj = repo.Network.Remotes[remoteName];
            
            if (remoteObj == null)
            {
                return Task.FromResult(GitOperationResult.CreateFailure(
                    $"Remote '{remoteName}' not found"));
            }

            var refSpecs = remoteObj.FetchRefSpecs.Select(x => x.Specification);
            Commands.Fetch(repo, remoteName, refSpecs, null, null);
            
            return Task.FromResult(GitOperationResult.CreateSuccess(
                $"Fetched from '{remoteName}' successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch from {Remote} in {Path}", remote, repositoryPath);
            return Task.FromResult(GitOperationResult.CreateFailure(
                "Failed to fetch", ex.Message));
        }
    }

    public Task<string> GetDiffAsync(string repositoryPath, bool staged = false)
    {
        using var repo = OpenRepository(repositoryPath);
        
        var patch = staged
            ? repo.Diff.Compare<Patch>(repo.Head.Tip?.Tree, DiffTargets.Index)
            : repo.Diff.Compare<Patch>(null, DiffTargets.WorkingDirectory);

        return Task.FromResult(patch?.Content ?? "No changes");
    }

    private Repository OpenRepository(string path)
    {
        try
        {
            if (!Directory.Exists(path))
            {
                throw new Exceptions.RepositoryNotFoundException(path);
            }

            return new Repository(path);
        }
        catch (Exceptions.RepositoryNotFoundException)
        {
            throw;
        }
        catch (LibGit2Sharp.RepositoryNotFoundException)
        {
            throw new Exceptions.RepositoryNotFoundException(path);
        }
        catch (Exception ex)
        {
            throw new Exceptions.InvalidRepositoryException($"Failed to open repository at {path}", ex);
        }
    }

    private Signature GetSignature(Repository repo, string? author, string? email)
    {
        if (!string.IsNullOrWhiteSpace(author) && !string.IsNullOrWhiteSpace(email))
        {
            return new Signature(author, email, DateTimeOffset.Now);
        }

        var config = repo.Config;
        var configAuthor = config.Get<string>(GitConfigUserName)?.Value ?? Environment.UserName;
        var configEmail = config.Get<string>(GitConfigUserEmail)?.Value ?? DefaultEmail;

        return new Signature(configAuthor, configEmail, DateTimeOffset.Now);
    }
}
