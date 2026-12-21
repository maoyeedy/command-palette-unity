# Development Guide

Repo-specific notes. Boundaries: [`../CLAUDE.md`](../CLAUDE.md).

| Topic | File |
|---|---|
| Scope, UX | [PRODUCT.md](PRODUCT.md) |
| Roadmap | [ROADMAP.md](ROADMAP.md) |
| Unity Hub data formats | [reference/unity/](reference/unity/README.md) |
| Package updates | [DEPENDENCIES.md](DEPENDENCIES.md) |
| Packaging, Store | [PUBLISHING.md](PUBLISHING.md) |
| Errors | [TROUBLESHOOTING.md](TROUBLESHOOTING.md) |

## Setup

Run `just doctor`. First checkout: `just doctor` audits the environment.

## Daily loop

`just build`, `just test`, `just check`; run `just register` after code changes so CmdPal picks up the latest build.
Repo-specific: `just editors`, `just hubfacts` (read-only).

## Test

xUnit covers `ProjectParser`, `HubDatabase`, `HubDataWatcher`, path shortening,
Hub install URI validation. Check UI by hand in Command Palette.

## Settings page

Separate window from palette. `CommandResult.Confirm` cannot show in settings;
destructive actions confirm inline via `FormContent.TemplateJson` swap in `SubmitForm`.

## Code rules

- Trim/AOT-safe, no reflection unless upstream API needs it; `sealed partial` for generators.
- CLSID: `[Guid]` in `UnityExtension.cs` == both `ClassId` entries in `Package.appxmanifest`.
- Package versions only in `Directory.Packages.props`.
- `ProjectParser` swallows exceptions, returns empty list.
- Hub data: only writes are `projects` row inserts/deletes via `HubDatabase`.
  Never read `accounts.db`, never log raw project-record JSON.
