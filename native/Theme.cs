using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace FindXNative
{
    public static class ThemeHelper
    {
        public static Style BuildRoundedButtonStyle(int radius, string hoverHex)
        {
            string xaml = string.Format(
                @"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                         xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
                         TargetType='Button'>
                    <Setter Property='OverridesDefaultStyle' Value='True'/>
                    <Setter Property='Template'>
                        <Setter.Value>
                            <ControlTemplate TargetType='Button'>
                                <Border x:Name='bd'
                                        Background='{{TemplateBinding Background}}'
                                        BorderBrush='{{TemplateBinding BorderBrush}}'
                                        BorderThickness='{{TemplateBinding BorderThickness}}'
                                        CornerRadius='{0}'
                                        Padding='{{TemplateBinding Padding}}'>
                                    <ContentPresenter HorizontalAlignment='{{TemplateBinding HorizontalContentAlignment}}'
                                                      VerticalAlignment='{{TemplateBinding VerticalContentAlignment}}'/>
                                </Border>
                                <ControlTemplate.Triggers>
                                    <Trigger Property='IsMouseOver' Value='True'>
                                        <Setter TargetName='bd' Property='Background' Value='{1}'/>
                                    </Trigger>
                                    <Trigger Property='IsPressed' Value='True'>
                                        <Setter TargetName='bd' Property='Opacity' Value='0.82'/>
                                    </Trigger>
                                    <Trigger Property='IsEnabled' Value='False'>
                                        <Setter TargetName='bd' Property='Opacity' Value='0.45'/>
                                    </Trigger>
                                </ControlTemplate.Triggers>
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Style>", radius, hoverHex);
            return (Style)XamlReader.Parse(xaml);
        }

        public static Style BuildScrollBarStyle(Palette pal)
        {
            string xaml = string.Format(
                @"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                         xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
                         TargetType='ScrollBar'>
                    <Setter Property='OverridesDefaultStyle' Value='True'/>
                    <Setter Property='Width' Value='10'/>
                    <Setter Property='MinWidth' Value='10'/>
                    <Setter Property='Background' Value='Transparent'/>
                    <Setter Property='Template'>
                        <Setter.Value>
                            <ControlTemplate TargetType='ScrollBar'>
                                <Grid Background='Transparent' Margin='2,2,2,2'>
                                    <Track x:Name='PART_Track' IsDirectionReversed='True'>
                                        <Track.DecreaseRepeatButton>
                                            <RepeatButton Command='ScrollBar.PageUpCommand' Opacity='0' Focusable='False'/>
                                        </Track.DecreaseRepeatButton>
                                        <Track.Thumb>
                                            <Thumb>
                                                <Thumb.Style>
                                                    <Style TargetType='Thumb'>
                                                        <Setter Property='OverridesDefaultStyle' Value='True'/>
                                                        <Setter Property='Template'>
                                                            <Setter.Value>
                                                                <ControlTemplate TargetType='Thumb'>
                                                                    <Border x:Name='thumbBd' Background='{0}' CornerRadius='4'/>
                                                                    <ControlTemplate.Triggers>
                                                                        <Trigger Property='IsMouseOver' Value='True'>
                                                                            <Setter TargetName='thumbBd' Property='Background' Value='{1}'/>
                                                                        </Trigger>
                                                                    </ControlTemplate.Triggers>
                                                                </ControlTemplate>
                                                            </Setter.Value>
                                                        </Setter>
                                                    </Style>
                                                </Thumb.Style>
                                            </Thumb>
                                        </Track.Thumb>
                                        <Track.IncreaseRepeatButton>
                                            <RepeatButton Command='ScrollBar.PageDownCommand' Opacity='0' Focusable='False'/>
                                        </Track.IncreaseRepeatButton>
                                    </Track>
                                </Grid>
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Style>", pal.HexScrollThumb, pal.HexScrollThumbHover);
            return (Style)XamlReader.Parse(xaml);
        }

        public static Style BuildListItemStyle(Palette pal)
        {
            string xaml = string.Format(
                @"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                         xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
                         TargetType='ListViewItem'>
                    <Setter Property='OverridesDefaultStyle' Value='True'/>
                    <Setter Property='HorizontalContentAlignment' Value='Stretch'/>
                    <Setter Property='Foreground' Value='{0}'/>
                    <Setter Property='Template'>
                        <Setter.Value>
                            <ControlTemplate TargetType='ListViewItem'>
                                <Border x:Name='rowBd'
                                        Background='Transparent'
                                        BorderBrush='{1}'
                                        BorderThickness='0,0,0,1'
                                        Margin='6,1,6,0'
                                        CornerRadius='6'>
                                    <Grid>
                                        <Border x:Name='accentBar'
                                                Width='3'
                                                Height='20'
                                                CornerRadius='2'
                                                HorizontalAlignment='Left'
                                                VerticalAlignment='Center'
                                                Margin='2,0,0,0'
                                                Background='{2}'
                                                Visibility='Collapsed'/>
                                        <ContentPresenter/>
                                    </Grid>
                                </Border>
                                <ControlTemplate.Triggers>
                                    <Trigger Property='IsMouseOver' Value='True'>
                                        <Setter TargetName='rowBd' Property='Background' Value='{3}'/>
                                    </Trigger>
                                    <Trigger Property='IsSelected' Value='True'>
                                        <Setter TargetName='rowBd' Property='Background' Value='{4}'/>
                                        <Setter TargetName='accentBar' Property='Visibility' Value='Visible'/>
                                    </Trigger>
                                </ControlTemplate.Triggers>
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Style>",
                pal.HexTextPrimary,
                pal.HexBorderSubtle,
                pal.HexBorderAccent,
                pal.HexBgHover,
                pal.HexBgActive);
            return (Style)XamlReader.Parse(xaml);
        }

        public static void StyleContextMenu(ContextMenu cm, Palette pal)
        {
            string menuStyleXaml = string.Format(
                @"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                         xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
                         TargetType='ContextMenu'>
                    <Setter Property='OverridesDefaultStyle' Value='True'/>
                    <Setter Property='SnapsToDevicePixels' Value='True'/>
                    <Setter Property='Template'>
                        <Setter.Value>
                            <ControlTemplate TargetType='ContextMenu'>
                                <Border Background='{0}'
                                        BorderBrush='{1}'
                                        BorderThickness='1'
                                        CornerRadius='9'
                                        Padding='5'>
                                    <Border.Effect>
                                        <DropShadowEffect BlurRadius='18' ShadowDepth='4' Opacity='0.45' Color='#000000'/>
                                    </Border.Effect>
                                    <StackPanel IsItemsHost='True' KeyboardNavigation.DirectionalNavigation='Cycle'/>
                                </Border>
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Style>", pal.HexBgModal, pal.HexBorderSubtle);

            string itemStyleXaml = string.Format(
                @"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                         xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
                         TargetType='MenuItem'>
                    <Setter Property='OverridesDefaultStyle' Value='True'/>
                    <Setter Property='Foreground' Value='{0}'/>
                    <Setter Property='FontSize' Value='12.5'/>
                    <Setter Property='Template'>
                        <Setter.Value>
                            <ControlTemplate TargetType='MenuItem'>
                                <Border x:Name='miBd' Background='Transparent' CornerRadius='5' Padding='10,6,14,6'>
                                    <ContentPresenter ContentSource='Header' VerticalAlignment='Center'/>
                                </Border>
                                <ControlTemplate.Triggers>
                                    <Trigger Property='IsHighlighted' Value='True'>
                                        <Setter TargetName='miBd' Property='Background' Value='{1}'/>
                                    </Trigger>
                                </ControlTemplate.Triggers>
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Style>", pal.HexTextPrimary, pal.HexBgHover);

            cm.Style = (Style)XamlReader.Parse(menuStyleXaml);
            foreach (object obj in cm.Items)
            {
                MenuItem mi = obj as MenuItem;
                if (mi != null)
                {
                    var oldFg = mi.Foreground;
                    mi.Style = (Style)XamlReader.Parse(itemStyleXaml);
                    if (oldFg == pal.Danger) mi.Foreground = pal.Danger;
                }
            }
        }
    }
}
