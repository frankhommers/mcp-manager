namespace McpManager.Core.Models;

/// <summary>
/// Root container for all MCP Manager data, persisted as JSON.
/// </summary>
public class McpRegistry
{
  public int FormatVersion { get; set; } = 2;
  public List<McpProfile> Profiles { get; set; } = [];
  public List<McpServer> Servers { get; set; } = [];
  public List<TargetFolder> TargetFolders { get; set; } = [];
  public GlobalSettings Settings { get; set; } = new();
}

/// <summary>
/// A target folder where MCP configs can be exported.
/// </summary>
public class TargetFolder
{
  public Guid? ProfileId { get; set; }
  public Dictionary<string, string> AppliedFileHashes { get; set; } = [];
  public DateTimeOffset? LastAppliedAt { get; set; }
  public HashSet<string> AdoptedServerNames { get; set; } = [];

  public Guid Id { get; set; } = Guid.NewGuid();
  public string Name { get; set; } = string.Empty;
  public string Path { get; set; } = string.Empty;

  /// <summary>
  /// Which client configs to generate for this folder.
  /// </summary>
  public TargetClientFlags EnabledClients { get; set; } = TargetClientFlags.ClaudeCode;

  /// <summary>
  /// MCPs enabled at this folder level (by server ID).
  /// </summary>
  public HashSet<Guid> EnabledServers { get; set; } = [];

  /// <summary>
  /// MCPs explicitly disabled at this level (overrides inheritance).
  /// </summary>
  public HashSet<Guid> DisabledServers { get; set; } = [];

  /// <summary>
  /// Per-server environment variable overrides for this folder.
  /// Key: Server ID, Value: env var overrides.
  /// </summary>
  public Dictionary<Guid, Dictionary<string, string>> ServerEnvOverrides { get; set; } = [];

  /// <summary>
  /// Is this a global target (e.g., Claude Desktop config)?
  /// </summary>
  public bool IsGlobal { get; set; }

  /// <summary>
  /// Is this a clipboard target (copies config to clipboard instead of file)?
  /// </summary>
  public bool IsClipboard { get; set; }

  /// <summary>
  /// Is this a quick export target (reusable one-time export directory)?
  /// </summary>
  public bool IsQuickExport { get; set; }

  /// <summary>
  /// Extra bridge arguments for this target. Used with {args} placeholder in bridge commands.
  /// Example: "--timeout 30 --verbose"
  /// </summary>
  public string BridgeArgs { get; set; } = string.Empty;

  /// <summary>
  /// Per-server tool permission overrides. Key: Server ID, Value: list of allowed tool names.
  /// When absent for a server, the server's default AlwaysAllow is used.
  /// </summary>
  public Dictionary<Guid, List<string>> ServerToolOverrides { get; set; } = [];
}

[Flags]
public enum TargetClientFlags
{
  None = 0,
  ClaudeCode = 1,
  ClaudeDesktop = 2,
  OpenCode = 4,
  Codex = 8,
  Cursor = 16,
  Windsurf = 32,
  VsCode = 64,
  ClaudeCodeGlobal = 128,
  Antigravity = 256,
  All = ClaudeCode | ClaudeDesktop | OpenCode | Codex | Cursor | Windsurf | VsCode | ClaudeCodeGlobal | Antigravity,
}

public class GlobalSettings
{
  public string? ClaudeDesktopConfigPath { get; set; }
  public string? CodexConfigPath { get; set; }
  public string? DefaultProjectsRoot { get; set; }
  public List<string> ScanRoots { get; set; } = [];

  /// <summary>
  /// Bridge command for wrapping HTTP servers for Claude Desktop.
  /// Placeholders: {url} = server URL, {args} = extra args per target,
  /// {headerArgs} = expanded header arguments.
  /// </summary>
  public string BridgeCommandHttp { get; set; } = "mcp-proxy {args} {headerArgs} {url}";

  /// <summary>
  /// Bridge command for wrapping SSE servers for Claude Desktop.
  /// Placeholders: {url} = server URL, {args} = extra args per target,
  /// {headerArgs} = expanded header arguments.
  /// </summary>
  public string BridgeCommandSse { get; set; } = "mcp-proxy {args} {headerArgs} {url}";

  /// <summary>
  /// Bridge command for wrapping Streamable HTTP servers for Claude Desktop.
  /// Placeholders: {url} = server URL, {args} = extra args per target,
  /// {headerArgs} = expanded header arguments.
  /// </summary>
  public string BridgeCommandStreamableHttp { get; set; } =
    "mcp-proxy {args} {headerArgs} --transport streamablehttp {url}";

  /// <summary>
  /// Argument pattern repeated for every HTTP header passed to a bridge.
  /// Placeholders: {key} = header name, {value} = header value.
  /// </summary>
  public string BridgeHeaderArgumentTemplate { get; set; } = "--headers {key} {value}";

  /// <summary>
  /// Selected theme mode: "Follow system", "Dark", or "Light".
  /// </summary>
  public string ThemeMode { get; set; } = "Follow system";
}
