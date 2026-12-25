using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using FindXNative;

namespace FindXNative.Tests
{
    internal static class SearchEngineTests
    {
        private static int _passed;
        private static int _failed;

        private static int Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            Run("Tokenize keeps quoted phrases together", TokenizeQuotes);
            Run("Parse extension wildcards", ParseExtensionWildcards);
            Run("Parse ext: lists", ParseExtLists);
            Run("Parse folder and path filters", ParseFolderAndPath);
            Run("Parse drive, type and size filters", ParseDriveTypeSize);
            Run("Parse date filters", ParseDateFilters);
            Run("Parse keeps plain terms", ParsePlainTerms);
            Run("Search matches terms case-insensitively", SearchTermsCaseInsensitive);
            Run("Search respects case-sensitive mode", SearchCaseSensitive);
            Run("Search wildcard terms", SearchWildcardTerms);
            Run("Search quoted phrases", SearchQuotedPhrase);
            Run("Search combines extension, folder, size and drive", SearchCombinedFilters);
            Run("Search type filters and toggles", SearchTypeFilters);
            Run("Search modified dates", SearchModifiedDates);
            Run("Search path matching toggle", SearchPathMatching);
            Run("Search sorting and result limit", SearchSortingAndLimit);
            Run("Search empty query with limit", SearchEmptyQuery);
            Run("Localization covers tr/en/de", LocalizationStrings);
            Run("Format helper formats bytes", FormatHelperBytes);

            Console.WriteLine();
            Console.WriteLine("Native tests: {0} passed, {1} failed", _passed, _failed);
            return _failed == 0 ? 0 : 1;
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                _passed++;
                Console.WriteLine("PASS  " + name);
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine("FAIL  " + name + " -> " + ex.Message);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        private static void Equal(object expected, object actual, string message)
        {
            if (!object.Equals(expected, actual))
                throw new Exception(message + " (expected " + expected + ", got " + actual + ")");
        }

        // ------------------------------------------------------------------
        // Query parsing
        // ------------------------------------------------------------------

        private static void TokenizeQuotes()
        {
            List<string> tokens = SearchEngine.Tokenize("rapor  \"my report\"   pdf");
            Equal(3, tokens.Count, "token count");
            Equal("rapor", tokens[0], "token 0");
            Equal("my report", tokens[1], "quoted token");
            Equal("pdf", tokens[2], "token 2");
            Equal(0, SearchEngine.Tokenize("   ").Count, "blank input token count");
            Equal(1, SearchEngine.Tokenize("\"unterminated phrase").Count, "unterminated quote token count");
        }

        private static void ParseExtensionWildcards()
        {
            ParsedQuery q = SearchEngine.Parse("*.PDF *.mp4");
            Assert(q.Extensions.Contains("pdf"), "pdf ext");
            Assert(q.Extensions.Contains("mp4"), "mp4 ext");
            Equal(2, q.Extensions.Count, "ext count");
            Equal(0, q.Terms.Count, "wildcards must not remain terms");
        }

        private static void ParseExtLists()
        {
            ParsedQuery q = SearchEngine.Parse("ext:jpg,.PNG;txt");
            Assert(q.Extensions.Contains("jpg"), "jpg ext");
            Assert(q.Extensions.Contains("png"), "png ext");
            Assert(q.Extensions.Contains("txt"), "txt ext");
            Equal(3, q.Extensions.Count, "ext count");
        }

        private static void ParseFolderAndPath()
        {
            ParsedQuery q = SearchEngine.Parse("folder:\"My Games\" path:Desktop");
            Equal(2, q.Folders.Count, "folder count");
            Assert(q.Folders.Contains("my games"), "quoted folder value");
            Assert(q.Folders.Contains("desktop"), "path value");
        }

