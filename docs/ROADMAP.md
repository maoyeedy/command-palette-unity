# Roadmap

Product scope and current behavior live in [PRODUCT.md](PRODUCT.md); dropped ideas are recorded in
[Rejected](PRODUCT.md#rejected). Open maintenance work below is ordered by priority and does not add
product scope. Close an item only with its evidence, and update or remove it in the same change that
lands the work.

## Open maintenance work

- [ ] **P0 - Decide every preserved ref before cleanup.** Land each unique change as a narrow PR, split
  it further, or record why it stays local or is safe to delete. Done when every preserved ref has an
  explicit decision and no unreviewed ref was deleted.
- [ ] **P0 - Reconcile Hub data and privacy documentation.** Compare the preserved Hub/privacy
  corrections with [PRODUCT.md](PRODUCT.md#scope-decisions) and current `HubDatabase` behavior. Done
  when [PRIVACY.md](../PRIVACY.md), [DEVELOPMENT.md](DEVELOPMENT.md), and
  [docs/reference/unity/](reference/unity/) agree on `hub.db`/WAL and JSON reads, `INSERT OR IGNORE`
  inserts, row deletes, the `accounts.db` prohibition, and the raw-project-JSON
  logging prohibition.
- [ ] **P2 - Synchronize the development guide.** Done when [DEVELOPMENT.md](DEVELOPMENT.md) names the
  current test suites, including `ProjectScanner`, and its code rules match the root invariants without
  maintaining a second drifting copy.

## Shipped in 1.1

- Settings "Add projects to Unity Hub": Explorer multi-folder picker or depth-limited recursive
  folder scan, inline checkbox review, then `INSERT OR IGNORE` into `hub.db` (Unity Hub v4 only).

## Shipped in 1.0

- Refresh automatically when Hub data changes (`hub.db`, `hub.db-wal`, JSON fallback).
- Settings to sort favorites first, hide missing projects, and clear Hub's project list.
- Read `hub.db` (Hub 4) with `projects-v1.json` fallback and the Hub 4 -> Hub 3 downgrade rule.
- Remove from Hub's list (per project, all missing, or all entries; Hub 4 only).
- Visual polish: `~` for `%USERPROFILE%` in subtitles and a star-only favorite badge.
- Missing editor prompt: launch `unityhub://<version>/<changeset>` when a changeset is present, and re-scan the registry on miss.
- Project details pane: editor version, full path, Hub 4 tags, Git repository link/name, render pipeline, and build target.
