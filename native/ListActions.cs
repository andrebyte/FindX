using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace FindXNative
{
    public partial class FindXWindow
    {
        private FileItem SelectedItem
        {
            get { return _listView.SelectedItem as FileItem; }
        }

        private void OpenSelected()
        {
            FileItem it = SelectedItem;
            if (it == null) return;
            try
            {
                Process.Start(new ProcessStartInfo { FileName = it.FullPath, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(T("openFail"), ex.Message), "FindX", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenSelectedLocation()
        {
            FileItem it = SelectedItem;
            if (it == null) return;
            try
            {
                if (it.IsDir)
                    Process.Start("explorer.exe", "\"" + it.FullPath + "\"");
                else
                    Process.Start("explorer.exe", "/select,\"" + it.FullPath + "\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(T("folderFail"), ex.Message), "FindX", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CopySelectedPath()
        {
            FileItem it = SelectedItem;
            if (it == null) return;
            try
            {
                Clipboard.SetText(it.FullPath);
                _statusState.Text = string.Format(T("copied"), it.Name);
            }
            catch { }
        }

        private void DeleteSelected()
        {
            FileItem it = SelectedItem;
            if (it == null) return;

            if (_settings.ConfirmDelete)
            {
                MessageBoxResult r = MessageBox.Show(
                    string.Format(T("confirmDelete"), it.FullPath),
                    T("confirmTitle"),
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);
                if (r != MessageBoxResult.Yes) return;
            }

            try
            {
                if (it.IsDir) Directory.Delete(it.FullPath, true);
                else File.Delete(it.FullPath);
                _indexer.RemoveItem(it.FullPath);
                _statusState.Text = string.Format(T("deleted"), it.Name);
                RunSearchAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(T("deleteFail"), ex.Message), "FindX", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RenameSelected()
        {
            FileItem it = SelectedItem;
            if (it == null) return;

            string newName = PromptInput(T("renameTitle"), T("newName"), it.Name);
            if (string.IsNullOrWhiteSpace(newName) || newName == it.Name) return;

            try
            {
                string target = System.IO.Path.Combine(it.FolderPath, newName);
                if (it.IsDir) Directory.Move(it.FullPath, target);
                else File.Move(it.FullPath, target);
                _indexer.RemoveItem(it.FullPath);
                _indexer.UpsertItem(target);
                _statusState.Text = string.Format(T("renamed"), newName);
                RunSearchAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(T("renameFail"), ex.Message), "FindX", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowSelectedProperties()
        {
            FileItem it = SelectedItem;
            if (it == null) return;

            string info = string.Format(
                T("propsBody"),
                it.Name,
                it.DisplayType,
                it.FolderPath,
                it.FullPath,
                it.IsDir ? T("folderSize") : FormatHelper.FormatBytes(it.Size) + " (" + it.Size.ToString("N0") + " " + T("bytes") + ")",
                it.DisplayDate);

            MessageBox.Show(info, string.Format(T("propsTitle"), it.Name), MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OnListMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed || _isDragging) return;
            Point pos = e.GetPosition(null);
            Vector diff = _dragStartPoint - pos;
            if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
            {
                FileItem it = SelectedItem;
                if (it != null)
                {
                    _isDragging = true;
                    DataObject data = new DataObject(DataFormats.FileDrop, new string[] { it.FullPath });
                    DragDrop.DoDragDrop(_listView, data, DragDropEffects.Copy);
                    _isDragging = false;
                }
            }
        }

        private void OnWindowKeyDown(object sender, KeyEventArgs e)
        {
            bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) != 0;

            if (ctrl && e.Key == Key.F)
            {
                _searchBox.Focus();
                _searchBox.SelectAll();
                e.Handled = true;
            }
            else if (ctrl && e.Key == Key.Enter)
            {
                OpenSelectedLocation();
                e.Handled = true;
            }
            else if (ctrl && e.Key == Key.C && !_searchBox.IsFocused)
            {
                CopySelectedPath();
                e.Handled = true;
            }
            else if (e.Key == Key.Enter && _listView.IsKeyboardFocusWithin)
            {
                OpenSelected();
                e.Handled = true;
            }
            else if (e.Key == Key.F2 && SelectedItem != null)
            {
                RenameSelected();
                e.Handled = true;
            }
            else if (e.Key == Key.F5)
            {
                StartScan();
                e.Handled = true;
            }
            else if (e.Key == Key.Delete && !_searchBox.IsFocused && SelectedItem != null)
            {
                DeleteSelected();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                if (!string.IsNullOrEmpty(_searchBox.Text))
                {
                    _searchBox.Clear();
                    _activeChipToken = "";
                    UpdateChipStyles();
                    _searchBox.Focus();
                    e.Handled = true;
                }
            }
        }
    }
}
