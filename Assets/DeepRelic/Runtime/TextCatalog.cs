using System;
using System.Collections.Generic;
using System.Text;

namespace DeepRelic
{
    // Static terms and reusable fragments for dynamic counters and equipment names.
    public static class TextCatalog
    {
        public const int Cell = 24, Columns = 21, Em = 20;
        private static readonly Dictionary<string, string[]> words = new Dictionary<string, string[]>();
        private static readonly Dictionary<char, List<string[]>> entries = new Dictionary<char, List<string[]>>();
        private static readonly Dictionary<char, int> letters = new Dictionary<char, int>();
        private static readonly Dictionary<string, string> cache = new Dictionary<string, string>();
        public static int GlyphCount => letters.Count;
        private static int cachedLanguage;

        public static void Load(string terms, string alphabet)
        {
            words.Clear();
            entries.Clear();
            letters.Clear();
            cache.Clear();
            for (int i = 0; i < alphabet.Length; i++) letters[alphabet[i]] = i;
            foreach (string line in terms.Split('\n'))
            {
                string[] row = line.TrimEnd('\r').Split('\t');
                if (row.Length != 5 || row[0].Length == 0) continue;
                words.Add(row[0], row);
                char initial = row[0][0];
                if (!entries.ContainsKey(initial)) entries.Add(initial, new List<string[]>());
                entries[initial].Add(row);
            }
            foreach (var list in entries.Values) list.Sort((a, b) => b[0].Length.CompareTo(a[0].Length));
        }

        public static int Glyph(char value)
        {
            return letters.TryGetValue(value, out int index) ? index : -1;
        }

        public static string Translate(string text, int language)
        {
            if (language <= 0 || language > 4 || text.Length == 0) return text;
            if (words.TryGetValue(text, out string[] exact)) return exact[language];
            if (language != cachedLanguage || cache.Count > 1024)
            {
                cache.Clear();
                cachedLanguage = language;
            }
            if (cache.TryGetValue(text, out string prior)) return prior;
            int start = 0;
            while (start < text.Length && !entries.ContainsKey(text[start])) start++;
            if (start == text.Length) return text;

            var result = new StringBuilder(text, 0, start, text.Length + 12);
            for (int i = start; i < text.Length;)
            {
                string[] found = null;
                if (entries.TryGetValue(text[i], out List<string[]> rows))
                {
                    foreach (string[] row in rows)
                        if (i + row[0].Length <= text.Length &&
                            string.CompareOrdinal(text, i, row[0], 0, row[0].Length) == 0)
                        { found = row; break; }
                }
                if (found == null) { result.Append(text[i++]); continue; }
                string token = found[language];
                string stem = found[0];
                if (stem == "体" && i > 0 && char.IsDigit(text[i - 1]))
                    token = language == 1 ? "" : language == 2 ? "마리" : language == 3 ? "只" : "隻";
                if (language == 1 && (stem == "階" || stem == "階へ" || stem == "個" || stem == "回" || stem == "門"))
                    token = "";
                if (token.Length == 0) { i += stem.Length; continue; }
                if (language == 1 && result.Length > 0 && char.IsLetterOrDigit(result[result.Length - 1]) && (char.IsLetter(token[0]) || token[0] == '-'))
                    result.Append(' ');
                result.Append(token);
                i += found[0].Length;
                if (language == 1 && char.IsLetter(token[token.Length - 1]) && i < text.Length && char.IsDigit(text[i]))
                    result.Append(' ');
            }
            return cache[text] = result.ToString().Trim();
        }
    }
}
