using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FindXNative
{
    public class Indexer
    {
        private readonly object _lock = new object();
        private List<FileItem> _items = new List<FileItem>();
        private readonly List<FileSystemWatcher> _watchers = new List<FileSystemWatcher>();
        private CancellationTokenSource _cts;

        public event Action<int, string> ProgressChanged;
        public event Action<int, bool> IndexCompleted;

        public bool IsIndexing { get; private set; }
        public int Count
        {
            get
            {
                lock (_lock) return _items.Count;
            }
        }

        public List<FileItem> Snapshot()
        {
            lock (_lock)
            {
                return _items;
            }
        }

        public static string CacheDirectory
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "FindX");
                Directory.CreateDirectory(dir);
                return dir;
            }
        }

        public static string CacheFilePath
        {
            get { return Path.Combine(CacheDirectory, "index.bin"); }
        }

        public static string SettingsFilePath
        {
            get { return Path.Combine(CacheDirectory, "settings.cfg"); }
        }

        public bool LoadCache()
        {
            string path = CacheFilePath;
            if (!File.Exists(path)) return false;

            try
            {
                List<FileItem> loaded = new List<FileItem>(65536);
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536))
                using (BinaryReader br = new BinaryReader(fs))
                {
                    int magic = br.ReadInt32();
                    if (magic != 0x464E4458) return false; // "FNDX"
                    int version = br.ReadInt32();
                    if (version != 1) return false;
                    int count = br.ReadInt32();
                    if (count < 0 || count > 20000000) return false;

                    loaded.Capacity = Math.Min(count, 2000000);
                    for (int i = 0; i < count; i++)
                    {
                        string fullPath = br.ReadString();
                        string name = br.ReadString();
                        string folder = br.ReadString();
                        string ext = br.ReadString();
                        bool isDir = br.ReadBoolean();
                        long size = br.ReadInt64();
                        long modTicks = br.ReadInt64();

                        loaded.Add(new FileItem
                        {
                            FullPath = fullPath,
                            Name = name,
                            NameLower = name.ToLowerInvariant(),
                            FolderPath = folder,
                            Ext = ext,
                            IsDir = isDir,
                            Size = size,
                            ModifiedTicks = modTicks
                        });
                    }
                }

                lock (_lock)
                {
                    _items = loaded;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void SaveCache(List<FileItem> data)
        {
            string tmpPath = CacheFilePath + ".tmp";
            string finalPath = CacheFilePath;
            try
            {
                using (FileStream fs = new FileStream(tmpPath, FileMode.Create, FileAccess.Write, FileShare.None, 65536))
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    bw.Write(0x464E4458); // "FNDX"
                    bw.Write(1);          // version
                    bw.Write(data.Count);
                    for (int i = 0; i < data.Count; i++)
                    {
                        FileItem item = data[i];
                        bw.Write(item.FullPath ?? "");
                        bw.Write(item.Name ?? "");
                        bw.Write(item.FolderPath ?? "");
                        bw.Write(item.Ext ?? "");
                        bw.Write(item.IsDir);
                        bw.Write(item.Size);
                        bw.Write(item.ModifiedTicks);
                    }
                }
                if (File.Exists(finalPath))
                    File.Delete(finalPath);
                File.Move(tmpPath, finalPath);
            }
            catch
            {
                try { if (File.Exists(tmpPath)) File.Delete(tmpPath); } catch { }
            }
        }

        public static List<DriveInfo> GetFixedDrives()
        {
            List<DriveInfo> result = new List<DriveInfo>();
            try
            {
                foreach (DriveInfo d in DriveInfo.GetDrives())
                {
                    if ((d.DriveType == DriveType.Fixed || d.DriveType == DriveType.Removable) && d.IsReady)
                        result.Add(d);
                }
            }
            catch { }
            return result;
        }

        public void Cancel()
        {
            if (_cts != null)
            {
                try { _cts.Cancel(); } catch { }
            }
        }

        public void StartWatchersOnly(AppSettings settings)
        {
            Task.Run(() =>
            {
                List<string> roots = new List<string>();
                if (settings.SelectedDrives != null && settings.SelectedDrives.Count > 0)
                {
                    foreach (string d in settings.SelectedDrives)
                    {
                        string root = d.EndsWith("\\") ? d : d + "\\";
                        if (Directory.Exists(root)) roots.Add(root);
                    }
                }
                else
                {
                    foreach (DriveInfo d in GetFixedDrives())
                        roots.Add(d.RootDirectory.FullName);
                }

                HashSet<string> excluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string ex in settings.ExcludedFolders)
                {
                    string clean = (ex ?? "").Trim().TrimEnd('\\', '/');
                    if (clean.Length > 0) excluded.Add(clean);
                }

                RestartWatchers(roots, excluded);
            });
        }

        public void StartFullScan(AppSettings settings)
        {
            Cancel();
            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;
            IsIndexing = true;

            Task.Run(() =>
            {
                List<string> roots = new List<string>();
                if (settings.SelectedDrives != null && settings.SelectedDrives.Count > 0)
                {
                    foreach (string d in settings.SelectedDrives)
                    {
                        string root = d.EndsWith("\\") ? d : d + "\\";
                        if (Directory.Exists(root)) roots.Add(root);
                    }
                }
                else
                {
                    foreach (DriveInfo d in GetFixedDrives())
                    {
                        roots.Add(d.RootDirectory.FullName);
                    }
                }

                HashSet<string> excluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string ex in settings.ExcludedFolders)
                {
                    string clean = (ex ?? "").Trim().TrimEnd('\\', '/');
                    if (clean.Length > 0) excluded.Add(clean);
                }

                ConcurrentBag<FileItem> bag = new ConcurrentBag<FileItem>();
                int scannedCount = 0;
                long lastReportTicks = Environment.TickCount;

                // Two-phase fast parallel scan: collect top-level folders, then process in parallel
                foreach (string root in roots)
                {
                    if (token.IsCancellationRequested) break;

                    ConcurrentQueue<string> queue = new ConcurrentQueue<string>();
                    queue.Enqueue(root);

                    // Seed first level so threads can fan out immediately
                    try
                    {
                        foreach (string sub in Directory.EnumerateDirectories(root))
                        {
                            if (IsExcluded(sub, excluded)) continue;
                            AddEntry(sub, true, bag, ref scannedCount, settings.IndexHidden);
                            queue.Enqueue(sub);
                        }
                        foreach (string f in Directory.EnumerateFiles(root))
                        {
                            AddEntry(f, false, bag, ref scannedCount, settings.IndexHidden);
                        }
                    }
                    catch { }

                    // Remove root itself from double-scanning
                    string dummy;
                    queue.TryDequeue(out dummy);

                    int workers = Math.Max(2, Math.Min(Environment.ProcessorCount, 8));
                    Task[] tasks = new Task[workers];
                    for (int w = 0; w < workers; w++)
                    {
                        tasks[w] = Task.Run(() =>
                        {
                            string dir;
                            while (!token.IsCancellationRequested && queue.TryDequeue(out dir))
                            {
                                try
                                {
                                    foreach (string sub in Directory.EnumerateDirectories(dir))
                                    {
                                        if (token.IsCancellationRequested) return;
                                        if (IsExcluded(sub, excluded)) continue;

                                        bool added = AddEntry(sub, true, bag, ref scannedCount, settings.IndexHidden);
                                        if (added) queue.Enqueue(sub);
                                    }
                                }
                                catch { }

                                try
                                {
                                    foreach (string f in Directory.EnumerateFiles(dir))
                                    {
                                        if (token.IsCancellationRequested) return;
                                        AddEntry(f, false, bag, ref scannedCount, settings.IndexHidden);
                                    }
                                }
                                catch { }

                                long now = Environment.TickCount;
                                if (now - lastReportTicks > 180)
                                {
                                    Interlocked.Exchange(ref lastReportTicks, now);
                                    var handler = ProgressChanged;
                                    if (handler != null) handler(scannedCount, dir);
                                }
                            }
                        }, token);
                    }

                    try { Task.WaitAll(tasks); } catch { }
                }

                List<FileItem> finalList = new List<FileItem>(bag);
                if (!token.IsCancellationRequested)
                {
                    // Update live snapshot immediately
                    lock (_lock)
                    {
                        _items = finalList;
                    }

                    // Persist cache in background
                    Task.Run(() => SaveCache(finalList));

                    // Start real-time watchers
                    RestartWatchers(roots, excluded);
                }

                IsIndexing = false;
                var doneHandler = IndexCompleted;
                if (doneHandler != null)
                    doneHandler(Count, token.IsCancellationRequested);
            });
        }

        private bool AddEntry(string path, bool isDir, ConcurrentBag<FileItem> bag, ref int count, bool includeHidden)
        {
            try
            {
                if (isDir)
                {
                    DirectoryInfo di = new DirectoryInfo(path);
                    if (!includeHidden && (di.Attributes & FileAttributes.Hidden) != 0 && (di.Attributes & FileAttributes.System) != 0)
                        return false;

                    string name = di.Name;
                    bag.Add(new FileItem
                    {
                        FullPath = path,
                        Name = name,
                        NameLower = name.ToLowerInvariant(),
                        FolderPath = di.Parent != null ? di.Parent.FullName : path,
                        Ext = "",
                        IsDir = true,
                        Size = 0,
                        ModifiedTicks = di.LastWriteTimeUtc.Ticks
                    });
                }
                else
                {
                    FileInfo fi = new FileInfo(path);
                    if (!includeHidden && (fi.Attributes & FileAttributes.Hidden) != 0 && (fi.Attributes & FileAttributes.System) != 0)
                        return false;

                    string name = fi.Name;
                    string ext = fi.Extension;
                    if (ext.StartsWith(".")) ext = ext.Substring(1);
                    ext = ext.ToLowerInvariant();

                    bag.Add(new FileItem
                    {
                        FullPath = path,
                        Name = name,
                        NameLower = name.ToLowerInvariant(),
                        FolderPath = fi.DirectoryName ?? "",
                        Ext = ext,
                        IsDir = false,
                        Size = fi.Length,
                        ModifiedTicks = fi.LastWriteTimeUtc.Ticks
                    });
                }
                Interlocked.Increment(ref count);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsExcluded(string path, HashSet<string> excluded)
        {
            string clean = path.TrimEnd('\\', '/');
            if (excluded.Contains(clean)) return true;

            string name = Path.GetFileName(clean);
            if (!string.IsNullOrEmpty(name))
            {
                if (excluded.Contains(name)) return true;
                if (name.Equals("$Recycle.Bin", StringComparison.OrdinalIgnoreCase)) return true;
                if (name.Equals("System Volume Information", StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        public void RemoveItem(string fullPath)
        {
            lock (_lock)
            {
                List<FileItem> next = new List<FileItem>(_items.Count);
                string prefix = fullPath.TrimEnd('\\') + "\\";
                for (int i = 0; i < _items.Count; i++)
                {
                    FileItem it = _items[i];
                    if (it.FullPath.Equals(fullPath, StringComparison.OrdinalIgnoreCase)) continue;
                    if (it.FullPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
                    next.Add(it);
                }
                _items = next;
            }
        }

        public void UpsertItem(string fullPath)
        {
            try
            {
                bool isDir = Directory.Exists(fullPath);
                if (!isDir && !File.Exists(fullPath))
                {
                    RemoveItem(fullPath);
                    return;
                }

                FileItem entry;
                if (isDir)
                {
                    DirectoryInfo di = new DirectoryInfo(fullPath);
                    entry = new FileItem
                    {
                        FullPath = di.FullName,
                        Name = di.Name,
                        NameLower = di.Name.ToLowerInvariant(),
                        FolderPath = di.Parent != null ? di.Parent.FullName : di.FullName,
                        Ext = "",
                        IsDir = true,
                        Size = 0,
                        ModifiedTicks = di.LastWriteTimeUtc.Ticks
                    };
                }
                else
                {
                    FileInfo fi = new FileInfo(fullPath);
                    string ext = fi.Extension.TrimStart('.').ToLowerInvariant();
                    entry = new FileItem
                    {
                        FullPath = fi.FullName,
                        Name = fi.Name,
                        NameLower = fi.Name.ToLowerInvariant(),
                        FolderPath = fi.DirectoryName ?? "",
                        Ext = ext,
                        IsDir = false,
                        Size = fi.Length,
                        ModifiedTicks = fi.LastWriteTimeUtc.Ticks
                    };
                }

                lock (_lock)
                {
                    List<FileItem> next = new List<FileItem>(_items);
                    int existingIdx = -1;
                    for (int i = 0; i < next.Count; i++)
                    {
                        if (next[i].FullPath.Equals(entry.FullPath, StringComparison.OrdinalIgnoreCase))
                        {
                            existingIdx = i;
                            break;
                        }
                    }
                    if (existingIdx >= 0) next[existingIdx] = entry;
                    else next.Add(entry);
                    _items = next;
                }
            }
            catch { }
        }

        private void RestartWatchers(List<string> roots, HashSet<string> excluded)
        {
            foreach (var w in _watchers)
            {
                try { w.EnableRaisingEvents = false; w.Dispose(); } catch { }
            }
            _watchers.Clear();

            foreach (string root in roots)
            {
                try
                {
                    FileSystemWatcher fsw = new FileSystemWatcher(root)
                    {
                        IncludeSubdirectories = true,
                        NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.Size | NotifyFilters.LastWrite
                    };
                    fsw.Created += (s, e) => { if (!IsExcluded(e.FullPath, excluded)) UpsertItem(e.FullPath); };
                    fsw.Deleted += (s, e) => RemoveItem(e.FullPath);
                    fsw.Renamed += (s, e) =>
                    {
                        RemoveItem(e.OldFullPath);
                        if (!IsExcluded(e.FullPath, excluded)) UpsertItem(e.FullPath);
                    };
                    fsw.EnableRaisingEvents = true;
                    _watchers.Add(fsw);
                }
                catch { }
            }
        }

        public static AppSettings LoadSettings()
        {
            AppSettings s = new AppSettings();
            string path = SettingsFilePath;
            if (!File.Exists(path)) return s;
            try
            {
                string[] lines = File.ReadAllLines(path);
                bool customExcluded = false;
                List<string> exList = new List<string>();
                foreach (string raw in lines)
                {
                    string line = raw.Trim();
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim();
                    string v = line.Substring(eq + 1).Trim();
                    if (k == "dark") s.DarkTheme = v == "1";
                    else if (k == "appearance") int.TryParse(v, out s.AppearanceVersion);
                    else if (k == "language" && (v == "tr" || v == "en" || v == "de")) s.Language = v;
                    else if (k == "case") s.MatchCase = v == "1";
                    else if (k == "path") s.MatchPath = v == "1";
                    else if (k == "hidden") s.IndexHidden = v == "1";
                    else if (k == "confirm") s.ConfirmDelete = v == "1";
                    else if (k == "drive" && v.Length > 0) s.SelectedDrives.Add(v);
                    else if (k == "exclude" && v.Length > 0) { customExcluded = true; exList.Add(v); }
                }
                if (customExcluded) s.ExcludedFolders = exList;
            }
            catch { }
            return s;
        }

        public static void SaveSettings(AppSettings s)
        {
            try
            {
                List<string> lines = new List<string>
                {
                    "dark=" + (s.DarkTheme ? "1" : "0"),
                    "appearance=" + s.AppearanceVersion,
                    "language=" + s.Language,
                    "case=" + (s.MatchCase ? "1" : "0"),
                    "path=" + (s.MatchPath ? "1" : "0"),
                    "hidden=" + (s.IndexHidden ? "1" : "0"),
                    "confirm=" + (s.ConfirmDelete ? "1" : "0")
                };
                foreach (string d in s.SelectedDrives) lines.Add("drive=" + d);
                foreach (string e in s.ExcludedFolders) lines.Add("exclude=" + e);
                File.WriteAllLines(SettingsFilePath, lines);
            }
            catch { }
        }
    }
}
