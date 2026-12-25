using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace FindXNative
{
    /// <summary>Reusable WPF control factories and animation helpers.</summary>
    public static class UiKit
    {
        internal static DataTemplate BuildRowTemplate(string typeBadge)
        {
            string xaml =
                @"<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                                xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
                    <Grid Height='36' Margin='14,0,10,0'>
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width='320'/>
                            <ColumnDefinition Width='*'/>
                            <ColumnDefinition Width='100'/>
                            <ColumnDefinition Width='84'/>
                            <ColumnDefinition Width='145'/>
                        </Grid.ColumnDefinitions>
                        <StackPanel Grid.Column='0' Orientation='Horizontal' VerticalAlignment='Center' Margin='0,0,10,0'>
                            <TextBlock Text='{Binding IconGlyph}' Foreground='{Binding IconColorHex}'
                                       FontFamily='Segoe MDL2 Assets' FontSize='15' Margin='0,0,9,0' VerticalAlignment='Center'/>
                            <TextBlock Text='{Binding Name}' VerticalAlignment='Center' TextTrimming='CharacterEllipsis' FontWeight='Medium' FontSize='12.8'/>
                        </StackPanel>
                        <TextBlock Grid.Column='1' Text='{Binding FolderPath}' VerticalAlignment='Center' Opacity='0.62'
                                   TextTrimming='CharacterEllipsis' Margin='0,0,12,0' FontSize='12'/>
                        <TextBlock Grid.Column='2' Text='{Binding DisplaySize}' VerticalAlignment='Center' HorizontalAlignment='Right'
                                   Opacity='0.8' Margin='0,0,12,0' FontSize='12'/>
                        <Border Grid.Column='3' VerticalAlignment='Center' HorizontalAlignment='Left' CornerRadius='4'
                                Padding='6,1,6,1' Background='" + typeBadge + @"'>
                            <TextBlock Text='{Binding DisplayType}' FontSize='10' FontWeight='SemiBold' Opacity='0.88'/>
                        </Border>
                        <TextBlock Grid.Column='4' Text='{Binding DisplayDate}' VerticalAlignment='Center' Opacity='0.78' FontSize='12'/>
                    </Grid>
                </DataTemplate>";
            return (DataTemplate)XamlReader.Parse(xaml);
        }

        internal static Button CreateIconButton(string glyph, string tooltip)
        {
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal };
            sp.Children.Add(new TextBlock
            {
                Text = glyph,
                FontFamily = new FontFamily("Segoe MDL2 Assets"),
                FontSize = 13,
                Margin = new Thickness(0, 0, 6, 0),
                VerticalAlignment = VerticalAlignment.Center
            });
            sp.Children.Add(new TextBlock { Text = tooltip, FontSize = 12, VerticalAlignment = VerticalAlignment.Center });

            return new Button
            {
                Content = sp,
                Padding = new Thickness(10, 6, 10, 6),
                Margin = new Thickness(4, 0, 0, 0),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand,
                ToolTip = tooltip
            };
        }

        internal static Button CreateToggleChip(string text, string tooltip)
        {
            return new Button
            {
                Content = text,
                ToolTip = tooltip,
                Padding = new Thickness(8, 4, 8, 4),
                Margin = new Thickness(3, 0, 0, 0),
                BorderThickness = new Thickness(1),
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Cursor = Cursors.Hand
            };
        }

        internal static string Hex(Brush brush)
        {
            Color c = ((SolidColorBrush)brush).Color;
            return string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
        }

        internal static SolidColorBrush Unfrozen(Brush brush)
        {
            return new SolidColorBrush(((SolidColorBrush)brush).Color);
        }

        internal static void Fade(UIElement target, double from, double to, int ms)
        {
            if (target == null) return;
            target.BeginAnimation(UIElement.OpacityProperty, null);
            var anim = new DoubleAnimation(from, to, TimeSpan.FromMilliseconds(ms))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };
            target.BeginAnimation(UIElement.OpacityProperty, anim);
        }

        internal static void AnimateBorder(Border border, Color to)
        {
            SolidColorBrush brush = border.BorderBrush as SolidColorBrush;
            if (brush == null || brush.IsFrozen)
            {
                brush = new SolidColorBrush(to);
                border.BorderBrush = brush;
            }
            brush.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(to, TimeSpan.FromMilliseconds(170))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            });
        }

        internal static string ShortenPath(string p, int max)
        {
            if (string.IsNullOrEmpty(p) || p.Length <= max) return p;
            return "..." + p.Substring(p.Length - max + 3);
        }
    }
}
