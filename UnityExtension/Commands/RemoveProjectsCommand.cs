using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace UnityExtension;

/// <summary>
/// Asks for confirmation, then deletes the projects' rows from Hub 4's hub.db (like
/// `unity projects remove`). Project folders on disk are never touched.
/// </summary>
internal sealed partial class RemoveProjectsCommand : InvokableCommand
{
    private readonly IReadOnlyList<UnityProject> _projects;
    private readonly Action _onRemoved;

    public RemoveProjectsCommand(IReadOnlyList<UnityProject> projects, Action onRemoved)
    {
        _projects = projects;
        _onRemoved = onRemoved;
        Name =
            projects.Count == 1
                ? "Remove from Unity Hub"
                : $"Remove {projects.Count} missing projects from Unity Hub";
        Icon = Resources.IconRemove;
    }

    public override CommandResult Invoke()
    {
        var description =
            _projects.Count == 1
                ? $"{_projects[0].Title}\n{_projects[0].Path}\n\nThe project folder stays on disk, but its favorite star and tags are lost."
                : "Their favorite stars and tags are lost. Projects on a drive that is not connected count as missing too.";

        return CommandResult.Confirm(
            new ConfirmationArgs
            {
                Title = _projects.Count == 1 ? "Remove from Unity Hub?" : $"{Name}?",
                Description = description,
                PrimaryCommand = new ConfirmedCommand(_projects, _onRemoved),
                IsPrimaryCommandCritical = true,
            }
        );
    }

    /// <summary>Asks the same question from Enter on a project whose folder is missing.</summary>
    internal CommandResult ConfirmMissing() =>
        CommandResult.Confirm(
            new ConfirmationArgs
            {
                Title = "Project folder not found",
                Description =
                    $"{_projects[0].Title}\n{_projects[0].Path}\n\nRemove it from Unity Hub? Its favorite star and tags are lost. If it is on a drive that is not connected, connect the drive instead.",
                PrimaryCommand = new ConfirmedCommand(_projects, _onRemoved),
                IsPrimaryCommandCritical = true,
            }
        );

    private sealed partial class ConfirmedCommand : InvokableCommand
    {
        private readonly IReadOnlyList<UnityProject> _projects;
        private readonly Action _onRemoved;

        public ConfirmedCommand(IReadOnlyList<UnityProject> projects, Action onRemoved)
        {
            _projects = projects;
            _onRemoved = onRemoved;
            Name = "Remove";
            Icon = Resources.IconRemove;
        }

        public override CommandResult Invoke()
        {
            var dbPath = Path.Combine(Resources.UnityHubDir, "hub.db");
            var removed = _projects.Count(p => HubDatabase.TryRemoveProject(dbPath, p.Path));
            _onRemoved();

            if (removed == _projects.Count)
            {
                // The refreshed list already shows the result.
                return CommandResult.KeepOpen();
            }

            return CommandResult.ShowToast(
                new ToastArgs
                {
                    Message =
                        $"Removed {removed} of {_projects.Count} projects from Unity Hub. Unity Hub may be busy; try again.",
                    Result = CommandResult.KeepOpen(),
                }
            );
        }
    }
}
