using System.Text.Json.Nodes;
using McpManager.Core.ConfigGenerators;
using McpManager.Core.Models;
using McpManager.Core.Services;
using Tomlyn;
using Tomlyn.Model;

namespace McpManager.Tests;

public class ConfigGeneratorTests
{
  [Fact]
  public void ClaudeCode_emits_remote_headers_without_stdio_environment()
  {
    JsonObject server = GetJsonServer(new ClaudeCodeConfigGenerator().GenerateConfig([CreateRemoteServer()]));

    Assert.Equal("Bearer secret token", server["headers"]?["Authorization"]?.GetValue<string>());
    Assert.Null(server["env"]);
  }

  [Fact]
  public void Cursor_emits_remote_headers_without_stdio_environment()
  {
    JsonObject server = GetJsonServer(new CursorConfigGenerator().GenerateConfig([CreateRemoteServer()]));

    Assert.Equal("Bearer secret token", server["headers"]?["Authorization"]?.GetValue<string>());
    Assert.Null(server["env"]);
  }

  [Fact]
  public void ClaudeDesktop_passes_headers_to_proxy_as_distinct_arguments()
  {
    McpServer model = CreateRemoteServer();
    JsonObject server = GetJsonServer(new ClaudeDesktopConfigGenerator().GenerateConfig([model]));
    string[] arguments = server["args"]!.AsArray().Select(a => a!.GetValue<string>()).ToArray();

    Assert.Equal(
      [
        "--headers",
        "Authorization",
        "Bearer secret token",
        "--transport",
        "streamablehttp",
        "https://example.test/mcp",
      ],
      arguments);
    JsonObject environment = server["env"]!.AsObject();
    Assert.Single(environment);
    Assert.Equal(model.Id.ToString("D"), environment[ManagedServerIdentity.EnvironmentKey]!.GetValue<string>());
  }

  [Fact]
  public void ClaudeDesktop_uses_configured_header_argument_template()
  {
    ClaudeDesktopConfigGenerator generator = new()
    {
      BridgeCommandStreamableHttp = "custom-bridge {headerArgs} {url}",
      BridgeHeaderArgumentTemplate = "-H '{key}: {value}'",
    };
    JsonObject server = GetJsonServer(generator.GenerateConfig([CreateRemoteServer()]));
    string[] arguments = server["args"]!.AsArray().Select(a => a!.GetValue<string>()).ToArray();

    Assert.Equal(
      ["-H", "Authorization: Bearer secret token", "https://example.test/mcp"],
      arguments);
  }

  [Fact]
  public void OpenCode_emits_remote_headers_without_stdio_environment()
  {
    JsonObject root = JsonNode.Parse(new OpenCodeConfigGenerator().GenerateConfig([CreateRemoteServer()]))!.AsObject();
    JsonObject server = root["mcp"]!["remote"]!.AsObject();

    Assert.Equal("Bearer secret token", server["headers"]?["Authorization"]?.GetValue<string>());
    Assert.Null(server["environment"]);
  }

  [Fact]
  public void Windsurf_uses_native_remote_transport_with_headers()
  {
    JsonObject server = GetJsonServer(new WindsurfConfigGenerator().GenerateConfig([CreateRemoteServer()]));

    Assert.Equal("https://example.test/mcp", server["serverUrl"]?.GetValue<string>());
    Assert.Equal("Bearer secret token", server["headers"]?["Authorization"]?.GetValue<string>());
    Assert.Null(server["command"]);
    Assert.Null(server["env"]);
  }

  [Fact]
  public void Antigravity_uses_native_remote_transport_with_server_url_and_headers()
  {
    JsonObject server = GetJsonServer(new AntigravityConfigGenerator().GenerateConfig([CreateRemoteServer()]));

    Assert.Equal("https://example.test/mcp", server["serverUrl"]?.GetValue<string>());
    Assert.Equal("Bearer secret token", server["headers"]?["Authorization"]?.GetValue<string>());
    Assert.Null(server["type"]);
    Assert.Null(server["command"]);
    Assert.Null(server["env"]);
    Assert.Null(server["enabledTools"]);
  }

  [Fact]
  public void Antigravity_emits_stdio_cwd_and_enabled_tools()
  {
    McpServer stdio = new()
    {
      Name = "local",
      TransportType = McpTransportType.Stdio,
      Command = "npx",
      Args = ["-y", "example-mcp"],
      WorkingDirectory = "/work/project",
      EnvironmentVariables = new Dictionary<string, string> { ["API_KEY"] = "secret" },
      AlwaysAllow = ["read_file", "list_dir"],
    };

    JsonObject server = GetJsonServer(new AntigravityConfigGenerator().GenerateConfig([stdio]), "local");

    Assert.Equal("npx", server["command"]?.GetValue<string>());
    Assert.Equal(["-y", "example-mcp"], server["args"]!.AsArray().Select(a => a!.GetValue<string>()).ToArray());
    Assert.Equal("/work/project", server["cwd"]?.GetValue<string>());
    Assert.Equal("secret", server["env"]?["API_KEY"]?.GetValue<string>());
    Assert.Equal(["read_file", "list_dir"], server["enabledTools"]!.AsArray().Select(a => a!.GetValue<string>()).ToArray());
    Assert.Null(server["alwaysAllow"]);

    JsonObject overridden = GetJsonServer(
      new AntigravityConfigGenerator().GenerateConfig([stdio], toolOverrides: new() { [stdio.Id] = [] }), "local");
    Assert.Empty(overridden["enabledTools"]!.AsArray());
  }

