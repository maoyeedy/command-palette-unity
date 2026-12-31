# Product

Single source for what the extension does and how it looks. What comes next is in
[ROADMAP.md](ROADMAP.md). Technical background: [reference/unity/](reference/unity/README.md).

## Purpose

Open any Unity project from Command Palette in one keystroke, without starting Unity Hub. The
extension reads Hub's local data and starts the Unity Editor itself.

Project Launcher for Unity is not sponsored by or affiliated with Unity Technologies or its affiliates. Unity is a trademark or registered trademark of Unity Technologies or its affiliates in the U.S. and elsewhere.

Local data only: no network, no Unity account.

## Scope decisions

| Decision | Choice | Why |
|---|---|---|
| Hub versions | **Hub 4 first, Hub 3 still supported** | Hub 4 is current, but the JSON reader already exists and costs little to keep |
| Project source | `hub.db` if it exists and `meta.projects_json_migrated = '1'`, else `projects-v1.json` minus `excludedProjectFolders.json` | Hub 4 stops updating the JSON after it imports it |
| Hub 4 -> Hub 3 downgrade | Use whichever of `hub.db` / `projects-v1.json` was modified more recently | Otherwise Hub 3 edits would be hidden behind a stale `hub.db` |
| Writes to Hub data | **Deletes and new-row inserts on `hub.db` `projects` only:** "Remove from list" deletes one row, Danger zone deletes all rows, and Settings "Add projects to Unity Hub" inserts new rows (`INSERT OR IGNORE`, never modifying existing rows). Nothing else under `%APPDATA%\UnityHub` | Same kind of write as `unity projects add` / `remove` (verified, see [cli.md](reference/unity/cli.md)). Any wider write risks existing project metadata |
| Unity CLI | **Reference only.** The extension never runs, requires or bundles it | Most users have only Hub. We study its commands, UX and data writes, then implement what we need ourselves |
| Hub 3 users | Read-only: list, open, Explorer. No remove | Hub 3 is end-of-life (3.22.6); its list lives in JSON we don't write |
| Editor launch | `Unity.exe -projectPath "<path>"`, started directly | Hub does not need to be running |
| Platform | Windows x64 and arm64, PowerToys Command Palette | |

## Current behavior

One top-level command, **Projects for Unity**, opens the page of the same name.

| Element | Behavior |
|---|---|
| Order | Ordered by `Sort projects by` (default newest `lastModified` first; also supports `Name (A-Z)` and `Editor version`). Favorites first if enabled; optionally grouped under `Unity <version>` section headers by editor version |
| Title | Hub's project title, or the folder name |
| Subtitle | Project path (with `~` for `%USERPROFILE%`) |
| Tags | Star icon (gold, tooltip "Favorite"), "Missing" (red), and `Unity <version>` when editor version grouping is off. Grouped rows do not repeat the section's version |
| Icon | Unity logo, or a "missing" icon |
| Details | Details pane (toggled by `Show details pane`) showing relative `Last modified` time, full path (clickable link to open in Explorer when present; the list cuts long ones), Unity Hub tags, Git repository (clickable link for GitHub/GitLab), render pipeline, and target platform (omitting empty fields). The editor version stays in the row or section header instead of being repeated. Values use Unity Hub names such as `Built-in` and `Windows 64-bit` |
| Enter | Opens the project in its matching editor (re-scanning the registry on miss). Missing editor with a known changeset prompts to install via `unityhub://<version>/<changeset>`; otherwise toasts "Unity <version> is not installed. Install it in Unity Hub.". Missing folder asks whether to remove the project from Unity Hub (Unity Hub v4 only; otherwise toasts "Project folder not found") |
| More commands | Kept `<= 5` commands and grouped by verb (`Open ...` -> `Copy ...` -> a separator -> critical `Remove ...` at the bottom): when folder exists, `Show in Explorer` (`Ctrl+Shift+E`, secondary action), `Open solution` (`Ctrl+Shift+S`, when a `.sln`/`.slnx` exists in the project root), and `Open in Console` (`Ctrl+Shift+R`); always `Copy path` (`Ctrl+Shift+C`); Unity Hub v4 only `Remove from Unity Hub` (`Ctrl+Shift+Delete`, confirm, deletes the `hub.db` row), and on missing projects with >1 missing `Remove n missing projects from Unity Hub` |
| Empty states | `No Unity projects found` with a hint to add or open a project in Unity Hub; `No matching Unity projects` when search has no matches; `All Unity projects are missing` with a settings hint when `Hide missing projects` hides every entry |
| Settings page | The extension's real settings page (provider `Settings`), with preferences, **Add projects to Unity Hub** (inline Explorer multi-folder picker or depth-limited recursive folder scan -> inline checkbox review -> `INSERT OR IGNORE` into `hub.db`; Unity Hub v4 only), and a **Danger zone**: a "Remove all projects from Unity Hub" button, an inline two-step confirm inside the settings card (CmdPal's `CommandResult.Confirm` dialog belongs to the palette window, not the settings window), then all `hub.db` project rows are deleted. No project folder is deleted. Unity Hub v4 only |
| Data source | `hub.db` (Hub 4), else `projects-v1.json` minus `excludedProjectFolders.json`; see scope decisions. Unreadable `hub.db` -> empty list. Watches Hub data files (`hub.db`, `hub.db-wal`, `projects-v1.json`, `excludedProjectFolders.json`) and refreshes the open list automatically on change |

