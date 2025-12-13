using GitTalk.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GitTalk.MCP;

public sealed class GitMcpServer
{
    private readonly IGitService _gitService;
    private readonly ILogger<GitMcpServer> _logger;
    private readonly Dictionary<string, ToolDefinition> _tools;
    
    private const string JsonRpcVersion = "2.0";
    private const string ProtocolVersion = "2024-11-05";
    private const string ServerName = "git-talk";
    private const string ServerVersion = "1.0.0";
    private const string DefaultResetMode = "mixed";

    public GitMcpServer(IGitService gitService, ILogger<GitMcpServer> logger)
    {
        _gitService = gitService ?? throw new ArgumentNullException(nameof(gitService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _tools = new Dictionary<string, ToolDefinition>();
        
        RegisterTools();
    }

    private sealed record ToolDefinition(
        string Name,
        string Description,
        object InputSchema,
        Func<IDictionary<string, object?>, Task<object>> Handler
    );

    private sealed record McpRequest(
        [property: JsonPropertyName("jsonrpc")] string JsonRpc,
        [property: JsonPropertyName("id")] object? Id,
        [property: JsonPropertyName("method")] string Method,
        [property: JsonPropertyName("params")] JsonElement? Params
    );

    private sealed record McpResponse(
        [property: JsonPropertyName("jsonrpc")] string JsonRpc,
        [property: JsonPropertyName("id")] object? Id,
        [property: JsonPropertyName("result")] object? Result = null,
        [property: JsonPropertyName("error")] McpError? Error = null
    );

    private sealed record McpError(
        [property: JsonPropertyName("code")] int Code,
        [property: JsonPropertyName("message")] string Message
    );

    private void RegisterTools()
    {
        // Initialize Repository
        AddTool(
            "git_init",
            "Initialize a new Git repository",
            new
            {
                type = "object",
                properties = new
                {
                    path = new
                    {
                        type = "string",
                        description = "Path where to initialize the repository"
                    }
                },
                required = new[] { "path" }
            },
            ExecuteGitInitAsync);

        // Clone Repository
        AddTool(
            "git_clone",
            "Clone a Git repository from a remote URL",
            new
            {
                type = "object",
                properties = new
                {
                    url = new
                    {
                        type = "string",
                        description = "Remote repository URL to clone"
                    },
                    localPath = new
                    {
                        type = "string",
                        description = "Local path where to clone the repository"
                    },
                    branch = new
                    {
                        type = "string",
                        description = "Specific branch to clone (optional)"
                    }
                },
                required = new[] { "url", "localPath" }
            },
            ExecuteGitCloneAsync);

        // Get Status
        AddTool(
            "git_status",
            "Get the current status of the Git repository",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    }
                },
                required = new[] { "repositoryPath" }
            },
            ExecuteGitStatusAsync);

