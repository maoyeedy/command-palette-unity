# Development Guide

Repo-specific development notes for the Unity extension. Shared prerequisites,
daily loop, troubleshooting, and packaging: [`../../../docs/cmdpal-dev.md`](../../../docs/cmdpal-dev.md).
Dependency rules: [`../../../docs/dependency-rules.md`](../../../docs/dependency-rules.md).

| Topic | File |
|---|---|
| Scope, UX | [PRODUCT.md](PRODUCT.md) |
| Roadmap | [ROADMAP.md](ROADMAP.md) |
| Unity Hub / CLI data formats | [reference/unity/](reference/unity/README.md) |
| NuGet, tool, hook updates | [DEPENDENCIES.md](DEPENDENCIES.md) |
| Packaging, signing, Store | [PUBLISHING.md](PUBLISHING.md) |
| Errors and known warnings | [TROUBLESHOOTING.md](TROUBLESHOOTING.md) |
| Upstream extension template | [PowerToys `ExtensionTemplate`](https://github.com/microsoft/PowerToys/tree/main/src/modules/cmdpal/ExtensionTemplate/TemplateCmdPalExtension) |

The project started from that template. `Program.cs`, `UnityExtension.cs`, the publish profiles
and the packaging parts of the csproj should stay close to it; diff against it when bumping
`Microsoft.CommandPalette.Extensions`.

## Machine setup

Install with winget, then run `just doctor`. Windows App Runtime, VCLibs and UI.Xaml arrive as MSIX
dependencies; do not install them by hand.

First checkout: `just hooks` once per clone.

```powershell
winget install --exact --id Microsoft.WindowsSDK.10.0.26100 --version 10.0.26100.7705 --source winget
winget pin add --exact --id Microsoft.WindowsSDK.10.0.26100 --version 10.0.26100.7705
winget install --exact --id Microsoft.DotNet.SDK.11 --source winget
winget install --exact --id Microsoft.PowerShell --source winget
winget install --exact --id Git.Git --source winget
winget install --exact --id Microsoft.PowerToys --source winget
winget install --exact --id Microsoft.WinAppCli --source winget
winget install --exact --id 9P53PC5S0PHJ --source msstore
```

### Upstream source

Agents read the Command Palette SDK, Toolkit, and extension template from the farm's
sparse checkout at `../../../powertoys/` (gitignored at farm level). Update with
`git -C ../../../powertoys pull`.

The CmdPal gallery fork (`maoyeedy/CmdPal-Extensions`) is not cloned locally; clone it on demand
only when gallery metadata changes (see [PUBLISHING.md](PUBLISHING.md#cmdpal-gallery)).

## Daily loop

See [`../../../docs/cmdpal-dev.md`](../../../docs/cmdpal-dev.md) for the standard loop.
Repo-specific additions:

- `just editors` lists usable editors from the installer registry (read-only)
- `just hubfacts` prints masked local Hub facts used in `docs/reference/unity/` (read-only)
- `just vendor` / `just vendor-update` are deprecated -- use `../../../powertoys/` instead

## Test

`UnityExtension.Tests` (xUnit) covers `ProjectParser`, `HubDatabase`, `HubDataWatcher`, path
shortening, and Hub install URI validation (the WAL test needs `pwsh`). Check UI and commands
by hand in Command Palette; [PRODUCT.md](PRODUCT.md#current-behavior) lists expected behavior.

## Settings page

The settings page is a separate window from the palette. `CommandResult.Confirm` is a
`ContentDialog` owned by the palette window, so it cannot show in settings; destructive settings
actions confirm inline by swapping `FormContent.TemplateJson` in `SubmitForm`. See `SettingsPage.cs`.

## Debug

Attach to `UnityExtension.exe` after `just register`. Useful breakpoints: provider constructor,
`UnityExtensionPage.GetItems`, `OpenUnityCommand.Invoke`, `ProjectParser`, `EditorParser`.

## Code rules

- Trim/AOT-safe, no reflection unless an upstream API needs it; keep `sealed partial` where generators need it.
- CLSID: `[Guid]` in `UnityExtension.cs` equals both `ClassId` entries in `Package.appxmanifest`.
- Package versions only in `Directory.Packages.props`.
- `ProjectParser` swallows exceptions and returns an empty list.
- Hub data: the only writes delete `projects` rows in `hub.db` via `HubDatabase` (one or all);
  never read `accounts.db`, never log raw project-record JSON.
