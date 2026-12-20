# Command Palette Unity Extension

Repo-specific invariants for the Unity extension. Shared conventions:
[`../../CLAUDE.md`](../../CLAUDE.md). Shared dev docs: [`../../docs/`](../../docs/).

Solo-developer repo: direct push to `master` is the default. Release tags (`v*`) are protected.

Command Palette extension: lists Unity Hub projects (`%APPDATA%\UnityHub\hub.db`, Hub 3 fallback `projects-v1.json`) and opens them in the Unity Editor. Out-of-process COM server, MSIX-packaged, trimmed/AOT.

Read before acting: `docs/PRODUCT.md` (scope, UX), `docs/ROADMAP.md` (roadmap).
Topic docs: `docs/DEPENDENCIES.md`, `docs/TROUBLESHOOTING.md`, `docs/PUBLISHING.md`, `docs/ctx7.md`.
Shared: `../../docs/cmdpal-dev.md` (dev loop, troubleshooting), `../../docs/dependency-rules.md` (package rules).

## Invariants

- CLSID: `[Guid]` in `UnityExtension.cs` == both `ClassId` entries in `Package.appxmanifest`.
- `just versions` passes (csproj and manifest versions agree); the tag build fails otherwise.
- Trim/AOT-safe code, no reflection unless an upstream API needs it; keep `sealed partial` where generators need it.
- Package versions only in `Directory.Packages.props`; local tool versions in `.config/dotnet-tools.json`; `just pins` passes.
- `ProjectParser` swallows exceptions and returns an empty list on failure.
- Settings and palette are separate windows: `CommandResult.Confirm` shows only in the palette, so settings actions confirm inline in their Adaptive Card.
- Hub data: the only writes are `hub.db` `projects` row inserts (`INSERT OR IGNORE` new projects) and deletes (one or all) via `HubDatabase`; nothing else under `%APPDATA%\UnityHub`. Never read `accounts.db`, never log or show raw project-record JSON.
- After any Hub data change, re-check `PRIVACY.md`, `docs/DEVELOPMENT.md`, and `docs/reference/unity/` against this invariant and `docs/PRODUCT.md`.
- Never run, require or bundle the Unity CLI (`unity`); `docs/reference/unity/cli.md` is reference only.
- Details pane metadata: use `DetailsTags` (`[new Tag(value)]`) for plain-text rows and `DetailsLink` only with a valid absolute `Uri`.
- No Markdown under `UnityExtension/`.
- Read upstream source via `../../powertoys/` sparse checkout, never a repo-local `./vendor/` checkout.

## Maintenance contracts

- Keep locked/upstream skills and mirrored instruction files byte-for-byte; do not reformat or ASCII-normalize them. Locally authored skills remain editable.
- `skills-lock.json` `computedHash` is the installed skills CLI's whole-folder hash, not only `SKILL.md`. After skill edits, explicitly verify folder hashes and canonical `.agents/skills` state.
- Skill additions, removals and renames update `skills-lock.json`, hook exemptions, and every docs/`.github` reference in the same change.
- When editing hooks, limit fixer exemptions to content intended to remain byte-for-byte and keep JSON/XML validation independent of `Test-Text` so NUL-containing/UTF-16 files are still validated.