        private static void ParseDriveTypeSize()
        {
            ParsedQuery q = SearchEngine.Parse("drive:c: type:folder size:>=1.5KB size:<2MB");
            Assert(q.Drives.Contains("C:"), "drive C");
            Assert(q.OnlyFolders, "only folders");
            Assert(!q.OnlyFiles, "not only files");
            Equal(2, q.SizeFilters.Count, "size filter count");
            Equal(SizeCompare.Gte, q.SizeFilters[0].Op, "first size op");
            Equal(1536L, q.SizeFilters[0].Bytes, "first size bytes");
            Equal(SizeCompare.Lt, q.SizeFilters[1].Op, "second size op");
            Equal(2L * 1024L * 1024L, q.SizeFilters[1].Bytes, "second size bytes");

            ParsedQuery files = SearchEngine.Parse("type:dosya drive:D");
            Assert(files.OnlyFiles, "Turkish file type alias");
            Assert(files.Drives.Contains("D:"), "drive D");
        }

        private static void ParseDateFilters()
        {
            DateTime today = DateTime.Now.Date;

            ParsedQuery todayQ = SearchEngine.Parse("modified:today");
            Assert(todayQ.ModifiedAfterTicks.HasValue, "today after");
            Equal(today.ToUniversalTime().Ticks, todayQ.ModifiedAfterTicks.Value, "today boundary");
            Assert(!todayQ.ModifiedBeforeTicks.HasValue, "today has no before");

            ParsedQuery yesterdayQ = SearchEngine.Parse("dm:dün");
            Assert(yesterdayQ.ModifiedAfterTicks.HasValue, "yesterday after");
            Assert(yesterdayQ.ModifiedBeforeTicks.HasValue, "yesterday before");
            Equal(today.AddDays(-1).ToUniversalTime().Ticks, yesterdayQ.ModifiedAfterTicks.Value, "yesterday start");
            Equal(today.ToUniversalTime().Ticks, yesterdayQ.ModifiedBeforeTicks.Value, "yesterday end");

            ParsedQuery weekQ = SearchEngine.Parse("modified:week");
            Equal(today.AddDays(-7).ToUniversalTime().Ticks, weekQ.ModifiedAfterTicks.Value, "week boundary");

            ParsedQuery dayQ = SearchEngine.Parse("modified:2026-12-24");
            Assert(dayQ.ModifiedAfterTicks.HasValue, "specific day after");
            Assert(dayQ.ModifiedBeforeTicks.HasValue, "specific day before");
            Equal(new DateTime(2026, 12, 24).ToUniversalTime().Ticks, dayQ.ModifiedAfterTicks.Value, "specific day start");
            Equal(new DateTime(2026, 12, 25).ToUniversalTime().Ticks, dayQ.ModifiedBeforeTicks.Value, "specific day end");
        }

        private static void ParsePlainTerms()
        {
            ParsedQuery q = SearchEngine.Parse("rapor \"my report\"");
            Equal(2, q.Terms.Count, "term count");
            Equal("rapor", q.Terms[0], "plain term kept as typed");
            Equal("my report", q.Terms[1], "quoted term kept");
            Equal(0, q.Extensions.Count, "no extensions");
        }

        // ------------------------------------------------------------------
        // Matching and filtering
        // ------------------------------------------------------------------

        private static void SearchTermsCaseInsensitive()
        {
            List<FileItem> items = new List<FileItem>
            {
                MakeFile("Report.pdf", @"C:\Docs", "pdf", 2048, 100),
                MakeFile("notes.txt", @"C:\Docs", "txt", 1024, 100),
                MakeDir("Reports", @"C:\Docs", 100)
            };

            SearchResult res = SearchEngine.Search(items, "report", false, false, false, false, SortField.Name, false, 50);
            Equal(2, res.TotalMatches, "total matches");
            Equal(2, res.Items.Count, "returned count");
            Assert(res.Items.Exists(delegate(FileItem f) { return f.Name == "Reports"; }), "folder matched");
            Assert(res.Items.Exists(delegate(FileItem f) { return f.Name == "Report.pdf"; }), "file matched");
            Assert(!res.Items.Exists(delegate(FileItem f) { return f.Name == "notes.txt"; }), "unrelated file excluded");
        }