        // Stage Files
        AddTool(
            "git_add",
            "Stage files for commit",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    files = new
                    {
                        type = "array",
                        items = new { type = "string" },
                        description = "Files to stage (use ['*'] for all files)"
                    }
                },
                required = new[] { "repositoryPath", "files" }
            },
            ExecuteGitAddAsync);

        // Commit
        AddTool(
            "git_commit",
            "Create a new commit with staged changes",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    message = new
                    {
                        type = "string",
                        description = "Commit message"
                    },
                    author = new
                    {
                        type = "string",
                        description = "Author name (optional)"
                    },
                    email = new
                    {
                        type = "string",
                        description = "Author email (optional)"
                    }
                },
                required = new[] { "repositoryPath", "message" }
            },
            ExecuteGitCommitAsync);

        // Push
        AddTool(
            "git_push",
            "Push commits to remote repository",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    remote = new
                    {
                        type = "string",
                        description = "Remote name (default: origin)"
                    },
                    branch = new
                    {
                        type = "string",
                        description = "Branch name (default: current branch)"
                    }
                },
                required = new[] { "repositoryPath" }
            },
            ExecuteGitPushAsync);

        // Pull
        AddTool(
            "git_pull",
            "Pull changes from remote repository",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    remote = new
                    {
                        type = "string",
                        description = "Remote name (default: origin)"
                    },
                    branch = new
                    {
                        type = "string",
                        description = "Branch name (default: current branch)"
                    }
                },
                required = new[] { "repositoryPath" }
            },
            ExecuteGitPullAsync);

        // Create Branch
        AddTool(
            "git_branch_create",
            "Create a new branch",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    branchName = new
                    {
                        type = "string",
                        description = "Name of the new branch"
                    },
                    checkout = new
                    {
                        type = "boolean",
                        description = "Checkout to the new branch after creation (default: false)"
                    }
                },
                required = new[] { "repositoryPath", "branchName" }
            },
            ExecuteGitBranchCreateAsync);

        // Checkout Branch
        AddTool(
            "git_checkout",
            "Switch to a different branch",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    branchName = new
                    {
                        type = "string",
                        description = "Name of the branch to checkout"
                    }
                },
                required = new[] { "repositoryPath", "branchName" }
            },
            ExecuteGitCheckoutAsync);

        // Merge Branch
        AddTool(
            "git_merge",
            "Merge a branch into the current branch",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    branchName = new
                    {
                        type = "string",
                        description = "Name of the branch to merge"
                    }
                },
                required = new[] { "repositoryPath", "branchName" }
            },
            ExecuteGitMergeAsync);

        // List Branches
        AddTool(
            "git_branch_list",
            "List all branches in the repository",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    includeRemote = new
                    {
                        type = "boolean",
                        description = "Include remote branches (default: false)"
                    }
                },
                required = new[] { "repositoryPath" }
            },
            ExecuteGitBranchListAsync);

        // Get Commit History
        AddTool(
            "git_log",
            "Get commit history",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    count = new
                    {
                        type = "number",
                        description = "Number of commits to retrieve (default: 10)"
                    }
                },
                required = new[] { "repositoryPath" }
            },
            ExecuteGitLogAsync);

        // Stash Changes
        AddTool(
            "git_stash",
            "Stash current changes",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    message = new
                    {
                        type = "string",
                        description = "Stash message (optional)"
                    }
                },
                required = new[] { "repositoryPath" }
            },
            ExecuteGitStashAsync);

        // Stash Pop
        AddTool(
            "git_stash_pop",
            "Apply and remove the most recent stash",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    }
                },
                required = new[] { "repositoryPath" }
            },
            ExecuteGitStashPopAsync);

        // Get Diff
        AddTool(
            "git_diff",
            "Show changes between commits, commit and working tree, etc",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    staged = new
                    {
                        type = "boolean",
                        description = "Show staged changes (default: false)"
                    }
                },
                required = new[] { "repositoryPath" }
            },
            ExecuteGitDiffAsync);

        // Fetch
        AddTool(
            "git_fetch",
            "Download objects and refs from remote repository",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    remote = new
                    {
                        type = "string",
                        description = "Remote name (default: origin)"
                    }
                },
                required = new[] { "repositoryPath" }
            },
            ExecuteGitFetchAsync);

        // Add Remote
        AddTool(
            "git_remote_add",
            "Add a new remote repository",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    name = new
                    {
                        type = "string",
                        description = "Remote name"
                    },
                    url = new
                    {
                        type = "string",
                        description = "Remote URL"
                    }
                },
                required = new[] { "repositoryPath", "name", "url" }
            },
            ExecuteGitRemoteAddAsync);

        // Reset
        AddTool(
            "git_reset",
            "Reset current HEAD to the specified state",
            new
            {
                type = "object",
                properties = new
                {
                    repositoryPath = new
                    {
                        type = "string",
                        description = "Path to the Git repository"
                    },
                    mode = new
                    {
                        type = "string",
                        description = "Reset mode: soft, mixed, or hard (default: mixed)"
                    },
                    commit = new
                    {
                        type = "string",
                        description = "Commit SHA to reset to (optional)"
                    }
                },
                required = new[] { "repositoryPath" }
            },
            ExecuteGitResetAsync);
    }

    private void AddTool(string name, string description, object inputSchema, Func<IDictionary<string, object?>, Task<object>> handler)
    {
        _tools[name] = new ToolDefinition(name, description, inputSchema, handler);
    }

    private static string GetRequiredString(IDictionary<string, object?> args, string key)
    {
        return args[key]?.ToString() ?? throw new ArgumentException($"{key} is required");
    }

    private static string? GetOptionalString(IDictionary<string, object?> args, string key)
    {
        return args.TryGetValue(key, out var value) ? value?.ToString() : null;
    }

    private static bool GetOptionalBool(IDictionary<string, object?> args, string key, bool defaultValue = false)
    {
        if (!args.TryGetValue(key, out var value))
            return defaultValue;
        
        return Convert.ToBoolean(value);
    }

    private static int GetOptionalInt(IDictionary<string, object?> args, string key, int defaultValue)
    {
        return args.TryGetValue(key, out var value) ? Convert.ToInt32(value) : defaultValue;
    }

    // Tool Execution Methods
    private async Task<object> ExecuteGitInitAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "path");
        var result = await _gitService.InitializeRepositoryAsync(path);
        return FormatResult(result);
    }

    private async Task<object> ExecuteGitCloneAsync(IDictionary<string, object?> args)
    {
        var url = GetRequiredString(args, "url");
        var localPath = GetRequiredString(args, "localPath");
        var branch = GetOptionalString(args, "branch");
        
        var result = await _gitService.CloneRepositoryAsync(url, localPath, branch);
        return FormatResult(result);
    }

    private async Task<object> ExecuteGitStatusAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var status = await _gitService.GetStatusAsync(path);
        return new
        {
            success = true,
            data = status,
            summary = $"Branch: {status.CurrentBranch}, Files: {status.Files.Count}, Clean: {status.IsClean}"
        };
    }

    private async Task<object> ExecuteGitAddAsync(IDictionary<string, object?> args)
    {
        var path = args["repositoryPath"]?.ToString() ?? throw new ArgumentException("repositoryPath is required");
        
        var filesObj = args["files"] as JsonElement?;
        if (filesObj == null)
            throw new ArgumentException("files is required");

        var files = JsonSerializer.Deserialize<string[]>(filesObj.Value.GetRawText()) 
                    ?? throw new ArgumentException("Invalid files array");

        var result = files.Length == 1 && files[0] == "*"
            ? await _gitService.StageAllAsync(path)
            : await _gitService.StageFilesAsync(path, files);

        return FormatResult(result);
    }

    private async Task<object> ExecuteGitCommitAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var message = GetRequiredString(args, "message");
        var author = GetOptionalString(args, "author");
        var email = GetOptionalString(args, "email");
        
        var result = await _gitService.CommitAsync(path, message, author, email);
        return FormatResult(result);
    }

    private async Task<object> ExecuteGitPushAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var remote = GetOptionalString(args, "remote");
        var branch = GetOptionalString(args, "branch");
        
        var result = await _gitService.PushAsync(path, remote, branch);
        return FormatResult(result);
    }

    private async Task<object> ExecuteGitPullAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var remote = GetOptionalString(args, "remote");
        var branch = GetOptionalString(args, "branch");
        
        var result = await _gitService.PullAsync(path, remote, branch);
        return FormatResult(result);
    }

    private async Task<object> ExecuteGitBranchCreateAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var branchName = GetRequiredString(args, "branchName");
        var checkout = GetOptionalBool(args, "checkout");
        
        var result = await _gitService.CreateBranchAsync(path, branchName, checkout);
        return FormatResult(result);
    }

    private async Task<object> ExecuteGitCheckoutAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var branchName = GetRequiredString(args, "branchName");
        
        var result = await _gitService.CheckoutBranchAsync(path, branchName);
        return FormatResult(result);
    }

    private async Task<object> ExecuteGitMergeAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var branchName = GetRequiredString(args, "branchName");
        
        var result = await _gitService.MergeBranchAsync(path, branchName);
        return FormatResult(result);
    }

    private async Task<object> ExecuteGitBranchListAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var includeRemote = GetOptionalBool(args, "includeRemote");
        
        var branches = await _gitService.GetBranchesAsync(path, includeRemote);
        return new { success = true, data = branches, count = branches.Count };
    }

    private async Task<object> ExecuteGitLogAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var count = GetOptionalInt(args, "count", 10);
        
        var commits = await _gitService.GetCommitHistoryAsync(path, count);
        return new { success = true, data = commits, count = commits.Count };
    }

    private async Task<object> ExecuteGitStashAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var message = GetOptionalString(args, "message");
        
        var result = await _gitService.StashAsync(path, message);
        return FormatResult(result);
    }

    private async Task<object> ExecuteGitStashPopAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        
        var result = await _gitService.StashPopAsync(path);
        return FormatResult(result);
    }

    private async Task<object> ExecuteGitDiffAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var staged = GetOptionalBool(args, "staged");
        
        var diff = await _gitService.GetDiffAsync(path, staged);
        return new { success = true, data = diff, type = staged ? "staged" : "working directory" };
    }

    private async Task<object> ExecuteGitFetchAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var remote = GetOptionalString(args, "remote");
        
        var result = await _gitService.FetchAsync(path, remote);
        return FormatResult(result);
    }

    private async Task<object> ExecuteGitRemoteAddAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var name = GetRequiredString(args, "name");
        var url = GetRequiredString(args, "url");
        
        var result = await _gitService.AddRemoteAsync(path, name, url);
        return FormatResult(result);
    }

    private async Task<object> ExecuteGitResetAsync(IDictionary<string, object?> args)
    {
        var path = GetRequiredString(args, "repositoryPath");
        var mode = GetOptionalString(args, "mode") ?? DefaultResetMode;
        var commit = GetOptionalString(args, "commit");
        
        var result = await _gitService.ResetAsync(path, mode, commit);
        return FormatResult(result);
    }

    private static object FormatResult(Models.GitOperationResult result)
    {
        return new
        {
            success = result.Success,
            message = result.Message,
            details = result.Details,
            metadata = result.Metadata
        };
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting Git MCP Server...");
        _logger.LogInformation("Registered {Count} tools", _tools.Count);

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        try
        {
            await using var stdin = Console.OpenStandardInput();
            await using var stdout = Console.OpenStandardOutput();
            using var reader = new StreamReader(stdin);
            await using var writer = new StreamWriter(stdout) { AutoFlush = true };

            while (!cancellationToken.IsCancellationRequested)
            {
                var line = await reader.ReadLineAsync(cancellationToken);
                if (string.IsNullOrEmpty(line))
                    continue;

                try
                {
                    var request = JsonSerializer.Deserialize<McpRequest>(line, options);
                    if (request == null)
                        continue;

                    var response = await HandleRequestAsync(request);
                    var json = JsonSerializer.Serialize(response, options);
                    await writer.WriteLineAsync(json);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing request");
                    var errorResponse = new McpResponse(
                        JsonRpcVersion,
                        null,
                        Error: new McpError(-32603, $"Internal error: {ex.Message}")
                    );
                    var json = JsonSerializer.Serialize(errorResponse, options);
                    await writer.WriteLineAsync(json);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fatal error in MCP server");
            throw;
        }
    }

    private async Task<McpResponse> HandleRequestAsync(McpRequest request)
    {
        return request.Method switch
        {
            "initialize" => HandleInitialize(request),
            "tools/list" => HandleToolsList(request),
            "tools/call" => await HandleToolsCallAsync(request),
            _ => new McpResponse(JsonRpcVersion, request.Id, Error: new McpError(-32601, "Method not found"))
        };
    }

    private McpResponse HandleInitialize(McpRequest request)
    {
        return new McpResponse(
            JsonRpcVersion,
            request.Id,
            Result: new
            {
                protocolVersion = ProtocolVersion,
                capabilities = new
                {
                    tools = new { }
                },
                serverInfo = new
                {
                    name = ServerName,
                    version = ServerVersion
                }
            }
        );
    }

    private McpResponse HandleToolsList(McpRequest request)
    {
        var tools = _tools.Values.Select(t => new
        {
            name = t.Name,
            description = t.Description,
            inputSchema = t.InputSchema
        }).ToArray();

        return new McpResponse(JsonRpcVersion, request.Id, Result: new { tools });
    }

    private async Task<McpResponse> HandleToolsCallAsync(McpRequest request)
    {
        try
        {
            if (request.Params == null)
                return new McpResponse(JsonRpcVersion, request.Id, Error: new McpError(-32602, "Invalid params"));

            var paramsObj = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(request.Params.Value.GetRawText());
            if (paramsObj == null || !paramsObj.TryGetValue("name", out var nameElem))
                return new McpResponse(JsonRpcVersion, request.Id, Error: new McpError(-32602, "Missing tool name"));

            var toolName = nameElem.GetString();
            if (string.IsNullOrEmpty(toolName) || !_tools.TryGetValue(toolName, out var tool))
                return new McpResponse(JsonRpcVersion, request.Id, Error: new McpError(-32602, $"Unknown tool: {toolName}"));

            var argsDict = ParseToolArguments(paramsObj);
            var result = await tool.Handler(argsDict);
            
            return new McpResponse(JsonRpcVersion, request.Id, Result: new { content = new[] { new { type = "text", text = JsonSerializer.Serialize(result) } } });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling tool");
            return new McpResponse(JsonRpcVersion, request.Id, Error: new McpError(-32603, $"Tool execution failed: {ex.Message}"));
        }
    }

    private static Dictionary<string, object?> ParseToolArguments(Dictionary<string, JsonElement> paramsObj)
    {
        var argsDict = new Dictionary<string, object?>();
        
        if (paramsObj.TryGetValue("arguments", out var argsElem))
        {
            var args = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(argsElem.GetRawText());
            if (args != null)
            {
                foreach (var kvp in args)
                {
                    argsDict[kvp.Key] = kvp.Value.ValueKind == JsonValueKind.String
                        ? kvp.Value.GetString()
                        : kvp.Value;
                }
            }
        }
        
        return argsDict;
    }
}