  [Fact]
  public void Antigravity_uses_global_and_project_config_paths()
  {
    ConfigExportService service = new();
    string globalDir = Path.Combine(Path.GetTempPath(), "antigravity-global");
    string projectDir = Path.Combine(Path.GetTempPath(), "antigravity-project");

    TargetFolder globalTarget = new()
    {
      Path = globalDir,
      IsGlobal = true,
      EnabledClients = TargetClientFlags.Antigravity,
    };
    TargetFolder projectTarget = new()
    {
      Path = projectDir,
      IsGlobal = false,
      EnabledClients = TargetClientFlags.Antigravity,
    };

    Assert.Equal(
      Path.Combine(globalDir, "mcp_config.json"),
      service.GetConfigFilePaths(globalTarget)[TargetClientFlags.Antigravity]);
    Assert.Equal(
      Path.Combine(projectDir, ".agents", "mcp_config.json"),
      service.GetConfigFilePaths(projectTarget)[TargetClientFlags.Antigravity]);
    Assert.EndsWith(
      Path.Combine(".gemini", "config"),
      RegistryService.GetDefaultAntigravityConfigPath());
  }

  [Fact]
  public void VsCode_uses_root_servers_and_omits_remote_environment()
  {
    JsonObject root = JsonNode.Parse(new VsCodeConfigGenerator().GenerateConfig([CreateRemoteServer()]))!.AsObject();
    JsonObject server = root["servers"]!["remote"]!.AsObject();

    Assert.Null(root["mcp"]);
    Assert.Equal("Bearer secret token", server["headers"]?["Authorization"]?.GetValue<string>());
    Assert.Null(server["env"]);
  }

  [Fact]
  public void Codex_emits_http_headers_without_stdio_environment()
  {
    TomlTable root = TomlSerializer.Deserialize<TomlTable>(
      new CodexConfigGenerator().GenerateConfig([CreateRemoteServer()]))!;
    TomlTable server = (TomlTable)((TomlTable)root["mcp_servers"]!)["remote"]!;
    TomlTable headers = (TomlTable)server["http_headers"]!;

    Assert.Equal("Bearer secret token", headers["Authorization"]);
    Assert.False(server.ContainsKey("env"));
  }

  [Fact]
  public void Stdio_environment_is_still_exported()
  {
    McpServer stdio = new()
    {
      Name = "local",
      TransportType = McpTransportType.Stdio,
      Command = "server",
      EnvironmentVariables = new Dictionary<string, string> { ["API_KEY"] = "value" },
    };
    JsonObject server = GetJsonServer(new ClaudeCodeConfigGenerator().GenerateConfig([stdio]), "local");

    Assert.Equal("value", server["env"]?["API_KEY"]?.GetValue<string>());
  }

  [Fact]
  public void OpenCode_uses_nested_opencode_folder_when_present()
  {
    DirectoryInfo directory = Directory.CreateTempSubdirectory("mcp-manager-opencode-");
    try
    {
      Directory.CreateDirectory(Path.Combine(directory.FullName, ".opencode"));
      string nested = Path.Combine(directory.FullName, ".opencode", "opencode.json");
      File.WriteAllText(nested, "{}");
      TargetFolder target = new() { Path = directory.FullName, EnabledClients = TargetClientFlags.OpenCode };
      ConfigExportService service = new();

      Assert.Equal(nested, service.GetConfigFilePaths(target)[TargetClientFlags.OpenCode]);

      File.WriteAllText(Path.Combine(directory.FullName, "opencode.jsonc"), "{}");

      Assert.Equal(nested, service.GetConfigFilePaths(target)[TargetClientFlags.OpenCode]);
    }
    finally
    {
      directory.Delete(recursive: true);
    }
  }

  private static McpServer CreateRemoteServer() => new()
  {
    Name = "remote",
    TransportType = McpTransportType.StreamableHttp,
    Url = "https://example.test/mcp",
    EnvironmentVariables = new Dictionary<string, string> { ["SHOULD_NOT_EXPORT"] = "value" },
    HttpHeaders = new Dictionary<string, string> { ["Authorization"] = "Bearer secret token" },
  };

  private static JsonObject GetJsonServer(string json, string serverName = "remote")
  {
    JsonObject root = JsonNode.Parse(json)!.AsObject();
    return root["mcpServers"]![serverName]!.AsObject();
  }
}