        private static void SearchCaseSensitive()
        {
            List<FileItem> items = new List<FileItem>
            {
                MakeFile("Report.pdf", @"C:\Docs", "pdf", 2048, 100),
                MakeFile("report-final.pdf", @"C:\Docs", "pdf", 2048, 100)
            };

            SearchResult sensitive = SearchEngine.Search(items, "Report", true, false, false, false, SortField.Name, false, 50);
            Equal(1, sensitive.TotalMatches, "case-sensitive matches");
            Equal("Report.pdf", sensitive.Items[0].Name, "case-sensitive item");

            SearchResult wrongCase = SearchEngine.Search(items, "report", true, false, false, false, SortField.Name, false, 50);
            Equal(1, wrongCase.TotalMatches, "only lowercase filename matches exact query");
            Equal("report-final.pdf", wrongCase.Items[0].Name, "wrong case item");
        }

        private static void SearchWildcardTerms()
        {
            List<FileItem> items = new List<FileItem>
            {
                MakeFile("Report.pdf", @"C:\Docs", "pdf", 2048, 100),
                MakeFile("notes.txt", @"C:\Docs", "txt", 1024, 100),
                MakeFile("image.png", @"C:\Pictures", "png", 4096, 100)
            };

            SearchResult star = SearchEngine.Search(items, "rep*.pdf", false, false, false, false, SortField.Name, false, 50);
            Equal(1, star.TotalMatches, "star wildcard match count");
            Equal("Report.pdf", star.Items[0].Name, "star wildcard item");

            SearchResult question = SearchEngine.Search(items, "note?.txt", false, false, false, false, SortField.Name, false, 50);
            Equal(1, question.TotalMatches, "question wildcard match count");
            Equal("notes.txt", question.Items[0].Name, "question wildcard item");

            SearchResult extWildcard = SearchEngine.Search(items, "*.png", false, false, false, false, SortField.Name, false, 50);
            Equal(1, extWildcard.TotalMatches, "extension wildcard count");
            Equal("image.png", extWildcard.Items[0].Name, "extension wildcard item");
        }

        private static void SearchQuotedPhrase()
        {
            List<FileItem> items = new List<FileItem>
            {
                MakeFile("annual report 2026.pdf", @"C:\Docs", "pdf", 2048, 100),
                MakeFile("report annual.pdf", @"C:\Docs", "pdf", 2048, 100),
                MakeFile("my report.pdf", @"C:\Docs", "pdf", 2048, 100)
            };

            SearchResult res = SearchEngine.Search(items, "\"annual report\"", false, false, false, false, SortField.Name, false, 50);
            Equal(1, res.TotalMatches, "phrase match count");
            Equal("annual report 2026.pdf", res.Items[0].Name, "phrase match item");
        }

