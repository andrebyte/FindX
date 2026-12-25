<p align="center">
  <img src="assets/brand/banner.png" alt="FindX — Fast. Simple. Find Everything." width="860" />
</p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-3478F6?style=flat-square&labelColor=151A22" alt="License: MIT" /></a>
  <img src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-3478F6?style=flat-square&labelColor=151A22" alt="Platform: Windows 10 | 11" />
  <img src="https://img.shields.io/badge/native-C%23%20%C2%B7%20WPF-3478F6?style=flat-square&labelColor=151A22" alt="Native: C# · .NET Framework · WPF" />
</p>

<p align="center">
  <strong>English</strong> · <a href="README.tr.md">Türkçe</a>
</p>

**FindX** is a fast, minimalist file search app for Windows. Type a few letters and find files by name, extension, folder, size or modification date — without waiting for Windows Search to catch up.

It builds an index of your drives once, keeps it up to date in real time, and searches that in-memory index as you type. There is one app: **`FindX.exe`**, a native C# / WPF executable with no installer and no runtime to download.

> **Fast. Simple. Find Everything.**

<p align="center">
  <img src="assets/screenshots/native-search.png" alt="FindX showing search results for *.pdf" width="860" />
</p>

## Features

- **Instant search as you type** — debounced queries run against an in-memory index; no disk walk per keystroke.
- **Advanced query syntax** — extensions, folders, size comparisons, dates, drives and file/folder filters (see below).
- **Quick filter chips** — All, Images, Videos, Music, PDF, Documents, Programs, Archives, >100 MB, Today.
- **Sortable columns** — Name, Folder path, Size, Type, Modified date.
- **File actions** — Open, open containing folder, copy path, rename, show properties, delete (with confirmation). Files can be dragged out to other apps.
- **Keyboard-first** — focus search, copy path, rename and delete without touching the mouse.
- **Dark and light themes** — dark by default, with a matching light theme and native Windows dark title bar.
- **Three UI languages** — Türkçe, English, Deutsch.
- **Real-time index** — new, renamed and deleted files appear without a manual rescan; `F5` or *Rescan* rebuilds everything.
- **Fast binary cache** — the index is saved to `%LOCALAPPDATA%\FindX\index.bin`, so later launches are ready immediately.
- **Automated tests** — `test-native.cmd` covers query parsing, matching, filtering, sorting, limits, localization and formatting.

## Search syntax

| Query | Meaning |
|---|---|
| `rapor` | Name contains "rapor" (multiple words are AND-ed) |
| `"my report"` | Quoted phrase — keeps spaces inside one term |
| `*.pdf`, `*.mp4` | Extension wildcard |
| `ext:png` or `ext:jpg,png` | One or more extensions |
| `folder:Games`, `path:Desktop` | Parent folder contains the given text |
| `size:>100MB`, `size:<1KB`, `size:>=500KB` | Size comparison (`B`, `KB`, `MB`, `GB`, `TB`) |
| `modified:today`, `modified:week`, `modified:month`, `modified:year` | Relative date filters |
| `modified:yesterday` | Files modified yesterday |
| `modified:2026-12-24` | Files modified on a specific day |
| `type:folder`, `type:file` | Folders only / files only |
| `drive:C` | Restrict to a drive |

`dm:` is accepted as a short form of `modified:`, and Turkish keywords such as `bugün`, `dün`, `hafta`, `ay`, `yıl` are supported too. Wildcards `*` and `?` also work in plain terms (for example `rep*.pdf`).

## Keyboard shortcuts

| Shortcut | Action |
|---|---|
| `Ctrl+F` | Focus the search box |
| `Esc` | Clear the search |
| `Ctrl+Enter` | Open the selected file's folder |
| `Ctrl+C` | Copy the selected file's path |
| `F2` | Rename the selected item |
| `Delete` | Delete the selected item (asks for confirmation) |
| `F5` | Rescan drives from scratch |
| `↑` / `↓` | Move selection in the result list |
| `Enter` | Open the selected item |

## Quick start

### Download

1. Download **`FindX.exe`** from the repository's **Releases** page.
2. Run `FindX.exe`. On first launch it scans your selected drives in parallel and shows progress in the header.
3. The index is cached to `%LOCALAPPDATA%\FindX\index.bin`; later launches are ready immediately and watch for changes in real time.
4. Settings (language, theme, drives, exclusions, hidden-file indexing, delete confirmation) are stored in `%LOCALAPPDATA%\FindX\settings.cfg` and can be edited from the gear button.

Requirements: **Windows 10/11** with .NET Framework 4.8 (included in Windows). No installer and no extra runtime.

### Build from source

Requirements: Windows 10/11 with .NET Framework 4.8 (the built-in `csc.exe` compiler is used).

