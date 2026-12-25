using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace FindXNative
{
    public class SearchResult
    {
        public List<FileItem> Items { get; set; }
        public int TotalMatches { get; set; }
        public double ElapsedMs { get; set; }
    }

    public static class SearchEngine
    {
        public static List<string> Tokenize(string input)
        {
            List<string> tokens = new List<string>();
            if (string.IsNullOrWhiteSpace(input)) return tokens;

            bool inQuotes = false;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            foreach (char ch in input)
            {
                if (ch == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (char.IsWhiteSpace(ch) && !inQuotes)
                {
                    if (sb.Length > 0)
                    {
                        tokens.Add(sb.ToString());
                        sb.Clear();
                    }
                }
                else
                {
                    sb.Append(ch);
                }
            }
            if (sb.Length > 0)
                tokens.Add(sb.ToString());

            return tokens;
        }

        public static ParsedQuery Parse(string raw)
        {
            ParsedQuery q = new ParsedQuery();
            foreach (string token in Tokenize(raw))
            {
                string lower = token.ToLowerInvariant();

                // *.jpg / *.pdf / *.exe
                if (lower.StartsWith("*.") && lower.Length > 2)
                {
                    string ext = lower.Substring(2);
                    if (ext != "*")
                    {
                        q.Extensions.Add(ext);
                        continue;
                    }
                }

                // ext:png or ext:jpg,png
                if (lower.StartsWith("ext:"))
                {
                    string rest = lower.Substring(4);
                    foreach (string part in rest.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string clean = part.Trim().TrimStart('.');
                        if (clean.Length > 0)
                            q.Extensions.Add(clean);
                    }
                    continue;
                }

                // folder:Games or path:Desktop
                if (lower.StartsWith("folder:") || lower.StartsWith("path:"))
                {
                    int idx = token.IndexOf(':');
                    string val = token.Substring(idx + 1).Trim().Trim('"').ToLowerInvariant();
                    if (val.Length > 0)
                        q.Folders.Add(val);
                    continue;
                }

                // drive:C or drive:C:
                if (lower.StartsWith("drive:"))
                {
                    string val = lower.Substring(6).Trim().TrimEnd('\\', '/');
                    if (val.Length >= 1 && char.IsLetter(val[0]))
                    {
                        q.Drives.Add(char.ToUpperInvariant(val[0]) + ":");
                        continue;
                    }
                }

                // type:folder / type:file
                if (lower.StartsWith("type:"))
                {
                    string val = lower.Substring(5).Trim();
                    if (val == "folder" || val == "folders" || val == "dir" || val == "klasor" || val == "klasör")
                    {
                        q.OnlyFolders = true;
                        continue;
                    }
                    if (val == "file" || val == "files" || val == "dosya")
                    {
                        q.OnlyFiles = true;
                        continue;
                    }
                }

                // size:>100MB
                if (lower.StartsWith("size:"))
                {
                    SizeFilter sf = ParseSize(lower.Substring(5).Trim());
                    if (sf != null)
                    {
                        q.SizeFilters.Add(sf);
                        continue;
                    }
                }

                // modified:today
                if (lower.StartsWith("modified:") || lower.StartsWith("dm:"))
                {
                    int idx = lower.IndexOf(':');
                    string val = lower.Substring(idx + 1).Trim();
                    long? after, before;
                    if (ParseDateFilter(val, out after, out before))
                    {
                        if (after.HasValue) q.ModifiedAfterTicks = after;
                        if (before.HasValue) q.ModifiedBeforeTicks = before;
                        continue;
                    }
                }

                // Direct shorthand: if user types "pdf" alone? No, match substring normally!
                q.Terms.Add(token);
            }
            return q;
        }

        private static SizeFilter ParseSize(string expr)
        {
            if (string.IsNullOrEmpty(expr)) return null;
            SizeCompare op = SizeCompare.Eq;
            string numPart = expr;

            if (expr.StartsWith(">=")) { op = SizeCompare.Gte; numPart = expr.Substring(2); }
            else if (expr.StartsWith("<=")) { op = SizeCompare.Lte; numPart = expr.Substring(2); }
            else if (expr.StartsWith(">")) { op = SizeCompare.Gt; numPart = expr.Substring(1); }
            else if (expr.StartsWith("<")) { op = SizeCompare.Lt; numPart = expr.Substring(1); }
            else if (expr.StartsWith("=")) { op = SizeCompare.Eq; numPart = expr.Substring(1); }

            numPart = numPart.Trim().ToLowerInvariant();
            int split = 0;
            while (split < numPart.Length && (char.IsDigit(numPart[split]) || numPart[split] == '.'))
                split++;
            if (split == 0) return null;

            double val;
            if (!double.TryParse(numPart.Substring(0, split), NumberStyles.Float, CultureInfo.InvariantCulture, out val))
                return null;

            string unit = numPart.Substring(split).Trim();
            double mult = 1;
            switch (unit)
            {
                case "":
                case "b":
                    mult = 1; break;
                case "k":
                case "kb":
                    mult = 1024.0; break;
                case "m":
                case "mb":
                    mult = 1024.0 * 1024.0; break;
                case "g":
                case "gb":
                    mult = 1024.0 * 1024.0 * 1024.0; break;
                case "t":
                case "tb":
                    mult = 1024.0 * 1024.0 * 1024.0 * 1024.0; break;
                default:
                    return null;
            }

            return new SizeFilter { Op = op, Bytes = (long)(val * mult) };
        }

        private static bool ParseDateFilter(string expr, out long? after, out long? before)
        {
            after = null;
            before = null;
            DateTime today = DateTime.Now.Date;

            if (expr == "today" || expr == "bugun" || expr == "bugün")
            {
                after = today.ToUniversalTime().Ticks;
                return true;
            }
            if (expr == "yesterday" || expr == "dun" || expr == "dün")
            {
                after = today.AddDays(-1).ToUniversalTime().Ticks;
                before = today.ToUniversalTime().Ticks;
                return true;
            }
            if (expr == "week" || expr == "7d" || expr == "hafta")
            {
                after = today.AddDays(-7).ToUniversalTime().Ticks;
                return true;
            }
            if (expr == "month" || expr == "30d" || expr == "ay")
            {
                after = today.AddDays(-30).ToUniversalTime().Ticks;
                return true;
            }
            if (expr == "year" || expr == "yil" || expr == "yıl")
            {
                after = new DateTime(today.Year, 1, 1).ToUniversalTime().Ticks;
                return true;
            }

            DateTime parsed;
            if (DateTime.TryParseExact(expr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
            {
                after = parsed.ToUniversalTime().Ticks;
                before = parsed.AddDays(1).ToUniversalTime().Ticks;
                return true;
            }

            return false;
        }

        public static SearchResult Search(
            List<FileItem> snapshot,
            string query,
            bool matchCase,
            bool matchPath,
            bool onlyFilesToggle,
            bool onlyFoldersToggle,
            SortField sortBy,
            bool sortDesc,
            int maxResults)
        {
            Stopwatch sw = Stopwatch.StartNew();
            ParsedQuery pq = Parse(query);

            bool needFiles = onlyFilesToggle || pq.OnlyFiles;
            bool needFolders = onlyFoldersToggle || pq.OnlyFolders;
            StringComparison cmp = matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

            string[] lowerTerms = null;
            if (pq.Terms.Count > 0)
            {
                lowerTerms = new string[pq.Terms.Count];
                for (int i = 0; i < pq.Terms.Count; i++)
                    lowerTerms[i] = matchCase ? pq.Terms[i] : pq.Terms[i].ToLowerInvariant();
            }

            List<FileItem> matches = new List<FileItem>(Math.Min(maxResults, 1024));
            int totalMatches = 0;
            bool canEarlyStop = (sortBy == SortField.Name && !sortDesc && pq.IsEmpty);

            for (int i = 0; i < snapshot.Count; i++)
            {
                FileItem item = snapshot[i];

                if (needFiles && !needFolders && item.IsDir) continue;
                if (needFolders && !needFiles && !item.IsDir) continue;

                if (pq.Extensions.Count > 0)
                {
                    if (item.IsDir || !pq.Extensions.Contains(item.Ext)) continue;
                }

                if (pq.Drives.Count > 0)
                {
                    if (item.FullPath.Length < 2 || !pq.Drives.Contains(item.FullPath.Substring(0, 2)))
                        continue;
                }

                if (pq.Folders.Count > 0)
                {
                    bool okFolder = true;
                    string folderLower = item.FolderPath;
                    for (int f = 0; f < pq.Folders.Count; f++)
                    {
                        if (folderLower.IndexOf(pq.Folders[f], StringComparison.OrdinalIgnoreCase) < 0)
                        {
                            okFolder = false;
                            break;
                        }
                    }
                    if (!okFolder) continue;
                }

                if (pq.SizeFilters.Count > 0)
                {
                    if (item.IsDir) continue;
                    bool okSize = true;
                    for (int s = 0; s < pq.SizeFilters.Count; s++)
                    {
                        SizeFilter sf = pq.SizeFilters[s];
                        switch (sf.Op)
                        {
                            case SizeCompare.Gt: if (!(item.Size > sf.Bytes)) okSize = false; break;
                            case SizeCompare.Gte: if (!(item.Size >= sf.Bytes)) okSize = false; break;
                            case SizeCompare.Lt: if (!(item.Size < sf.Bytes)) okSize = false; break;
                            case SizeCompare.Lte: if (!(item.Size <= sf.Bytes)) okSize = false; break;
                            case SizeCompare.Eq: if (!(item.Size == sf.Bytes)) okSize = false; break;
                        }
                        if (!okSize) break;
                    }
                    if (!okSize) continue;
                }

                if (pq.ModifiedAfterTicks.HasValue && item.ModifiedTicks < pq.ModifiedAfterTicks.Value)
                    continue;
                if (pq.ModifiedBeforeTicks.HasValue && item.ModifiedTicks >= pq.ModifiedBeforeTicks.Value)
                    continue;

                if (lowerTerms != null)
                {
                    bool okTerms = true;
                    for (int t = 0; t < lowerTerms.Length; t++)
                    {
                        string term = lowerTerms[t];
                        string hay = matchPath
                            ? (matchCase ? item.FullPath : item.FullPath)
                            : (matchCase ? item.Name : item.NameLower);

                        if (term.IndexOf('*') >= 0 || term.IndexOf('?') >= 0)
                        {
                            if (!WildcardMatch(hay, term, cmp))
                            {
                                okTerms = false;
                                break;
                            }
                        }
                        else if (hay.IndexOf(term, matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase) < 0)
                        {
                            okTerms = false;
                            break;
                        }
                    }
                    if (!okTerms) continue;
                }

                totalMatches++;
                if (matches.Count < maxResults || !canEarlyStop)
                {
                    if (matches.Count < 150000)
                        matches.Add(item);
                }
                if (canEarlyStop && matches.Count >= maxResults)
                {
                    totalMatches = snapshot.Count;
                    break;
                }
            }

            if (matches.Count > 1 && !canEarlyStop)
            {
                matches.Sort((a, b) =>
                {
                    if (a.IsDir != b.IsDir)
                        return a.IsDir ? -1 : 1;

                    int res = 0;
                    switch (sortBy)
                    {
                        case SortField.Name:
                            res = string.Compare(a.NameLower, b.NameLower, StringComparison.Ordinal);
                            break;
                        case SortField.Path:
                            res = string.Compare(a.FolderPath, b.FolderPath, StringComparison.OrdinalIgnoreCase);
                            break;
                        case SortField.Size:
                            res = a.Size.CompareTo(b.Size);
                            break;
                        case SortField.Extension:
                            res = string.Compare(a.Ext, b.Ext, StringComparison.OrdinalIgnoreCase);
                            break;
                        case SortField.Modified:
                            res = a.ModifiedTicks.CompareTo(b.ModifiedTicks);
                            break;
                    }
                    return sortDesc ? -res : res;
                });
            }

            if (matches.Count > maxResults)
                matches = matches.GetRange(0, maxResults);

            sw.Stop();
            return new SearchResult
            {
                Items = matches,
                TotalMatches = totalMatches,
                ElapsedMs = sw.Elapsed.TotalMilliseconds
            };
        }

        private static bool WildcardMatch(string text, string pattern, StringComparison cmp)
        {
            // Convert simple glob (* and ?) to iterative match
            int ti = 0, pi = 0, starIdx = -1, matchIdx = 0;
            bool ci = (cmp == StringComparison.OrdinalIgnoreCase);
            while (ti < text.Length)
            {
                if (pi < pattern.Length && (pattern[pi] == '?' || CharEq(text[ti], pattern[pi], ci)))
                {
                    ti++;
                    pi++;
                }
                else if (pi < pattern.Length && pattern[pi] == '*')
                {
                    starIdx = pi++;
                    matchIdx = ti;
                }
                else if (starIdx != -1)
                {
                    pi = starIdx + 1;
                    ti = ++matchIdx;
                }
                else
                {
                    return false;
                }
            }
            while (pi < pattern.Length && pattern[pi] == '*') pi++;
            return pi == pattern.Length;
        }

        private static bool CharEq(char a, char b, bool ci)
        {
            return ci ? char.ToLowerInvariant(a) == char.ToLowerInvariant(b) : a == b;
        }
    }
}