        private static void SearchCombinedFilters()
        {
            List<FileItem> items = new List<FileItem>
            {
                MakeFile("manual.pdf", @"C:\Docs\Work", "pdf", 2 * 1024 * 1024, 100),
                MakeFile("small.pdf", @"C:\Docs\Work", "pdf", 1024, 100),
                MakeFile("manual.pdf", @"D:\Docs\Work", "pdf", 2 * 1024 * 1024, 100, @"D:\Docs\Work"),
                MakeFile("manual.pdf", @"C:\Pictures", "pdf", 2 * 1024 * 1024, 100),
                MakeFile("manual.txt", @"C:\Docs\Work", "txt", 2 * 1024 * 1024, 100),
                MakeDir("Docs", @"C:\", 100)
            };

            ParsedQuery q = SearchEngine.Parse("ext:pdf folder:Docs size:>1MB drive:C");
            Assert(!q.IsEmpty, "parsed query must not be empty");

            SearchResult res = SearchEngine.Search(items, "ext:pdf folder:Docs size:>1MB drive:C", false, false, false, false, SortField.Name, false, 50);
            Equal(1, res.TotalMatches, "combined match count");
            Equal("manual.pdf", res.Items[0].Name, "combined item name");
            Equal(@"C:\Docs\Work", res.Items[0].FolderPath, "combined item folder");

            SearchResult multiExt = SearchEngine.Search(items, "ext:pdf,txt folder:Work size:>=1MB drive:C", false, false, false, false, SortField.Name, false, 50);
            Equal(2, multiExt.TotalMatches, "multi extension match count");
        }

        private static void SearchTypeFilters()
        {
            List<FileItem> items = new List<FileItem>
            {
                MakeFile("a.txt", @"C:\Docs", "txt", 10, 100),
                MakeDir("b", @"C:\Docs", 100),
                MakeFile("c.pdf", @"C:\Docs", "pdf", 10, 100),
                MakeDir("d", @"C:\Docs", 100)
            };

            SearchResult dirs = SearchEngine.Search(items, "type:folder", false, false, false, false, SortField.Name, false, 50);
            Equal(2, dirs.TotalMatches, "type:folder count");
            Assert(dirs.Items.TrueForAll(delegate(FileItem f) { return f.IsDir; }), "type:folder returns only dirs");

            SearchResult files = SearchEngine.Search(items, "type:file", false, false, false, false, SortField.Name, false, 50);
            Equal(2, files.TotalMatches, "type:file count");
            Assert(files.Items.TrueForAll(delegate(FileItem f) { return !f.IsDir; }), "type:file returns only files");

            SearchResult toggleFiles = SearchEngine.Search(items, "", false, false, true, false, SortField.Name, false, 50);
            Equal(2, toggleFiles.TotalMatches, "files toggle count");

            SearchResult toggleFolders = SearchEngine.Search(items, "", false, false, false, true, SortField.Name, false, 50);
            Equal(2, toggleFolders.TotalMatches, "folders toggle count");
        }

        private static void SearchModifiedDates()
        {
            DateTime today = DateTime.Now.Date;
            long todayNoon = today.AddHours(12).ToUniversalTime().Ticks;
            long yesterdayNoon = today.AddDays(-1).AddHours(12).ToUniversalTime().Ticks;
            long lastYear = today.AddDays(-400).ToUniversalTime().Ticks;

            List<FileItem> items = new List<FileItem>
            {
                MakeFile("today.txt", @"C:\Docs", "txt", 10, todayNoon),
                MakeFile("yesterday.txt", @"C:\Docs", "txt", 10, yesterdayNoon),
                MakeFile("old.txt", @"C:\Docs", "txt", 10, lastYear)
            };

            Equal(1, SearchEngine.Search(items, "modified:today", false, false, false, false, SortField.Name, false, 50).TotalMatches, "today count");
            Equal(1, SearchEngine.Search(items, "modified:yesterday", false, false, false, false, SortField.Name, false, 50).TotalMatches, "yesterday count");
            Equal(2, SearchEngine.Search(items, "modified:week", false, false, false, false, SortField.Name, false, 50).TotalMatches, "week count");
            Equal(2, SearchEngine.Search(items, "modified:year", false, false, false, false, SortField.Name, false, 50).TotalMatches, "year-to-date count");
        }

        private static void SearchPathMatching()
        {
            List<FileItem> items = new List<FileItem>
            {
                MakeFile("report.pdf", @"C:\Projects\Alpha", "pdf", 2048, 100),
                MakeFile("alpha-notes.txt", @"C:\Docs", "txt", 1024, 100)
            };

            SearchResult nameOnly = SearchEngine.Search(items, "alpha", false, false, false, false, SortField.Name, false, 50);
            Equal(1, nameOnly.TotalMatches, "name-only match count");
            Equal("alpha-notes.txt", nameOnly.Items[0].Name, "name-only match");

            SearchResult withPath = SearchEngine.Search(items, "alpha", false, true, false, false, SortField.Name, false, 50);
            Equal(2, withPath.TotalMatches, "path match count");
        }

        private static void SearchSortingAndLimit()
        {
            List<FileItem> items = new List<FileItem>
            {
                MakeFile("small.txt", @"C:\Docs", "txt", 10, 300),
                MakeFile("large.txt", @"C:\Docs", "txt", 300, 100),
                MakeFile("medium.txt", @"C:\Docs", "txt", 200, 200),
                MakeDir("folder.txt", @"C:\Docs", 150)
            };

            SearchResult sizeDesc = SearchEngine.Search(items, "ext:txt", false, false, false, false, SortField.Size, true, 2);
            Equal(3, sizeDesc.TotalMatches, "total matches before limit");
            Equal(2, sizeDesc.Items.Count, "limited result count");
            Equal("large.txt", sizeDesc.Items[0].Name, "largest first");
            Equal("medium.txt", sizeDesc.Items[1].Name, "second largest");

            SearchResult modifiedAsc = SearchEngine.Search(items, "ext:txt", false, false, false, false, SortField.Modified, false, 10);
            Equal("large.txt", modifiedAsc.Items[0].Name, "oldest modified first");

            SearchResult name = SearchEngine.Search(items, "txt", false, false, false, false, SortField.Name, false, 10);
            Assert(name.Items[0].IsDir, "directories sort before files");
            Assert(!name.Items[1].IsDir, "files follow directories");
        }

        private static void SearchEmptyQuery()
        {
            List<FileItem> items = new List<FileItem>();
            for (int i = 0; i < 10; i++)
                items.Add(MakeFile("file" + i + ".txt", @"C:\Docs", "txt", i + 1, 100 + i));

            SearchResult res = SearchEngine.Search(items, "", false, false, false, false, SortField.Name, false, 3);
            Equal(10, res.TotalMatches, "empty query total count");
            Equal(3, res.Items.Count, "empty query limited items");
        }

        // ------------------------------------------------------------------
        // Other pure helpers
        // ------------------------------------------------------------------

        private static void LocalizationStrings()
        {
            Equal("Fast. Simple. Find Everything.", Localization.Get("tagline", "en"), "English tagline");
            Equal("Schnell. Einfach. Alles finden.", Localization.Get("tagline", "de"), "German tagline");
            Equal("H\u0131zl\u0131. Basit. Her \u015Eeyi Bul.", Localization.Get("tagline", "tr"), "Turkish tagline");
            Equal("H\u0131zl\u0131. Basit. Her \u015Eeyi Bul.", Localization.Get("tagline", "fr"), "unsupported language falls back to Turkish copy");
            Equal("PDF", Localization.Get("chipPdf", "de"), "PDF label is shared");
            Equal("Yeniden Tara", Localization.Get("rescan", "tr"), "Turkish rescan");
            Equal("Rescan", Localization.Get("rescan", "en"), "English rescan");
            Equal("Neu scannen", Localization.Get("rescan", "de"), "German rescan");
            Equal("missing.key", Localization.Get("missing.key", "en"), "unknown key passthrough");
        }

        private static void FormatHelperBytes()
        {
            Equal("0 B", FormatHelper.FormatBytes(0), "zero bytes");
            Equal("512 B", FormatHelper.FormatBytes(512), "plain bytes");
            Equal("1.0 KB", FormatHelper.FormatBytes(1024), "exact kilobyte");
            Equal("1.5 KB", FormatHelper.FormatBytes(1536), "fractional kilobyte");
            Equal("10 KB", FormatHelper.FormatBytes(10 * 1024), "ten kilobytes");
            Equal("2.0 MB", FormatHelper.FormatBytes(2L * 1024 * 1024), "two megabytes");
        }

        // ------------------------------------------------------------------
        // Test data
        // ------------------------------------------------------------------

        private static FileItem MakeFile(string name, string folder, string ext, long size, long modifiedTicks)
        {
            return MakeFile(name, folder, ext, size, modifiedTicks, folder.TrimEnd('\\') + "\\" + name);
        }

        private static FileItem MakeFile(string name, string folder, string ext, long size, long modifiedTicks, string fullPath)
        {
            return new FileItem
            {
                Name = name,
                NameLower = name.ToLowerInvariant(),
                FolderPath = folder,
                FullPath = fullPath,
                Ext = ext,
                IsDir = false,
                Size = size,
                ModifiedTicks = modifiedTicks
            };
        }

        private static FileItem MakeDir(string name, string folder, long modifiedTicks)
        {
            string full = folder.TrimEnd('\\') + "\\" + name;
            return new FileItem
            {
                Name = name,
                NameLower = name.ToLowerInvariant(),
                FolderPath = folder,
                FullPath = full,
                Ext = "",
                IsDir = true,
                Size = 0,
                ModifiedTicks = modifiedTicks
            };
        }
    }
}