Settings:

| Setting | Default |
|---|---|
| Sort projects by | Recently modified |
| Show favorites first | on |
| Group by editor version | on |
| Hide missing projects | off |
| Show details pane | on |

### UI wording and layout

- **User-facing terminology**: Always write `Unity Hub` and `Unity Hub v4` in UI copy; never use internal shorthand (`Hub 4`, `Hub 3`, `Hub list`).
- **Command labels**: Keep verbs clear and concise (`Open in Unity`, `Show in Explorer`, `Open solution`, `Open in Console`, `Copy path`, `Remove from Unity Hub`).
- **More menu budget and order**: Keep `<= 5` commands grouped by verb (`Open ...` -> `Copy ...` -> a separator -> critical `Remove ...` at the bottom).
- **Descriptions**: Say what the label does not (a consequence, where a value comes from, what is required), or leave the description out. Never restate the label.
- **Settings labels and defaults**: Use plain, intuitive labels; default discoverable features on (`Group by editor version`, `Show details pane`) so users see them immediately and can disable them if unwanted.

Editors are found through the registry (`HKCU`/`HKLM\SOFTWARE\Unity Technologies\Installer`) and
matched by exact version.

## Roadmap

Tracked in [ROADMAP.md](ROADMAP.md), ordered by priority.

## Rejected

Decided against; don't propose again without new facts.

| Idea | Why not |
|---|---|
| Extension-local favorites or hide list | Hub is the single source of truth; a second list drifts from it and confuses users |
| Running the Unity CLI (PATH or Hub 4's copy) | Not installed for most users, slow to start, output can change between versions. It stays a reference |
| Bundling the Unity CLI | Proprietary, and redundant with the reference-only rule |
| Writing Hub 3 JSON (`projects-v1.json`, `excludedProjectFolders.json`) | Hub 3 is end-of-life; Hub 4 ignores the JSON after migration |
| Overwriting the timestamp in Hub data | Hub owns it; no user benefit worth a write |
| Any `hub.db` write that modifies existing rows or other tables | Favorites, tags, titles are edited in Hub; only row deletes and new-row `INSERT OR IGNORE` are performed |
| Open a project with a different installed editor | Unity projects are version-bound; a mismatched version can upgrade or break the project. Hub's Installs page stays the place to choose editors |
| List installed editors and their paths inside CmdPal | Duplicates Hub's Installs page and offers no launch action |
| "Installing <version>" status from `install-state.db` | Transient, usually empty second database; the launcher cannot act on the status, so watching it costs more than the rare state is worth |
| Project tools: clean, size | `clean` deletes Library/Temp (destructive); `size` needs a slow live scan. Both belong to Hub/the CLI, which stays reference-only |
| Projects Hub doesn't list (Editor `RecentlyUsedProjectPaths` registry fallback) | Rejected as overkill: requires reading `ProjectVersion.txt` from disk, recency order is unverified, and adds a second non-Hub project type without tags, favorites, or remove |
| Custom `tag:` search syntax | Rejected as overkill: converting `ListPage` to `DynamicListPage` replaces Command Palette's built-in fuzzy search for minimal gain; tags are shown in the Details pane instead |
| Per-project editor arguments (`projectsInfo.json` `cliArgs`) | Rejected as overkill: rarely set; Unity Hub remains the place for custom launch flags |
| Details pane `HeroImage` (Unity logo) | Redundant with the list row icon and wastes vertical space above the project title |
| Rendering details pane metadata in `Details.Body` Markdown | Command Palette's host `DetailsPane.xaml` keeps fixed margins on empty `Body` (`0,4,0,24`) and `Content` (`0,4,0,16`) rows that extensions cannot collapse; replacing `Metadata` with Markdown loses native `DetailsTags`/`DetailsLink` styling and hits light-theme contrast issues. Keep native `Title` + `Metadata` without `HeroImage` |
| Extra More commands (`Open on GitHub/GitLab`, `Open Unity Hub`) | Keeps the More menu `<= 5` commands grouped by verb (`Open` -> `Copy` -> red `Remove` at the bottom); GitHub/GitLab is already a clickable link in the Details pane |
