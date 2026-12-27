# Privacy Policy for Project Launcher for Unity

Project Launcher for Unity is a Microsoft PowerToys Command Palette extension for finding and opening local Unity projects.

## Data accessed by the app

The app reads, on your device only:

- Unity Hub's project list in `%APPDATA%\UnityHub`: `hub.db` (Unity Hub 4), or `projects-v1.json` and `excludedProjectFolders.json` (Unity Hub 3, or until Unity Hub 4 has imported the list). It may contain project names, file paths, editor versions, favorites, Hub tags, build settings and Git repository names.
- The listed project folders, to see whether they exist and contain a solution file.
- Folders you pick when adding projects, including their subfolders when you choose a scan: folder names and dates, and each project's `ProjectSettings\ProjectVersion.txt`.
- The locations of installed Unity Editors, from the `SOFTWARE\Unity Technologies\Installer` registry keys under `HKEY_CURRENT_USER` and `HKEY_LOCAL_MACHINE`.

## How data is used

The app uses this information only to list your projects in Command Palette, to add the ones you pick to Unity Hub, and to open them.

## Data collection and transmission

Project Launcher for Unity does not collect, upload, sell, share, or transmit Unity project information to the developer or to any third party.

The app does not require a user account and does not include analytics, advertising, or telemetry.

## Local changes

In Unity Hub's data, the app changes only project rows in `hub.db`, and only when you ask it to: adding the projects you pick (new rows only -- existing rows and their metadata are never modified) and removing a project from the list, or clearing the list entirely. No project folder or editor setting is changed, and nothing else under `%APPDATA%\UnityHub` is written.

The app also saves its own display preferences in its app data folder, and copies a project path to the clipboard when you ask.

## Local app behavior

When you choose an action, the app starts the installed Unity Editor, File Explorer, a console or your solution file, or opens a Git repository page or a Unity Hub install link.

## Trademarks

Project Launcher for Unity is not sponsored by or affiliated with Unity Technologies or its affiliates. Unity is a trademark or registered trademark of Unity Technologies or its affiliates in the U.S. and elsewhere.

## Contact

For support, questions, or privacy-related requests, please use the project's GitHub repository:

https://github.com/maoyeedy/command-palette-unity
