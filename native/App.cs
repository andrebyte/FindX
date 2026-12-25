using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace FindXNative
{
    public partial class FindXWindow : Window
    {
        private AppSettings _settings;
        private Palette _pal;
        private readonly Indexer _indexer = new Indexer();

        private TextBox _searchBox;
        private Border _searchBorder;
        private ListView _listView;
        private TextBlock _statusCount;
        private TextBlock _statusTime;
        private TextBlock _statusState;
        private TextBlock _statusIndexed;
        private TextBlock _headerBadge;
        private Ellipse _statusDot;
        private ProgressBar _progressBar;
        private Button _clearBtn;
        private Button _caseBtn;
        private Button _pathBtn;
        private Button _filesBtn;
        private Button _foldersBtn;
        private Button _themeBtn;
        private Button _settingsBtn;
        private Button _rescanBtn;
        private ComboBox _languageBox;
        private TextBlock _tagline;
        private TextBlock _placeholder;
        private readonly List<Button> _columnHeaders = new List<Button>();
        private Border _rootBorder;
        private Grid _headerGrid;
        private Border _searchSection;
        private Border _statusBar;
        private Border _colHeaderBar;
        private readonly List<Button> _chipButtons = new List<Button>();

        private SortField _sortBy = SortField.Name;
        private bool _sortDesc = false;
        private bool _onlyFiles = false;
        private bool _onlyFolders = false;
        private int _searchSeq = 0;
        private readonly DispatcherTimer _debounceTimer;
        private Point _dragStartPoint;
        private bool _isDragging = false;
        private string _activeChipToken = "";
        private enum UiPhase { Starting, Cached, FirstScan, Scanning, Ready, Cancelled }
        private UiPhase _phase = UiPhase.Starting;
        private int _phaseCount;
        private string _phaseDetail = "";
        private int _matchTotal;
        private int _matchShown;
        private double _matchMs;
        private bool _hasMatches;
        private static readonly string[] ChipKeys =
        {
            "chipAll", "chipImages", "chipVideos", "chipMusic", "chipPdf",
            "chipDocs", "chipApps", "chipArchives", "chipLarge", "chipToday"
        };

        public FindXWindow()
        {
            _settings = Indexer.LoadSettings();
            if (_settings.AppearanceVersion < 3)
            {
                _settings.AppearanceVersion = 3;
                Indexer.SaveSettings(_settings);
            }
            _pal = _settings.DarkTheme ? Palette.Dark() : Palette.Light();

            Title = "FindX";
            Icon = WindowSupport.LoadEmbeddedImage("icon.png");
            Width = 1180;
            Height = 740;
            MinWidth = 820;
            MinHeight = 520;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FontFamily = new FontFamily("Segoe UI Variable, Segoe UI");
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;

            _debounceTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(45) };
            _debounceTimer.Tick += (s, e) =>
            {
                _debounceTimer.Stop();
                RunSearchAsync();
            };

            BuildUI();
            ApplyTheme();
            ApplyLanguage();

            _indexer.ProgressChanged += OnIndexProgress;
            _indexer.IndexCompleted += OnIndexCompleted;

            PreviewKeyDown += OnWindowKeyDown;
            SourceInitialized += (s, e) => WindowSupport.ApplyDarkTitleBar(this, _settings.DarkTheme);
            Opacity = 0;
            Loaded += OnWindowLoaded;
            Closing += (s, e) =>
            {
                Indexer.SaveSettings(_settings);
                _indexer.Cancel();
            };
        }

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            UiKit.Fade(this, 0, 1, 280);
            _searchBox.Focus();

            // Load persisted binary cache so the app is READY IMMEDIATELY with zero "Taranıyor..." banner.
            Task.Run(() =>
            {
                bool hadCache = _indexer.LoadCache();
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (hadCache)
                    {
                        _progressBar.Visibility = Visibility.Collapsed;
                        _statusDot.Fill = _pal.Success;
                        PulseDot(false);
                        _phase = UiPhase.Cached;
                        _phaseCount = _indexer.Count;
                        RefreshStatusTexts();
                        RunSearchAsync();
                        // Watch filesystem in real time for new/changed/deleted files without rescanning
                        _indexer.StartWatchersOnly(_settings);
                    }
                    else
                    {
                        _phase = UiPhase.FirstScan;
                        RefreshStatusTexts();
                        StartScan();
                    }
                }));
            });
        }

        private void StartScan()
        {
            _progressBar.Visibility = Visibility.Visible;
            _statusDot.Fill = _pal.Accent;
            PulseDot(true);
            _phase = UiPhase.Scanning;
            _phaseDetail = "";
            RefreshStatusTexts();
            _rescanBtn.IsEnabled = false;
            _indexer.StartFullScan(_settings);
        }

        private void OnIndexProgress(int scanned, string currentDir)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                _phase = UiPhase.Scanning;
                _phaseCount = scanned;
                _phaseDetail = UiKit.ShortenPath(currentDir, 60);
                RefreshStatusTexts();
            }));
        }

        private void OnIndexCompleted(int total, bool cancelled)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                _progressBar.Visibility = Visibility.Collapsed;
                _rescanBtn.IsEnabled = true;
                _statusDot.Fill = cancelled ? _pal.Warning : _pal.Success;
                PulseDot(false);
                _phase = cancelled ? UiPhase.Cancelled : UiPhase.Ready;
                _phaseCount = total;
                RefreshStatusTexts();
                RunSearchAsync();
            }));
        }

        private void BuildUI()
        {
            _rootBorder = new Border();
            Grid mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(52) });  // Top bar
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });     // Search section
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(3) });   // Progress bar
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(34) });  // Column headers
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Results
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });  // Status bar

            // === TOP HEADER BAR ===
            _headerGrid = new Grid();
            _headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel brand = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 0, 0) };
            FrameworkElement logoBox = WindowSupport.CreateBrandBadge(30);
            logoBox.Margin = new Thickness(0, 0, 10, 0);
            StackPanel brandText = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            brandText.Children.Add(new TextBlock { Text = "FindX", FontSize = 15, FontWeight = FontWeights.Bold });
            _tagline = new TextBlock { Text = "", FontSize = 11, Name = "TaglineText" };
            brandText.Children.Add(_tagline);
            brand.Children.Add(logoBox);
            brand.Children.Add(brandText);
            _headerGrid.Children.Add(brand);

            // Center stat pill
            Border badgeBorder = new Border
            {
                CornerRadius = new CornerRadius(13),
                Padding = new Thickness(12, 4, 12, 4),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                BorderThickness = new Thickness(1)
            };
            StackPanel badgeStack = new StackPanel { Orientation = Orientation.Horizontal };
            _statusDot = new Ellipse { Width = 7, Height = 7, Margin = new Thickness(0, 0, 7, 0), VerticalAlignment = VerticalAlignment.Center };
            _headerBadge = new TextBlock { Text = "", FontSize = 12, FontWeight = FontWeights.Medium, VerticalAlignment = VerticalAlignment.Center };
            badgeStack.Children.Add(_statusDot);
            badgeStack.Children.Add(_headerBadge);
            badgeBorder.Child = badgeStack;
            Grid.SetColumn(badgeBorder, 1);
            _headerGrid.Children.Add(badgeBorder);

            // Right header buttons
            StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
            _languageBox = new ComboBox { Width = 92, Height = 29, Margin = new Thickness(0, 0, 5, 0), Padding = new Thickness(7, 2, 4, 2), BorderThickness = new Thickness(1) };
            _languageBox.Items.Add(new ComboBoxItem { Content = "Türkçe", Tag = "tr" });
            _languageBox.Items.Add(new ComboBoxItem { Content = "English", Tag = "en" });
            _languageBox.Items.Add(new ComboBoxItem { Content = "Deutsch", Tag = "de" });
            _languageBox.SelectedIndex = _settings.Language == "en" ? 1 : _settings.Language == "de" ? 2 : 0;
            _languageBox.SelectionChanged += (s, e) =>
            {
                ComboBoxItem item = _languageBox.SelectedItem as ComboBoxItem;
                if (item == null) return;
                _settings.Language = item.Tag as string ?? "tr";
                ApplyLanguage();
                Indexer.SaveSettings(_settings);
            };
            _rescanBtn = UiKit.CreateIconButton("\uE72C", "Yeniden Tara");
            _rescanBtn.Click += (s, e) => StartScan();

            _themeBtn = UiKit.CreateIconButton("\uE708", "Tema");
            _themeBtn.Click += (s, e) =>
            {
                _settings.DarkTheme = !_settings.DarkTheme;
                _pal = _settings.DarkTheme ? Palette.Dark() : Palette.Light();
                ApplyTheme();
                WindowSupport.ApplyDarkTitleBar(this, _settings.DarkTheme);
                UiKit.Fade(_rootBorder, 0.45, 1, 240);
                Indexer.SaveSettings(_settings);
            };

            _settingsBtn = UiKit.CreateIconButton("\uE713", "Ayarlar");
            _settingsBtn.Click += (s, e) => OpenSettingsDialog();

            actions.Children.Add(_languageBox);
            actions.Children.Add(_rescanBtn);
            actions.Children.Add(_themeBtn);
            actions.Children.Add(_settingsBtn);
            Grid.SetColumn(actions, 2);
            _headerGrid.Children.Add(actions);

            Grid.SetRow(_headerGrid, 0);
            mainGrid.Children.Add(_headerGrid);

            // === SEARCH SECTION ===
            _searchSection = new Border { Padding = new Thickness(16, 12, 16, 10), BorderThickness = new Thickness(0, 1, 0, 1) };
            StackPanel searchStack = new StackPanel();

            _searchBorder = new Border
            {
                Height = 46,
                CornerRadius = new CornerRadius(10),
                BorderThickness = new Thickness(1.5),
                Padding = new Thickness(14, 0, 8, 0)
            };

            Grid searchGrid = new Grid();
            searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock searchIcon = new TextBlock
            {
                Text = "\uE721",
                FontFamily = new FontFamily("Segoe MDL2 Assets"),
                FontSize = 16,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0)
            };
            searchIcon.Name = "SearchIcon";
            searchGrid.Children.Add(searchIcon);

            _searchBox = new TextBox
            {
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent,
                FontSize = 15,
                VerticalContentAlignment = VerticalAlignment.Center,
                CaretBrush = _pal.Accent
            };
            _searchBox.TextChanged += (s, e) =>
            {
                _clearBtn.Visibility = string.IsNullOrEmpty(_searchBox.Text) ? Visibility.Collapsed : Visibility.Visible;
                _debounceTimer.Stop();
                _debounceTimer.Start();
            };
            _searchBox.GotFocus += (s, e) => UiKit.AnimateBorder(_searchBorder, ((SolidColorBrush)_pal.BorderAccent).Color);
            _searchBox.LostFocus += (s, e) => UiKit.AnimateBorder(_searchBorder, ((SolidColorBrush)_pal.BorderDefault).Color);
            Grid.SetColumn(_searchBox, 1);
            searchGrid.Children.Add(_searchBox);

            // Placeholder overlay
            _placeholder = new TextBlock
            {
                Text = "",
                FontSize = 13.5,
                IsHitTestVisible = false,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(2, 0, 0, 0),
                Name = "PlaceholderText"
            };
            _searchBox.TextChanged += (s, e) =>
            {
                _placeholder.Visibility = string.IsNullOrEmpty(_searchBox.Text) ? Visibility.Visible : Visibility.Collapsed;
            };
            Grid.SetColumn(_placeholder, 1);
            searchGrid.Children.Add(_placeholder);

            // Right toggle buttons inside search bar
            StackPanel toggles = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _clearBtn = UiKit.CreateToggleChip("✕", "Aramayı temizle (Esc)");
            _clearBtn.Visibility = Visibility.Collapsed;
            _clearBtn.Click += (s, e) =>
            {
                _searchBox.Clear();
                _activeChipToken = "";
                UpdateChipStyles();
                _searchBox.Focus();
            };

            _caseBtn = UiKit.CreateToggleChip("Aa", "Büyük/küçük harf duyarlı");
            _caseBtn.Click += (s, e) => { _settings.MatchCase = !_settings.MatchCase; ApplyToggleStyles(); RunSearchAsync(); };

            _pathBtn = UiKit.CreateToggleChip("Yol", "Tam klasör yolunda ara");
            _pathBtn.Click += (s, e) => { _settings.MatchPath = !_settings.MatchPath; ApplyToggleStyles(); RunSearchAsync(); };

            _filesBtn = UiKit.CreateToggleChip("Dosya", "Sadece dosyalar");
            _filesBtn.Click += (s, e) =>
            {
                _onlyFiles = !_onlyFiles;
                if (_onlyFiles) _onlyFolders = false;
                ApplyToggleStyles();
                RunSearchAsync();
            };

            _foldersBtn = UiKit.CreateToggleChip("Klasör", "Sadece klasörler");
            _foldersBtn.Click += (s, e) =>
            {
                _onlyFolders = !_onlyFolders;
                if (_onlyFolders) _onlyFiles = false;
                ApplyToggleStyles();
                RunSearchAsync();
            };

            toggles.Children.Add(_clearBtn);
            toggles.Children.Add(_caseBtn);
            toggles.Children.Add(_pathBtn);
            toggles.Children.Add(_filesBtn);
            toggles.Children.Add(_foldersBtn);
            Grid.SetColumn(toggles, 2);
            searchGrid.Children.Add(toggles);

            _searchBorder.Child = searchGrid;
            searchStack.Children.Add(_searchBorder);

            // Quick filter chips
            WrapPanel chipsRow = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
            string[] chipTokens = new[]
            {
                "",
                "ext:jpg,jpeg,png,gif,webp,svg",
                "ext:mp4,mkv,avi,mov,webm",
                "ext:mp3,wav,flac,ogg,m4a",
                "*.pdf",
                "ext:doc,docx,txt,xls,xlsx,ppt,pptx",
                "ext:exe,msi,bat,ps1",
                "ext:zip,rar,7z,tar,gz",
                "size:>100MB",
                "modified:today"
            };

            for (int i = 0; i < chipTokens.Length; i++)
            {
                Button btn = CreateFilterChip(T(ChipKeys[i]), chipTokens[i]);
                _chipButtons.Add(btn);
                chipsRow.Children.Add(btn);
            }
            searchStack.Children.Add(chipsRow);
            _searchSection.Child = searchStack;
            Grid.SetRow(_searchSection, 1);
            mainGrid.Children.Add(_searchSection);

            // === PROGRESS BAR ===
            _progressBar = new ProgressBar
            {
                IsIndeterminate = true,
                Height = 3,
                BorderThickness = new Thickness(0),
                Visibility = Visibility.Collapsed
            };
            Grid.SetRow(_progressBar, 2);
            mainGrid.Children.Add(_progressBar);

            // === COLUMN HEADER BAR ===
            _colHeaderBar = new Border { BorderThickness = new Thickness(0, 0, 0, 1), Padding = new Thickness(14, 0, 18, 0) };
            Grid colGrid = new Grid();
            colGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(320, GridUnitType.Pixel) });
            colGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            colGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100, GridUnitType.Pixel) });
            colGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(84, GridUnitType.Pixel) });
            colGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(145, GridUnitType.Pixel) });

            AddSortHeader(colGrid, 0, "", SortField.Name, HorizontalAlignment.Left);
            AddSortHeader(colGrid, 1, "", SortField.Path, HorizontalAlignment.Left);
            AddSortHeader(colGrid, 2, "", SortField.Size, HorizontalAlignment.Right);
            AddSortHeader(colGrid, 3, "", SortField.Extension, HorizontalAlignment.Left);
            AddSortHeader(colGrid, 4, "", SortField.Modified, HorizontalAlignment.Left);

            _colHeaderBar.Child = colGrid;
            Grid.SetRow(_colHeaderBar, 3);
            mainGrid.Children.Add(_colHeaderBar);

            // === VIRTUALIZED RESULTS LISTVIEW ===
            _listView = new ListView
            {
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent,
                SelectionMode = SelectionMode.Single
            };
            VirtualizingPanel.SetIsVirtualizing(_listView, true);
            VirtualizingPanel.SetVirtualizationMode(_listView, VirtualizationMode.Recycling);
            ScrollViewer.SetHorizontalScrollBarVisibility(_listView, ScrollBarVisibility.Disabled);
            _listView.ItemTemplate = UiKit.BuildRowTemplate(UiKit.Hex(_pal.BgElevated));
            _listView.MouseDoubleClick += (s, e) => OpenSelected();
            _listView.PreviewMouseLeftButtonDown += (s, e) =>
            {
                _dragStartPoint = e.GetPosition(null);
                _isDragging = false;
            };
            _listView.PreviewMouseMove += OnListMouseMove;
            _listView.ContextMenu = BuildContextMenu();

            // Stretch item containers cleanly
            Style itemContainer = new Style(typeof(ListViewItem));
            itemContainer.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch));
            itemContainer.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(0)));
            itemContainer.Setters.Add(new Setter(Control.MarginProperty, new Thickness(0)));
            itemContainer.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 1)));
            _listView.ItemContainerStyle = itemContainer;

            Grid.SetRow(_listView, 4);
            mainGrid.Children.Add(_listView);

            // === STATUS BAR ===
            _statusBar = new Border { BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(14, 0, 14, 0) };
            Grid statusGrid = new Grid();
            statusGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            statusGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel leftStatus = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _statusCount = new TextBlock { Text = "", FontSize = 11.5, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 12, 0) };
            _statusTime = new TextBlock { Text = "0.0 ms", FontSize = 11.5, Margin = new Thickness(0, 0, 12, 0) };
            _statusState = new TextBlock { Text = "", FontSize = 11.5 };
            leftStatus.Children.Add(_statusCount);
            leftStatus.Children.Add(_statusTime);
            leftStatus.Children.Add(_statusState);
            statusGrid.Children.Add(leftStatus);

            _statusIndexed = new TextBlock { Text = "", FontSize = 11.5, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(_statusIndexed, 1);
            statusGrid.Children.Add(_statusIndexed);

            _statusBar.Child = statusGrid;
            Grid.SetRow(_statusBar, 5);
            mainGrid.Children.Add(_statusBar);

            _rootBorder.Child = mainGrid;
            Content = _rootBorder;
        }

        private string T(string key)
        {
            return Localization.Get(key, _settings.Language);
        }

        private void RefreshStatusTexts()
        {
            if (_statusCount != null)
            {
                if (_hasMatches && _matchTotal > _matchShown)
                    _statusCount.Text = string.Format(T("resultsMore"), _matchTotal, _matchShown);
                else
                    _statusCount.Text = string.Format(T("results"), _hasMatches ? _matchTotal : 0);
            }
            switch (_phase)
            {
                case UiPhase.Cached:
                    _headerBadge.Text = string.Format(T("readyCached"), _phaseCount);
                    _statusIndexed.Text = string.Format(T("totalItems"), _phaseCount);
                    _statusState.Text = T("ready");
                    break;
                case UiPhase.FirstScan:
                    _headerBadge.Text = T("starting");
                    _statusIndexed.Text = string.Format(T("totalItems"), 0);
                    _statusState.Text = T("firstScan");
                    break;
                case UiPhase.Scanning:
                    if (_phaseCount > 0)
                    {
                        _headerBadge.Text = string.Format(T("scanningBadge"), _phaseCount);
                        _statusState.Text = string.IsNullOrEmpty(_phaseDetail)
                            ? T("scanningFiles")
                            : string.Format(T("scanningDir"), _phaseCount, _phaseDetail);
                    }
                    else
                    {
                        _headerBadge.Text = T("starting");
                        _statusState.Text = T("scanningFiles");
                    }
                    break;
                case UiPhase.Ready:
                    _headerBadge.Text = string.Format(T("indexed"), _phaseCount);
                    _statusIndexed.Text = string.Format(T("totalItems"), _phaseCount);
                    _statusState.Text = T("readyLive");
                    break;
                case UiPhase.Cancelled:
                    _headerBadge.Text = string.Format(T("indexed"), _phaseCount);
                    _statusIndexed.Text = string.Format(T("totalItems"), _phaseCount);
                    _statusState.Text = T("cancelled");
                    break;
                default:
                    _headerBadge.Text = T("starting");
                    _statusIndexed.Text = string.Format(T("totalItems"), 0);
                    _statusState.Text = T("preparing");
                    break;
            }
        }

        private void SetIconButtonText(Button button, string text)
        {
            StackPanel panel = button.Content as StackPanel;
            if (panel != null && panel.Children.Count > 1)
            {
                TextBlock label = panel.Children[1] as TextBlock;
                if (label != null) label.Text = text;
            }
            button.ToolTip = text;
        }

        private void ApplyLanguage()
        {
            Title = "FindX — " + T("tagline");
            _tagline.Text = T("tagline");
            _placeholder.Text = T("placeholder");
            SetIconButtonText(_rescanBtn, T("rescan"));
            SetIconButtonText(_themeBtn, T("theme"));
            SetIconButtonText(_settingsBtn, T("settings"));
            _clearBtn.ToolTip = T("clear");
            _caseBtn.ToolTip = T("case");
            _pathBtn.ToolTip = T("path");
            _filesBtn.ToolTip = T("files");
            _foldersBtn.ToolTip = T("folders");
            _pathBtn.Content = T("pathShort");
            _filesBtn.Content = T("filesShort");
            _foldersBtn.Content = T("foldersShort");
            string[] headers = { T("name"), T("pathHeader"), T("size"), T("type"), T("modified") };
            for (int i = 0; i < _columnHeaders.Count && i < headers.Length; i++) _columnHeaders[i].Content = headers[i];
            for (int i = 0; i < _chipButtons.Count && i < ChipKeys.Length; i++) _chipButtons[i].Content = T(ChipKeys[i]);
            FileItem.FolderLabel = T("folderWord");
            FileItem.FileLabel = T("fileWord");
            if (_listView != null)
            {
                _listView.ContextMenu = BuildContextMenu();
                if (_listView.ItemsSource != null) _listView.Items.Refresh();
            }
            if (_headerBadge != null) RefreshStatusTexts();
        }

        private void PulseDot(bool on)
        {
            _statusDot.BeginAnimation(UIElement.OpacityProperty, null);
            if (!on)
            {
                _statusDot.Opacity = 1;
                return;
            }
            var anim = new DoubleAnimation(1, 0.3, TimeSpan.FromMilliseconds(680))
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };
            _statusDot.BeginAnimation(UIElement.OpacityProperty, anim);
        }

        private void RunSearchAsync()
        {
            int seq = ++_searchSeq;
            string q = _searchBox.Text;
            bool matchCase = _settings.MatchCase;
            bool matchPath = _settings.MatchPath;
            bool onlyFiles = _onlyFiles;
            bool onlyFolders = _onlyFolders;
            SortField sortBy = _sortBy;
            bool sortDesc = _sortDesc;

            Task.Run(() =>
            {
                List<FileItem> snap = _indexer.Snapshot();
                SearchResult res = SearchEngine.Search(
                    snap, q, matchCase, matchPath, onlyFiles, onlyFolders, sortBy, sortDesc, 2000);

                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (seq != _searchSeq) return;
                    _listView.ItemsSource = res.Items;
                    _hasMatches = true;
                    _matchTotal = res.TotalMatches;
                    _matchShown = res.Items.Count;
                    _matchMs = res.ElapsedMs;
                    if (res.TotalMatches > res.Items.Count)
                        _statusCount.Text = string.Format(T("resultsMore"), res.TotalMatches, res.Items.Count);
                    else
                        _statusCount.Text = string.Format(T("results"), res.TotalMatches);

                    _statusTime.Text = string.Format("{0:0.0} ms", res.ElapsedMs);
                    UiKit.Fade(_listView, 0.62, 1, 160);
                }));
            });
        }
    }
}