```powershell
# Build FindX.exe in the repository root
build-native.cmd

# Run the native test suite
test-native.cmd

# Equivalent PowerShell scripts
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\build-native.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\run-native-tests.ps1
```

`build-native.ps1` finds the .NET Framework compiler automatically, compiles every `native\*.cs` file, embeds `assets\brand\icon.png` and `assets\brand\logo-mark.png`, applies `assets\brand\icon.ico` and the Per-Monitor-V2 DPI manifest. The release workflow runs the tests, builds `FindX.exe` and publishes it with a SHA-256 checksum for every `v*` tag.

### Regenerating brand assets

All logos, icons and the README banner are generated from `assets/brand/logo-original.png`:

```powershell
python scripts\generate_brand_assets.py
```

This needs Python 3.10+ with `Pillow` and `numpy`, plus the Windows Segoe UI fonts. It rewrites only `assets/brand/*`.

## Project structure

```text
.
├── FindX.exe                     # compiled native app (build output, git-ignored)
├── build-native.cmd              # one-command native build
├── test-native.cmd               # one-command native test suite
├── assets/
│   ├── brand/                    # logo-original, logo-mark, logo-full, icon, banner
│   └── screenshots/              # README screenshots
├── native/                       # C# / WPF app
│   ├── Program.cs                # entry point
│   ├── App.cs                    # main window: layout, startup, indexing state
│   ├── Controls.cs               # sort headers, filter chips, context menu
│   ├── Dialogs.cs                # rename prompt + settings dialog
│   ├── ListActions.cs            # open, copy, rename, delete, drag, shortcuts
│   ├── ThemeStyling.cs           # theme + control styles
│   ├── UiKit.cs                  # reusable WPF controls and animations
│   ├── WindowSupport.cs          # dark title bar + embedded brand artwork
│   ├── Palette.cs                # dark and light palettes
│   ├── Localization.cs           # Türkçe / English / Deutsch strings
│   ├── Indexer.cs                # parallel scanner, binary cache, watchers, settings
│   ├── SearchEngine.cs           # query parser & matcher
│   ├── Models.cs                 # file model, settings, formatters
│   ├── Theme.cs                  # shared WPF control styles
│   └── FindX.manifest            # Per-Monitor-V2 DPI awareness
├── tests/native/
│   └── SearchEngineTests.cs      # dependency-free test runner + test cases
├── scripts/
│   ├── build-native.ps1          # csc build (icon, manifest, resources)
│   ├── run-native-tests.ps1      # compiles and runs the native tests
│   └── generate_brand_assets.py  # logo / icon / banner generator
├── .github/workflows/            # CI + release workflow
├── README.md · README.tr.md · LICENSE
```

## Brand & palette

| Token | Dark | Light |
|---|---|---|
| App background / file list / status bar | `#151A22` | `#F1F5F9` |
| Header, search area, panels, modal | `#222B38` | `#FFFFFF` |
| Elevated surfaces / keyboard keys | `#2B3544` | `#E8EEF6` |
| Dividers & borders | `#354151` | `#E2E8F0` |
| Primary text / headings / filenames | `#F1F5F9` | `#151A22` |
| Normal text | `#CBD5E1` | `#334155` |
| Secondary text & icons | `#94A3B8` | `#64748B` |
| Accent, active icons, selected row | `#3478F6` | `#3478F6` |

Logo ink: navy `#0B1929` and blue `#0064FB`.

| Asset | Path |
|---|---|
| README banner | `assets/brand/banner.png` |
| Transparent mark | `assets/brand/logo-mark.png` |
| Transparent stacked lockup | `assets/brand/logo-full.png` |
| App icon | `assets/brand/icon.png`, `assets/brand/icon.ico` |
| Original artwork | `assets/brand/logo-original.png` |

## Roadmap & ideas

- [ ] Code-sign release binaries and add auto-update (requires a code-signing certificate; reduces SmartScreen warnings).
- [ ] Tray icon, global hotkey and "start with Windows" option.
- [ ] First-run welcome/privacy note with drive selection and a cancel button.
- [ ] Fuzzy matching and optional regex search.
- [ ] Clean vector (SVG) source for the brand mark.
- [ ] Tests for indexer/cache persistence (search engine, parser, localization and formatting are already covered).

Ideas and pull requests are welcome — open an issue to discuss a feature before sending a large PR.

## Contributing

1. Fork the repository and create a branch (`feature/my-idea` or `fix/my-bug`).
2. Run `test-native.cmd` and `build-native.cmd`; keep the GitHub Actions workflow green.
3. When changing theme colors, update `native/Palette.cs` (dark and light) and verify contrast in both.
4. Keep UI strings in `native/Localization.cs` updated for Turkish, English and German when adding text.
5. Open a pull request describing what changed and how you tested it.

## License

Released under the [MIT License](LICENSE). FindX is an independent project and is not affiliated with voidtools or the Everything search app.
