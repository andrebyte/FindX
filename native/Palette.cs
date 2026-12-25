using System.Windows.Media;

namespace FindXNative
{
    public class Palette
    {
        public Brush BgApp;
        public Brush BgSurface;
        public Brush BgHeader;
        public Brush BgElevated;
        public Brush BgHover;
        public Brush BgHoverStrong;
        public Brush BgActive;
        public Brush BgInput;
        public Brush BgStatus;
        public Brush BgModal;
        public Brush BorderSubtle;
        public Brush BorderDefault;
        public Brush BorderAccent;
        public Brush TextPrimary;
        public Brush TextSecondary;
        public Brush TextMuted;
        public Brush Accent;
        public Brush AccentSoft;
        public Brush Success;
        public Brush Danger;
        public Brush Warning;
        public Brush ScrollThumb;
        public Brush ScrollThumbHover;

        public string HexBgHover;
        public string HexBgHoverStrong;
        public string HexBgActive;
        public string HexBorderAccent;
        public string HexBorderSubtle;
        public string HexBgModal;
        public string HexTextPrimary;
        public string HexScrollThumb;
        public string HexScrollThumbHover;

        public static Palette Dark()
        {
            return new Palette
            {
                BgApp = B("#151A22"),
                BgSurface = B("#222B38"),
                BgHeader = B("#222B38"),
                BgElevated = B("#2B3544"),
                BgHover = B("#222B38"),
                BgHoverStrong = B("#354255"),
                BgActive = B("#3478F6"),
                BgInput = B("#222B38"),
                BgStatus = B("#151A22"),
                BgModal = B("#222B38"),
                BorderSubtle = B("#354151"),
                BorderDefault = B("#354151"),
                BorderAccent = B("#3478F6"),
                TextPrimary = B("#F1F5F9"),
                TextSecondary = B("#CBD5E1"),
                TextMuted = B("#94A3B8"),
                Accent = B("#3478F6"),
                AccentSoft = B("#223553"),
                Success = B("#34D399"),
                Danger = B("#F87171"),
                Warning = B("#FBBF24"),
                ScrollThumb = B("#354151"),
                ScrollThumbHover = B("#4A5A70"),
                HexBgHover = "#222B38",
                HexBgHoverStrong = "#354255",
                HexBgActive = "#3478F6",
                HexBorderAccent = "#3478F6",
                HexBorderSubtle = "#354151",
                HexBgModal = "#222B38",
                HexTextPrimary = "#F1F5F9",
                HexScrollThumb = "#354151",
                HexScrollThumbHover = "#4A5A70"
            };
        }

        public static Palette Light()
        {
            return new Palette
            {
                BgApp = B("#F1F5F9"),
                BgSurface = B("#FFFFFF"),
                BgHeader = B("#FFFFFF"),
                BgElevated = B("#E8EEF6"),
                BgHover = B("#E8EEF6"),
                BgHoverStrong = B("#DDE6F1"),
                BgActive = B("#3478F6"),
                BgInput = B("#FFFFFF"),
                BgStatus = B("#E8EEF6"),
                BgModal = B("#FFFFFF"),
                BorderSubtle = B("#E2E8F0"),
                BorderDefault = B("#CBD5E1"),
                BorderAccent = B("#3478F6"),
                TextPrimary = B("#151A22"),
                TextSecondary = B("#334155"),
                TextMuted = B("#64748B"),
                Accent = B("#3478F6"),
                AccentSoft = B("#DCE9FF"),
                Success = B("#059669"),
                Danger = B("#DC2626"),
                Warning = B("#D97706"),
                ScrollThumb = B("#CBD5E1"),
                ScrollThumbHover = B("#94A3B8"),
                HexBgHover = "#E8EEF6",
                HexBgHoverStrong = "#DDE6F1",
                HexBgActive = "#3478F6",
                HexBorderAccent = "#3478F6",
                HexBorderSubtle = "#E2E8F0",
                HexBgModal = "#FFFFFF",
                HexTextPrimary = "#151A22",
                HexScrollThumb = "#CBD5E1",
                HexScrollThumbHover = "#94A3B8"
            };
        }

        private static SolidColorBrush B(string hex)
        {
            var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex);
            brush.Freeze();
            return brush;
        }
    }
}
