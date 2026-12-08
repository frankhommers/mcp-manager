using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using McpManager.Core.Models;
using McpManager.Core.Services;

namespace McpManager.Views;

public partial class NewTargetDialog : Window
{
  public TargetFolder? Result { get; private set; }

  private readonly HashSet<TargetClientFlags> _existingGlobalTypes;

  public NewTargetDialog() : this([])
  {
  }

  public NewTargetDialog(HashSet<TargetClientFlags> existingGlobalTypes)
  {
    _existingGlobalTypes = existingGlobalTypes;
    InitializeComponent();
    DisableExistingGlobalTypes();
  }

  private void DisableExistingGlobalTypes()
  {
    if (_existingGlobalTypes.Contains(TargetClientFlags.ClaudeCodeGlobal))
    {
      RbClaudeCode.IsEnabled = false;
      RbClaudeCode.Opacity = 0.4;
    }

    if (_existingGlobalTypes.Contains(TargetClientFlags.ClaudeDesktop))
    {
      RbClaudeDesktop.IsEnabled = false;
      RbClaudeDesktop.Opacity = 0.4;
    }

    if (_existingGlobalTypes.Contains(TargetClientFlags.Codex))
    {
      RbCodex.IsEnabled = false;
      RbCodex.Opacity = 0.4;
    }

    if (_existingGlobalTypes.Contains(TargetClientFlags.Cursor))
    {
      RbCursor.IsEnabled = false;
      RbCursor.Opacity = 0.4;
    }

    if (_existingGlobalTypes.Contains(TargetClientFlags.Windsurf))
    {
      RbWindsurf.IsEnabled = false;
      RbWindsurf.Opacity = 0.4;
    }

    if (_existingGlobalTypes.Contains(TargetClientFlags.VsCode))
    {
      RbVsCode.IsEnabled = false;
      RbVsCode.Opacity = 0.4;
    }

    if (_existingGlobalTypes.Contains(TargetClientFlags.OpenCode))
    {
      RbOpenCode.IsEnabled = false;
      RbOpenCode.Opacity = 0.4;
    }

    if (_existingGlobalTypes.Contains(TargetClientFlags.Antigravity))
    {
      RbAntigravity.IsEnabled = false;
      RbAntigravity.Opacity = 0.4;
    }

    // Select first enabled radio button
    RadioButton[] buttons = [RbClaudeCode, RbClaudeDesktop, RbCodex, RbCursor, RbWindsurf, RbVsCode, RbOpenCode, RbAntigravity, RbFolder];
    foreach (RadioButton rb in buttons)
    {
      if (rb.IsEnabled)
      {
        rb.IsChecked = true;
        break;
      }
    }
  }

  private string? GetSelectedTag()
  {
    RadioButton[] buttons = [RbClaudeCode, RbClaudeDesktop, RbCodex, RbCursor, RbWindsurf, RbVsCode, RbOpenCode, RbAntigravity, RbFolder];
    foreach (RadioButton rb in buttons)
    {
      if (rb.IsChecked == true)
      {
        return rb.Tag as string;
      }
    }

    return null;
  }

  private void AddButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
  {
    string? tag = GetSelectedTag();
    if (tag == null)
    {
      return;
    }

    TargetClientFlags projectClients = GetProjectClients();
    if (tag == "Folder" && projectClients == TargetClientFlags.None)
    {
      HarnessError.IsVisible = true;
      return;
    }

    Result = tag switch
    {
      "ClaudeCodeGlobal" => new TargetFolder
      {
        Name = "Claude Code",
        Path = System.IO.Path.GetDirectoryName(RegistryService.GetDefaultClaudeCodeGlobalConfigPath()) ?? "",
        EnabledClients = TargetClientFlags.ClaudeCodeGlobal,
        IsGlobal = true,
      },
      "ClaudeDesktop" => new TargetFolder
      {
        Name = "Claude Desktop",
        Path = System.IO.Path.GetDirectoryName(RegistryService.GetDefaultClaudeDesktopConfigPath()) ?? "",
        EnabledClients = TargetClientFlags.ClaudeDesktop,
        IsGlobal = true,
      },
      "Codex" => new TargetFolder
      {
        Name = "Codex CLI",
        Path = System.IO.Path.GetDirectoryName(RegistryService.GetDefaultCodexConfigPath()) ?? "",
        EnabledClients = TargetClientFlags.Codex,
        IsGlobal = true,
      },
      "Cursor" => new TargetFolder
      {
        Name = "Cursor",
        Path = RegistryService.GetDefaultCursorConfigPath(),
        EnabledClients = TargetClientFlags.Cursor,
        IsGlobal = true,
      },
      "Windsurf" => new TargetFolder
      {
        Name = "Windsurf",
        Path = RegistryService.GetDefaultWindsurfConfigPath(),
        EnabledClients = TargetClientFlags.Windsurf,
        IsGlobal = true,
      },
      "VsCode" => new TargetFolder
      {
        Name = "VS Code",
        Path = RegistryService.GetDefaultVsCodeConfigPath(),
        EnabledClients = TargetClientFlags.VsCode,
        IsGlobal = true,
      },
      "OpenCode" => new TargetFolder
      {
        Name = "OpenCode",
        Path = RegistryService.GetDefaultOpenCodeConfigPath(),
        EnabledClients = TargetClientFlags.OpenCode,
        IsGlobal = true,
      },
      "Antigravity" => new TargetFolder
      {
        Name = "Antigravity",
        Path = RegistryService.GetDefaultAntigravityConfigPath(),
        EnabledClients = TargetClientFlags.Antigravity,
        IsGlobal = true,
      },
      "Folder" => new TargetFolder
      {
        Name = "New Project",
        Path = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        EnabledClients = projectClients,
      },
      _ => null,
    };

    Close(Result);
  }

  private TargetClientFlags GetProjectClients()
  {
    TargetClientFlags clients = TargetClientFlags.None;
    foreach ((CheckBox box, TargetClientFlags client) in new[]
             {
               (CbClaudeCode, TargetClientFlags.ClaudeCode), (CbOpenCode, TargetClientFlags.OpenCode),
               (CbCodex, TargetClientFlags.Codex), (CbCursor, TargetClientFlags.Cursor),
               (CbVsCode, TargetClientFlags.VsCode), (CbAntigravity, TargetClientFlags.Antigravity),
             })
    {
      if (box.IsChecked == true)
      {
        clients |= client;
      }
    }

    return clients;
  }

  private void CancelButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
  {
    Close(null);
  }
}
