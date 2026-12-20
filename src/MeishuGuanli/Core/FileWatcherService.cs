using System.IO;

namespace MeishuGuanli.Core;

public sealed class FileWatcherService : IDisposable
{
    private readonly object _gate = new();
    private readonly List<FileSystemWatcher> _watchers = [];
    private Timer? _debounceTimer;
    private List<string> _rootPaths = [];
    private bool _showHidden;
    private IReadOnlyCollection<string> _ignoredNames = [];
    private readonly int _debounceMs;

    public event Action<string>? LibraryChanged;

    public FileWatcherService(int debounceMs = 400)
    {
        _debounceMs = debounceMs;
    }

    public void Watch(string rootPath, bool showHiddenDirectories, IReadOnlyCollection<string> ignoredNames)
    {
        WatchMany([rootPath], showHiddenDirectories, ignoredNames);
    }

    public void WatchMany(IReadOnlyList<string> rootPaths, bool showHiddenDirectories, IReadOnlyCollection<string> ignoredNames)
    {
        lock (_gate)
        {
            StopInternal();
            _rootPaths = rootPaths
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Select(p => Path.GetFullPath(p).TrimEnd('\\', '/'))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            _showHidden = showHiddenDirectories;
            _ignoredNames = ignoredNames.ToArray();

            foreach (var rootPath in _rootPaths)
            {
                if (!Directory.Exists(rootPath))
                    continue;

                try
                {
                    var watcher = new FileSystemWatcher(rootPath)
                    {
                        IncludeSubdirectories = true,
                        InternalBufferSize = 65536,
                        NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite | NotifyFilters.Size
                    };

                    watcher.Created += OnFsEvent;
                    watcher.Changed += OnFsEvent;
                    watcher.Deleted += OnFsEvent;
                    watcher.Renamed += OnRenamedEvent;
                    watcher.Error += OnErrorEvent;
                    watcher.EnableRaisingEvents = true;

                    _watchers.Add(watcher);
                }
                catch
                {
                    // Non-fatal; manual F5 refresh remains available
                }
            }
        }
    }

    private void OnFsEvent(object sender, FileSystemEventArgs e)
    {
        if (IsIgnoredPath(e.FullPath))
            return;
        ScheduleNotify();
    }

    private void OnRenamedEvent(object sender, RenamedEventArgs e)
    {
        if (IsIgnoredPath(e.FullPath) && IsIgnoredPath(e.OldFullPath))
            return;
        ScheduleNotify();
    }

    private void OnErrorEvent(object sender, ErrorEventArgs e)
    {
        ScheduleNotify();
    }

    private bool IsIgnoredPath(string fullPath)
    {
        if (_showHidden || _rootPaths.Count == 0)
            return false;

        try
        {
            string? matchingRoot = null;
            foreach (var r in _rootPaths)
            {
                if (fullPath.StartsWith(r, StringComparison.OrdinalIgnoreCase) &&
                    (fullPath.Length == r.Length || fullPath[r.Length] == Path.DirectorySeparatorChar || fullPath[r.Length] == Path.AltDirectorySeparatorChar))
                {
                    if (matchingRoot is null || r.Length > matchingRoot.Length)
                        matchingRoot = r;
                }
            }

            if (matchingRoot is null)
                return false;

            string rel = Path.GetRelativePath(matchingRoot, fullPath);
            string[] segments = rel.Split(['\\', '/'], StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < segments.Length; i++)
            {
                string seg = segments[i];
                bool isLast = i == segments.Length - 1;
                if (seg.StartsWith('.') && (!isLast || Directory.Exists(fullPath)))
                    return true;
                foreach (var ignored in _ignoredNames)
                {
                    if (string.Equals(seg, ignored, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
        }
        catch
        {
            return false;
        }
        return false;
    }

    private void ScheduleNotify()
    {
        lock (_gate)
        {
            _debounceTimer?.Dispose();
            _debounceTimer = new Timer(_ =>
            {
                string root;
                lock (_gate)
                {
                    root = _rootPaths.Count > 0 ? _rootPaths[0] : string.Empty;
                }
                LibraryChanged?.Invoke(root);
            }, null, _debounceMs, Timeout.Infinite);
        }
    }

    private void StopInternal()
    {
        _debounceTimer?.Dispose();
        _debounceTimer = null;

        foreach (var watcher in _watchers)
        {
            try
            {
                watcher.EnableRaisingEvents = false;
                watcher.Created -= OnFsEvent;
                watcher.Changed -= OnFsEvent;
                watcher.Deleted -= OnFsEvent;
                watcher.Renamed -= OnRenamedEvent;
                watcher.Error -= OnErrorEvent;
                watcher.Dispose();
            }
            catch
            {
                // Ignore disposal errors
            }
        }
        _watchers.Clear();
    }

    public void Dispose()
    {
        lock (_gate)
        {
            StopInternal();
        }
    }
}
