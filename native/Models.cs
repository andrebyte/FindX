using System;
using System.Collections.Generic;

namespace FindXNative
{
    public class FileItem
    {
        public string Name { get; set; }
        public string NameLower { get; set; }
        public string FolderPath { get; set; }
        public string FullPath { get; set; }
        public string Ext { get; set; }
        public bool IsDir { get; set; }
        public long Size { get; set; }
        public long ModifiedTicks { get; set; }

        public string DisplaySize
        {
            get { return IsDir ? "—" : FormatHelper.FormatBytes(Size); }
        }

        public static string FolderLabel = "KLASÖR";
        public static string FileLabel = "DOSYA";

        public string DisplayType
        {
            get
            {
                if (IsDir) return FolderLabel;
                return string.IsNullOrEmpty(Ext) ? FileLabel : Ext.ToUpperInvariant();
            }
        }

        public string DisplayDate
        {
            get { return FormatHelper.FormatDate(ModifiedTicks); }
        }

        public string IconGlyph
        {
            get
            {
                if (IsDir) return "\uE8B7"; // Folder
                switch (Ext)
                {
                    case "jpg":
                    case "jpeg":
                    case "png":
                    case "gif":
                    case "webp":
                    case "bmp":
                    case "svg":
                    case "ico":
                        return "\uEB9F"; // Picture
                    case "mp4":
                    case "mkv":
                    case "avi":
                    case "mov":
                    case "wmv":
                    case "webm":
                        return "\uE714"; // Video
                    case "mp3":
                    case "wav":
                    case "flac":
                    case "ogg":
                    case "m4a":
                    case "aac":
                        return "\uEC4F"; // Music
                    case "pdf":
                    case "doc":
                    case "docx":
                    case "txt":
                    case "md":
                    case "rtf":
                    case "xls":
                    case "xlsx":
                    case "ppt":
                    case "pptx":
                        return "\uE8A5"; // Document
                    case "zip":
                    case "rar":
                    case "7z":
                    case "tar":
                    case "gz":
                        return "\uF012"; // Archive
                    case "exe":
                    case "msi":
                    case "bat":
                    case "cmd":
                    case "ps1":
                        return "\uE756"; // App/Cmd
                    case "cs":
                    case "rs":
                    case "py":
                    case "js":
                    case "ts":
                    case "tsx":
                    case "jsx":
                    case "html":
                    case "css":
                    case "json":
                    case "xml":
                    case "sql":
                    case "cpp":
                    case "c":
                    case "h":
                    case "java":
                        return "\uE943"; // Code
                    default:
                        return "\uE7C3"; // Generic file
                }
            }
        }

        public string IconColorHex
        {
            get
            {
                if (IsDir) return "#F5B942";
                switch (Ext)
                {
                    case "jpg":
                    case "jpeg":
                    case "png":
                    case "gif":
                    case "webp":
                    case "bmp":
                    case "svg":
                    case "ico":
                        return "#38BDF8";
                    case "mp4":
                    case "mkv":
                    case "avi":
                    case "mov":
                    case "wmv":
                    case "webm":
                        return "#A78BFA";
                    case "mp3":
                    case "wav":
                    case "flac":
                    case "ogg":
                    case "m4a":
                    case "aac":
                        return "#F472B6";
                    case "pdf":
                        return "#F87171";
                    case "doc":
                    case "docx":
                    case "txt":
                    case "md":
                    case "xls":
                    case "xlsx":
                    case "ppt":
                    case "pptx":
                        return "#60A5FA";
                    case "zip":
                    case "rar":
                    case "7z":
                    case "tar":
                    case "gz":
                        return "#FBBF24";
                    case "exe":
                    case "msi":
                    case "bat":
                    case "cmd":
                    case "ps1":
                        return "#4ADE80";
                    case "cs":
                    case "rs":
                    case "py":
                    case "js":
                    case "ts":
                    case "tsx":
                    case "jsx":
                    case "html":
                    case "css":
                    case "json":
                    case "xml":
                    case "sql":
                    case "cpp":
                    case "c":
                    case "h":
                    case "java":
                        return "#34D399";
                    default:
                        return "#94A3B8";
                }
            }
        }
    }

    public enum SortField
    {
        Name,
        Path,
        Size,
        Extension,
        Modified
    }

    public enum SizeCompare
    {
        Gt,
        Gte,
        Lt,
        Lte,
        Eq
    }

    public class SizeFilter
    {
        public SizeCompare Op { get; set; }
        public long Bytes { get; set; }
    }

    public class ParsedQuery
    {
        public List<string> Terms = new List<string>();
        public HashSet<string> Extensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public List<string> Folders = new List<string>();
        public List<SizeFilter> SizeFilters = new List<SizeFilter>();
        public HashSet<string> Drives = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public long? ModifiedAfterTicks;
        public long? ModifiedBeforeTicks;
        public bool OnlyFiles;
        public bool OnlyFolders;

        public bool IsEmpty
        {
            get
            {
                return Terms.Count == 0 && Extensions.Count == 0 && Folders.Count == 0
                    && SizeFilters.Count == 0 && Drives.Count == 0
                    && !ModifiedAfterTicks.HasValue && !ModifiedBeforeTicks.HasValue
                    && !OnlyFiles && !OnlyFolders;
            }
        }
    }

    public class AppSettings
    {
        public bool DarkTheme = true;
        public int AppearanceVersion = 0;
        public string Language = "tr";
        public bool MatchCase = false;
        public bool MatchPath = false;
        public bool IndexHidden = false;
        public bool ConfirmDelete = true;
        public List<string> SelectedDrives = new List<string>();
        public List<string> ExcludedFolders = new List<string>
        {
            "C:\\Windows\\WinSxS",
            "C:\\Windows\\System32\\config",
            "C:\\Windows\\Installer",
            "C:\\$Recycle.Bin",
            "C:\\System Volume Information",
            "C:\\Recovery"
        };
    }

    public static class FormatHelper
    {
        private static readonly string[] Units = { "B", "KB", "MB", "GB", "TB" };

        public static string FormatBytes(long bytes)
        {
            if (bytes <= 0) return "0 B";
            double val = bytes;
            int idx = 0;
            while (val >= 1024 && idx < Units.Length - 1)
            {
                val /= 1024;
                idx++;
            }
            return val >= 10 || idx == 0
                ? string.Format("{0:0} {1}", val, Units[idx])
                : string.Format("{0:0.0} {1}", val, Units[idx]);
        }

        public static string FormatDate(long ticks)
        {
            if (ticks <= 0) return "—";
            try
            {
                DateTime dt = new DateTime(ticks, DateTimeKind.Utc).ToLocalTime();
                DateTime now = DateTime.Now;
                if (dt.Date == now.Date)
                    return "Bugün " + dt.ToString("HH:mm");
                if (dt.Date == now.Date.AddDays(-1))
                    return "Dün " + dt.ToString("HH:mm");
                return dt.ToString("dd.MM.yyyy HH:mm");
            }
            catch
            {
                return "—";
            }
        }
    }
}
