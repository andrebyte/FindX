using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace FindXNative
{
    public partial class FindXWindow
    {
        private void StyleLanguageBox()
        {
            string bg = UiKit.Hex(_pal.BgModal);
            string input = UiKit.Hex(_pal.BgInput);
            string text = UiKit.Hex(_pal.TextPrimary);
            string border = UiKit.Hex(_pal.BorderDefault);
            string hover = UiKit.Hex(_pal.BgHoverStrong);
            string accent = UiKit.Hex(_pal.Accent);

            string comboXaml = string.Format(
                @"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                                   xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
                                   TargetType='ComboBox'>
                    <Grid>
                        <ToggleButton Focusable='False' ClickMode='Press'
                                      IsChecked='{{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={{RelativeSource TemplatedParent}}}}'
                                      Background='{0}' BorderBrush='{1}' Foreground='{2}'>
                            <ToggleButton.Template>
                                <ControlTemplate TargetType='ToggleButton'>
                                    <Border x:Name='bd' Background='{{TemplateBinding Background}}' BorderBrush='{{TemplateBinding BorderBrush}}' BorderThickness='1' CornerRadius='7'>
                                        <Path Grid.Column='1' Data='M 0 0 L 4 4 L 8 0' Stroke='{{TemplateBinding Foreground}}' StrokeThickness='1.4'
                                              HorizontalAlignment='Right' Margin='0,0,8,0' VerticalAlignment='Center' Width='8' Height='4'/>
                                    </Border>
                                    <ControlTemplate.Triggers>
                                        <Trigger Property='IsMouseOver' Value='True'>
                                            <Setter TargetName='bd' Property='BorderBrush' Value='{3}'/>
                                        </Trigger>
                                    </ControlTemplate.Triggers>
                                </ControlTemplate>
                            </ToggleButton.Template>
                        </ToggleButton>
                        <ContentPresenter Margin='10,0,24,0' VerticalAlignment='Center' HorizontalAlignment='Left' IsHitTestVisible='False'
                                          Content='{{TemplateBinding SelectionBoxItem}}'
                                          ContentTemplate='{{TemplateBinding SelectionBoxItemTemplate}}'
                                          ContentTemplateSelector='{{TemplateBinding ItemTemplateSelector}}'
                                          TextElement.Foreground='{2}'/>
                        <Popup IsOpen='{{TemplateBinding IsDropDownOpen}}' Placement='Bottom' AllowsTransparency='True' PopupAnimation='Slide' Focusable='False'>
                            <Border Background='{4}' BorderBrush='{1}' BorderThickness='1' CornerRadius='8' Margin='0,4,0,0' Padding='4' MinWidth='{{Binding ActualWidth, RelativeSource={{RelativeSource TemplatedParent}}}}'>
                                <Border.Effect>
                                    <DropShadowEffect BlurRadius='16' ShadowDepth='3' Opacity='0.45' Color='#000000'/>
                                </Border.Effect>
                                <ScrollViewer MaxHeight='180' VerticalScrollBarVisibility='Auto'>
                                    <ItemsPresenter/>
                                </ScrollViewer>
                            </Border>
                        </Popup>
                    </Grid>
                </ControlTemplate>", input, border, text, accent, bg);

            string itemXaml = string.Format(
                @"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                         xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
                         TargetType='ComboBoxItem'>
                    <Setter Property='Foreground' Value='{0}'/>
                    <Setter Property='Background' Value='Transparent'/>
                    <Setter Property='Padding' Value='8,6'/>
                    <Setter Property='HorizontalContentAlignment' Value='Left'/>
                    <Setter Property='Template'>
                        <Setter.Value>
                            <ControlTemplate TargetType='ComboBoxItem'>
                                <Border x:Name='bd' Background='{{TemplateBinding Background}}' CornerRadius='5' Padding='{{TemplateBinding Padding}}'>
                                    <ContentPresenter TextElement.Foreground='{{TemplateBinding Foreground}}'/>
                                </Border>
                                <ControlTemplate.Triggers>
                                    <Trigger Property='IsHighlighted' Value='True'>
                                        <Setter TargetName='bd' Property='Background' Value='{1}'/>
                                        <Setter Property='Foreground' Value='{0}'/>
                                    </Trigger>
                                    <Trigger Property='IsSelected' Value='True'>
                                        <Setter TargetName='bd' Property='Background' Value='{2}'/>
                                        <Setter Property='Foreground' Value='#FFFFFF'/>
                                    </Trigger>
                                </ControlTemplate.Triggers>
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Style>", text, hover, accent);

            _languageBox.Template = (ControlTemplate)XamlReader.Parse(comboXaml);
            _languageBox.ItemContainerStyle = (Style)XamlReader.Parse(itemXaml);
            _languageBox.Background = _pal.BgInput;
            _languageBox.Foreground = _pal.TextPrimary;
            _languageBox.BorderBrush = _pal.BorderDefault;
        }

        private void StyleContextMenu(ContextMenu cm)
        {
            string menuXaml = string.Format(
                @"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                         xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
                         TargetType='ContextMenu'>
                    <Setter Property='OverridesDefaultStyle' Value='True'/>
                    <Setter Property='Template'>
                        <Setter.Value>
                            <ControlTemplate TargetType='ContextMenu'>
                                <Border Background='{0}' BorderBrush='{1}' BorderThickness='1' CornerRadius='8' Padding='4'>
                                    <Border.Effect>
                                        <DropShadowEffect BlurRadius='18' ShadowDepth='4' Opacity='0.4' Color='#000000'/>
                                    </Border.Effect>
                                    <StackPanel IsItemsHost='True'/>
                                </Border>
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Style>", UiKit.Hex(_pal.BgModal), UiKit.Hex(_pal.BorderDefault));

            string itemXaml = string.Format(
                @"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                         xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
                         TargetType='MenuItem'>
                    <Setter Property='Foreground' Value='{0}'/>
                    <Setter Property='OverridesDefaultStyle' Value='True'/>
                    <Setter Property='Template'>
                        <Setter.Value>
                            <ControlTemplate TargetType='MenuItem'>
                                <Border x:Name='bd' Background='Transparent' CornerRadius='5' Padding='10,6'>
                                    <ContentPresenter ContentSource='Header'/>
                                </Border>
                                <ControlTemplate.Triggers>
                                    <Trigger Property='IsHighlighted' Value='True'>
                                        <Setter TargetName='bd' Property='Background' Value='{1}'/>
                                    </Trigger>
                                </ControlTemplate.Triggers>
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Style>", UiKit.Hex(_pal.TextPrimary), UiKit.Hex(_pal.BgHoverStrong));

            cm.Style = (Style)XamlReader.Parse(menuXaml);
            Style itemStyle = (Style)XamlReader.Parse(itemXaml);
            foreach (object obj in cm.Items)
            {
                MenuItem mi = obj as MenuItem;
                if (mi == null) continue;
                bool danger = mi.Foreground == _pal.Danger;
                mi.Style = itemStyle;
                if (danger) mi.Foreground = _pal.Danger;
            }
        }

        private void ApplyTheme()
        {
            _listView.ItemTemplate = UiKit.BuildRowTemplate(UiKit.Hex(_pal.BgElevated));
            Background = _pal.BgApp;
            Foreground = _pal.TextPrimary;
            _rootBorder.Background = _pal.BgApp;

            _headerGrid.Background = _pal.BgHeader;
            _searchSection.Background = _pal.BgSurface;
            _searchSection.BorderBrush = _pal.BorderSubtle;
            _searchBorder.Background = _pal.BgInput;
            _searchBorder.BorderBrush = UiKit.Unfrozen(_searchBox.IsFocused ? _pal.BorderAccent : _pal.BorderDefault);
            _searchBox.Foreground = _pal.TextPrimary;
            _searchBox.CaretBrush = _pal.Accent;

            _colHeaderBar.Background = _pal.BgHeader;
            _colHeaderBar.BorderBrush = _pal.BorderSubtle;
            foreach (UIElement el in ((Grid)_colHeaderBar.Child).Children)
            {
                Button b = el as Button;
                if (b != null) b.Foreground = _pal.TextSecondary;
            }

            _statusBar.Background = _pal.BgStatus;
            _statusBar.BorderBrush = _pal.BorderSubtle;
            _statusCount.Foreground = _pal.TextPrimary;
            _statusTime.Foreground = _pal.Accent;
            _statusState.Foreground = _pal.TextSecondary;
            _statusIndexed.Foreground = _pal.TextSecondary;
            _statusDot.Fill = _indexer.IsIndexing ? _pal.Accent : _pal.Success;
            _headerBadge.Foreground = _pal.TextPrimary;
            _progressBar.Background = _pal.BgElevated;
            _progressBar.Foreground = _pal.Accent;

            foreach (var b in new[] { _rescanBtn, _themeBtn, _settingsBtn })
            {
                b.Background = _pal.BgElevated;
                b.BorderBrush = _pal.BorderDefault;
                b.Foreground = _pal.TextSecondary;
                StackPanel sp = b.Content as StackPanel;
                if (sp != null && sp.Children.Count > 1)
                {
                    TextBlock glyph = sp.Children[0] as TextBlock;
                    TextBlock label = sp.Children[1] as TextBlock;
                    if (glyph != null) glyph.Foreground = _pal.TextMuted;
                    if (label != null) label.Foreground = _pal.TextSecondary;
                }
            }
            StyleLanguageBox();

            // Update named elements
            foreach (UIElement el in ((Grid)_searchBorder.Child).Children)
            {
                TextBlock tb = el as TextBlock;
                if (tb == null) continue;
                if (tb.Name == "SearchIcon") tb.Foreground = _pal.Accent;
                if (tb.Name == "PlaceholderText") tb.Foreground = _pal.TextMuted;
            }

            // Update header badge border & tagline
            Border badge = _headerGrid.Children[1] as Border;
            if (badge != null)
            {
                badge.Background = _pal.BgElevated;
                badge.BorderBrush = _pal.BorderSubtle;
            }
            StackPanel brandStack = _headerGrid.Children[0] as StackPanel;
            if (brandStack != null && brandStack.Children.Count > 1)
            {
                StackPanel txtStack = brandStack.Children[1] as StackPanel;
                if (txtStack != null)
                {
                    ((TextBlock)txtStack.Children[0]).Foreground = _pal.TextPrimary;
                    ((TextBlock)txtStack.Children[1]).Foreground = _pal.TextMuted;
                }
            }

            // ListView row colors
            Style itemStyle = new Style(typeof(ListViewItem));
            itemStyle.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch));
            itemStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(0)));
            itemStyle.Setters.Add(new Setter(Control.MarginProperty, new Thickness(0)));
            itemStyle.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 1)));
            itemStyle.Setters.Add(new Setter(Control.BorderBrushProperty, _pal.BorderSubtle));
            itemStyle.Setters.Add(new Setter(Control.ForegroundProperty, _pal.TextPrimary));
            itemStyle.Setters.Add(new Setter(Control.BackgroundProperty, Brushes.Transparent));

            Trigger hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Control.BackgroundProperty, _pal.BgHover));
            itemStyle.Triggers.Add(hover);

            Trigger sel = new Trigger { Property = ListBoxItem.IsSelectedProperty, Value = true };
            sel.Setters.Add(new Setter(Control.BackgroundProperty, _pal.BgActive));
            sel.Setters.Add(new Setter(Control.BorderBrushProperty, _pal.Accent));
            itemStyle.Triggers.Add(sel);

            _listView.ItemContainerStyle = itemStyle;

            ApplyToggleStyles();
            UpdateChipStyles();
        }

        private void ApplyToggleStyles()
        {
            StyleToggle(_clearBtn, false);
            StyleToggle(_caseBtn, _settings.MatchCase);
            StyleToggle(_pathBtn, _settings.MatchPath);
            StyleToggle(_filesBtn, _onlyFiles);
            StyleToggle(_foldersBtn, _onlyFolders);
        }

        private void StyleToggle(Button btn, bool active)
        {
            btn.Background = active ? _pal.AccentSoft : Brushes.Transparent;
            btn.BorderBrush = active ? _pal.BorderAccent : Brushes.Transparent;
            btn.Foreground = active ? _pal.Accent : _pal.TextMuted;
        }

        private void UpdateChipStyles()
        {
            foreach (Button btn in _chipButtons)
            {
                string tok = btn.Tag as string ?? "";
                bool active = (tok == _activeChipToken);
                btn.Background = active ? _pal.AccentSoft : _pal.BgElevated;
                btn.BorderBrush = active ? _pal.BorderAccent : _pal.BorderSubtle;
                btn.Foreground = active ? _pal.Accent : _pal.TextSecondary;
            }
        }
    }
}
