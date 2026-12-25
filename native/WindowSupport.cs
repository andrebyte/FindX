using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FindXNative
{
    /// <summary>Window chrome and embedded brand artwork helpers.</summary>
    public static class WindowSupport
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        public static void ApplyDarkTitleBar(Window window, bool dark)
        {
            try
            {
                IntPtr hwnd = new WindowInteropHelper(window).Handle;
                if (hwnd == IntPtr.Zero) return;
                int value = dark ? 1 : 0;
                // 20 = DWMWA_USE_IMMERSIVE_DARK_MODE (Windows 10 2004+ / 11),
                // 19 = the same attribute on older Windows 10 builds.
                if (DwmSetWindowAttribute(hwnd, 20, ref value, sizeof(int)) != 0)
                    DwmSetWindowAttribute(hwnd, 19, ref value, sizeof(int));
            }
            catch
            {
                // Older systems without dwmapi: keep the default title bar.
            }
        }

        public static ImageSource LoadEmbeddedImage(string name)
        {
            try
            {
                BitmapImage bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri("pack://application:,,,/" + name, UriKind.Absolute);
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
            catch
            {
                return null;
            }
        }

        public static FrameworkElement CreateBrandBadge(double size)
        {
            ImageSource src = LoadEmbeddedImage("icon.png");
            if (src != null)
            {
                Image img = new Image
                {
                    Width = size,
                    Height = size,
                    Source = src,
                    Stretch = Stretch.Uniform
                };
                RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
                return img;
            }

            // Fallback when the executable was compiled without embedded brand resources.
            return new Border
            {
                Width = size,
                Height = size,
                CornerRadius = new CornerRadius(size * 0.26),
                Background = new LinearGradientBrush(
                    (Color)ColorConverter.ConvertFromString("#3478F6"),
                    (Color)ColorConverter.ConvertFromString("#5B9BFF"),
                    45),
                Child = new TextBlock
                {
                    Text = "\uE721",
                    FontFamily = new FontFamily("Segoe MDL2 Assets"),
                    FontSize = 14,
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
        }
    }
}
