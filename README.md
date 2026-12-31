# Project Launcher for Unity

A PowerToys Command Palette extension that lets Unity developers find and open their projects without opening Unity Hub.

![Command Palette listing projects with their editor versions and a details pane](docs/assets/Screenshot.png)

## Start

[![Get it from Microsoft](https://get.microsoft.com/images/en-us%20dark.svg)](https://apps.microsoft.com/detail/9nvsjz72ltz3)

Then open Command Palette and run **Projects for Unity** (called "Unity Projects" up to version 1.1.0).

The Microsoft Store is the only supported install. The packages on [Releases](https://github.com/maoyeedy/command-palette-unity/releases) are snapshots of tagged builds.

## What it does

- Lists the projects Unity Hub knows about by recency, name or editor version, with favorites first and version groups if you like.
- Opens a project straight in its matching Unity Editor. If that version is missing, it can ask Unity Hub to install it.
- Shows path, last modified time, tags, Git repository, render pipeline and target platform beside the list, when Unity Hub has recorded them.
- Opens the project folder, a console or the solution file, and copies the path.
- Removes one, all missing or all entries from Unity Hub's list, after you confirm. Project folders are not deleted.
- Adds projects from disk to Unity Hub's list: pick folders or scan a parent folder, then confirm the selection.

## Good to know

- Needs Windows 10 version 2004 or later (x64 or Arm64), [PowerToys](https://learn.microsoft.com/en-us/windows/powertoys/) with Command Palette enabled, and Unity Hub 3 or 4.
- Adding and removing need Unity Hub 4. With Unity Hub 3 the list is read-only.
- A project opens only with its exact editor version.
- The folder scan goes four levels deep and shows at most 50 new projects.
- The only Unity Hub data it changes is the project list, and only when you ask. Existing entries are never edited.
- Your project data is not collected or sent anywhere: see the [privacy policy](PRIVACY.md).

## Development

See [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md).

## License

Open source under the [MIT license](LICENSE.md). Project Launcher for Unity is not sponsored by or affiliated with Unity Technologies or its affiliates. Unity is a trademark or registered trademark of Unity Technologies or its affiliates in the U.S. and elsewhere.
