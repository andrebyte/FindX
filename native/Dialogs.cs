using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FindXNative
{
    public partial class FindXWindow
    {
        private string PromptInput(string title, string label, string initial)
        {
            Window dlg = new Window
            {
                Title = title,
                Icon = Icon,
                Width = 420,
                Height = 165,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = _pal.BgSurface,
                Foreground = _pal.TextPrimary
            };

            StackPanel sp = new StackPanel { Margin = new Thickness(18) };
            sp.Children.Add(new TextBlock { Text = label, Margin = new Thickness(0, 0, 0, 8), FontSize = 13 });
            TextBox tb = new TextBox
            {
                Text = initial,
                Height = 32,
                Padding = new Thickness(8, 0, 8, 0),
                VerticalContentAlignment = VerticalAlignment.Center,
                Background = _pal.BgInput,
                Foreground = _pal.TextPrimary,
                BorderBrush = _pal.BorderDefault
            };
            sp.Children.Add(tb);

            StackPanel btns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
            Button ok = new Button { Content = T("ok"), Width = 84, Height = 30, IsDefault = true, Background = _pal.Accent, Foreground = Brushes.White, BorderThickness = new Thickness(0), Margin = new Thickness(0, 0, 8, 0) };
            Button cancel = new Button { Content = T("cancel"), Width = 84, Height = 30, IsCancel = true, Background = _pal.BgElevated, Foreground = _pal.TextPrimary, BorderBrush = _pal.BorderDefault };
            string result = null;
            ok.Click += (s, e) => { result = tb.Text.Trim(); dlg.DialogResult = true; };
            btns.Children.Add(ok);
            btns.Children.Add(cancel);
            sp.Children.Add(btns);
            dlg.Content = sp;
            dlg.SourceInitialized += (s, e) => WindowSupport.ApplyDarkTitleBar(dlg, _settings.DarkTheme);
            tb.Focus();
            tb.SelectAll();
            dlg.ShowDialog();
            return result;
        }

        private void OpenSettingsDialog()
        {
            Window dlg = new Window
            {
                Title = T("settingsTitle"),
                Icon = Icon,
                Width = 480,
                Height = 460,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = _pal.BgSurface,
                Foreground = _pal.TextPrimary
            };

            StackPanel sp = new StackPanel { Margin = new Thickness(20) };
            sp.Children.Add(new TextBlock { Text = T("drives"), FontSize = 14, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 8) });

            List<CheckBox> driveChecks = new List<CheckBox>();
            foreach (DriveInfo d in Indexer.GetFixedDrives())
            {
                string letter = d.RootDirectory.FullName.TrimEnd('\\');
                bool isChecked = _settings.SelectedDrives.Count == 0 || _settings.SelectedDrives.Contains(letter);
                CheckBox cb = new CheckBox
                {
                    Content = string.Format(T("driveLine"), letter, d.DriveFormat, FormatHelper.FormatBytes(d.AvailableFreeSpace), FormatHelper.FormatBytes(d.TotalSize)),
                    Tag = letter,
                    IsChecked = isChecked,
                    Foreground = _pal.TextPrimary,
                    Margin = new Thickness(0, 3, 0, 3)
                };
                driveChecks.Add(cb);
                sp.Children.Add(cb);
            }

            CheckBox hiddenCb = new CheckBox
            {
                Content = T("hidden"),
                IsChecked = _settings.IndexHidden,
                Foreground = _pal.TextPrimary,
                Margin = new Thickness(0, 14, 0, 4)
            };
            CheckBox confirmCb = new CheckBox
            {
                Content = T("confirm"),
                IsChecked = _settings.ConfirmDelete,
                Foreground = _pal.TextPrimary,
                Margin = new Thickness(0, 4, 0, 14)
            };
            sp.Children.Add(hiddenCb);
            sp.Children.Add(confirmCb);

            sp.Children.Add(new TextBlock { Text = T("excluded"), FontSize = 13, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 6) });
            TextBox exBox = new TextBox
            {
                Text = string.Join(Environment.NewLine, _settings.ExcludedFolders),
                AcceptsReturn = true,
                Height = 110,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = _pal.BgInput,
                Foreground = _pal.TextPrimary,
                BorderBrush = _pal.BorderDefault,
                Padding = new Thickness(6)
            };
            sp.Children.Add(exBox);

            StackPanel btns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 16, 0, 0) };
            Button saveBtn = new Button { Content = T("saveScan"), Height = 32, Padding = new Thickness(14, 0, 14, 0), Background = _pal.Accent, Foreground = Brushes.White, BorderThickness = new Thickness(0), Margin = new Thickness(0, 0, 8, 0) };
            Button cancelBtn = new Button { Content = T("cancel"), Height = 32, Padding = new Thickness(14, 0, 14, 0), Background = _pal.BgElevated, Foreground = _pal.TextPrimary, BorderBrush = _pal.BorderDefault, IsCancel = true };

            saveBtn.Click += (s, e) =>
            {
                _settings.SelectedDrives.Clear();
                foreach (var cb in driveChecks)
                    if (cb.IsChecked == true) _settings.SelectedDrives.Add(cb.Tag.ToString());
                _settings.IndexHidden = hiddenCb.IsChecked == true;
                _settings.ConfirmDelete = confirmCb.IsChecked == true;
                _settings.ExcludedFolders.Clear();
                foreach (string line in exBox.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string t = line.Trim();
                    if (t.Length > 0) _settings.ExcludedFolders.Add(t);
                }
                Indexer.SaveSettings(_settings);
                dlg.Close();
                StartScan();
            };

            btns.Children.Add(saveBtn);
            btns.Children.Add(cancelBtn);
            sp.Children.Add(btns);
            dlg.Content = sp;
            dlg.SourceInitialized += (s, e) => WindowSupport.ApplyDarkTitleBar(dlg, _settings.DarkTheme);
            dlg.ShowDialog();
        }
    }
}
