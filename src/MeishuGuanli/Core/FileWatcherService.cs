using System.IO;

namespace MeishuGuanli.Core;

public sealed class FileWatcherService : IDisposable
{
    private readonly object _gate = new();
    private FileSystemWatcher? _watcher;
    private Timer? _debounceTimer;
    private string _rootPath = string.Empty;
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
        lock (_gate)
        {
            StopInternal();
            _rootPath = rootPath;
            _showHidden = showHiddenDirectories;
            _ignoredNames = ignoredNames.ToArray();

            if (string.IsNullOrWhiteSpace(rootPath) || !Directory.Exists(rootPath))
                return;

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

                _watcher = watcher;
            }
            catch
            {
                // Non-fatal; manual F5 refresh remains available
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
        // Buffer overflow or transient watcher error -> trigger full debounced refresh
        ScheduleNotify();
    }

    private bool IsIgnoredPath(string fullPath)
    {
        if (_showHidden || string.IsNullOrEmpty(_rootPath))
            return false;

        try
        {
            string rel = Path.GetRelativePath(_rootPath, fullPath);
            string[] segments = rel.Split(['\\', '/'], StringSplitOptions.RemoveEmptyEntries);
            // Check directory segments (all except potentially last file name, or all if dir)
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
                    root = _rootPath;
                }
                LibraryChanged?.Invoke(root);
            }, null, _debounceMs, Timeout.Infinite);
        }
    }

    private void StopInternal()
    {
        _debounceTimer?.Dispose();
        _debounceTimer = null;

        if (_watcher is not null)
        {
            _watcher.EnableRaisingEvents = false;
            _watcher.Created -= OnFsEvent;
            _watcher.Changed -= OnFsEvent;
            _watcher.Deleted -= OnFsEvent;
            _watcher.Renamed -= OnRenamedEvent;
            _watcher.Error -= OnErrorEvent;
            _watcher.Dispose();
            _watcher = null;
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            StopInternal();
        }
    }
}
