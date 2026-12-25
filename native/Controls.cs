using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace FindXNative
{
    public partial class FindXWindow
    {
        private void AddSortHeader(Grid parent, int col, string title, SortField field, HorizontalAlignment align)
        {
            Button btn = new Button
            {
                Content = title,
                Tag = field,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                HorizontalContentAlignment = align,
                VerticalContentAlignment = VerticalAlignment.Center,
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Cursor = Cursors.Hand,
                Padding = col == 2 ? new Thickness(0, 0, 12, 0) : new Thickness(0)
            };
            btn.Click += (s, e) =>
            {
                if (_sortBy == field) _sortDesc = !_sortDesc;
                else { _sortBy = field; _sortDesc = (field == SortField.Size || field == SortField.Modified); }
                RunSearchAsync();
            };
            _columnHeaders.Add(btn);
            Grid.SetColumn(btn, col);
            parent.Children.Add(btn);
        }

        private Button CreateFilterChip(string label, string token)
        {
            Button btn = new Button
            {
                Content = label,
                Tag = token,
                Padding = new Thickness(11, 4, 11, 4),
                Margin = new Thickness(0, 0, 6, 4),
                BorderThickness = new Thickness(1),
                FontSize = 11.5,
                Cursor = Cursors.Hand
            };
            btn.Click += (s, e) =>
            {
                _activeChipToken = token;
                if (string.IsNullOrEmpty(token))
                {
                    _searchBox.Text = "";
                }
                else
                {
                    _searchBox.Text = token;
                    _searchBox.CaretIndex = _searchBox.Text.Length;
                }
                UpdateChipStyles();
                _searchBox.Focus();
            };
            return btn;
        }

        private ContextMenu BuildContextMenu()
        {
            ContextMenu cm = new ContextMenu();
            cm.Items.Add(MenuItem(T("open"), (s, e) => OpenSelected()));
            cm.Items.Add(MenuItem(T("show"), (s, e) => OpenSelectedLocation()));
            cm.Items.Add(MenuItem(T("copy"), (s, e) => CopySelectedPath()));
            cm.Items.Add(new Separator());
            cm.Items.Add(MenuItem(T("rename"), (s, e) => RenameSelected()));
            cm.Items.Add(MenuItem(T("props"), (s, e) => ShowSelectedProperties()));
            cm.Items.Add(new Separator());
            MenuItem del = MenuItem(T("delete"), (s, e) => DeleteSelected());
            del.Foreground = _pal.Danger;
            cm.Items.Add(del);
            StyleContextMenu(cm);
            return cm;
        }

        private MenuItem MenuItem(string header, RoutedEventHandler onClick)
        {
            MenuItem mi = new MenuItem { Header = header };
            mi.Click += onClick;
            return mi;
        }
    }
}
