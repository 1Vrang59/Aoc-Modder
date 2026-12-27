using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

// Output is in visual order: letters are joined and each line is reversed, so TMP stays
// in its normal left-to-right mode and game text written later is never mirrored.
public static class Shaper {
    // code, isolated form, number of forms (2 = joins right only, 4 = both)
    static readonly int[,] T = {
        {0x621,0xFE80,1},{0x622,0xFE81,2},{0x623,0xFE83,2},{0x624,0xFE85,2},{0x625,0xFE87,2},{0x626,0xFE89,4},
        {0x627,0xFE8D,2},{0x628,0xFE8F,4},{0x629,0xFE93,2},{0x62A,0xFE95,4},{0x62B,0xFE99,4},{0x62C,0xFE9D,4},
        {0x62D,0xFEA1,4},{0x62E,0xFEA5,4},{0x62F,0xFEA9,2},{0x630,0xFEAB,2},{0x631,0xFEAD,2},{0x632,0xFEAF,2},
        {0x633,0xFEB1,4},{0x634,0xFEB5,4},{0x635,0xFEB9,4},{0x636,0xFEBD,4},{0x637,0xFEC1,4},{0x638,0xFEC5,4},
        {0x639,0xFEC9,4},{0x63A,0xFECD,4},{0x641,0xFED1,4},{0x642,0xFED5,4},{0x643,0xFED9,4},{0x644,0xFEDD,4},
        {0x645,0xFEE1,4},{0x646,0xFEE5,4},{0x647,0xFEE9,4},{0x648,0xFEED,2},{0x649,0xFEEF,2},{0x64A,0xFEF1,4}};

    static int Row(char c) { for (int i = 0; i < T.GetLength(0); i++) if (T[i,0] == c) return i; return -1; }
    static bool Mark(char c) { return c >= 0x64B && c <= 0x65F; }
    static bool Dual(char c) { int r = Row(c); return c == 0x640 || (r >= 0 && T[r,2] == 4); }
    static bool JoinsBack(char c) { int r = Row(c); return c == 0x640 || (r >= 0 && T[r,2] > 1); }
    public static bool HasArabic(string s) {
        foreach (char c in s) if ((c >= 0x600 && c <= 0x6FF) || (c >= 0xFE70 && c <= 0xFEFF)) return true;
        return false;
    }

    static readonly Regex Tags = new Regex(@"(<[^<>\n]+>)");

    struct Item { public string Text; public List<string> Style; }

    public static string Fix(string s) {
        if (string.IsNullOrEmpty(s) || !HasArabic(s)) return s;
        var lines = s.Split('\n');
        for (int i = 0; i < lines.Length; i++) lines[i] = Line(lines[i]);
        return string.Join("\n", lines);
    }

    static string TagName(string tag) { return tag.Trim('<', '>', '/').Split('=', ' ')[0].ToLowerInvariant(); }

    static string Line(string line) {
        var items = new List<Item>();
        var open = new List<string>();
        var parts = Tags.Split(line);
        for (int i = 0; i < parts.Length; i++) {
            if (i % 2 == 0) {
                foreach (char c in Segment(parts[i])) items.Add(new Item { Text = c.ToString(), Style = new List<string>(open) });
                continue;
            }
            string tag = parts[i], name = TagName(tag);
            if (name == "sprite" || name == "br" || name == "space") items.Add(new Item { Text = tag, Style = new List<string>(open) });
            else if (tag.StartsWith("</")) { int k = open.FindLastIndex(t => TagName(t) == name); if (k >= 0) open.RemoveAt(k); }
            else open.Add(tag);
        }
        items.Reverse();
        // keep numbers and Latin words readable after the reversal
        for (int i = 0; i < items.Count; ) {
            int j = i;
            while (j < items.Count && IsLtr(items[j].Text)) j++;
            if (j > i) {
                int a = i, b = j;
                while (a < b && !Strong(items[a].Text)) a++;
                while (b > a && !Strong(items[b - 1].Text) && items[b - 1].Text != "%") b--;
                items.Reverse(a, b - a);
                i = j;
            } else i++;
        }
        var o = new StringBuilder();
        var cur = new List<string>();
        foreach (var it in items) {
            int same = 0;
            while (same < cur.Count && same < it.Style.Count && cur[same] == it.Style[same]) same++;
            for (int k = cur.Count - 1; k >= same; k--) o.Append("</").Append(TagName(cur[k])).Append('>');
            for (int k = same; k < it.Style.Count; k++) o.Append(it.Style[k]);
            cur = it.Style;
            o.Append(it.Text);
        }
        for (int k = cur.Count - 1; k >= 0; k--) o.Append("</").Append(TagName(cur[k])).Append('>');
        return o.ToString();
    }

    static bool Strong(string t) { return t.Length == 1 && (char.IsLetterOrDigit(t[0]) || t[0] == '+' || t[0] == '-'); }

    static bool IsLtr(string t) {
        if (t.Length != 1) return false;
        char c = t[0];
        return (c < 128 && (char.IsLetterOrDigit(c) || " .,:'%/+-".IndexOf(c) >= 0)) || (c >= 0xC0 && c <= 0x24F);
    }

    static string Segment(string s) {
        var m = new StringBuilder(s);
        for (int i = 0; i < m.Length; i++) {
            switch (m[i]) { case '(': m[i] = ')'; break; case ')': m[i] = '('; break; case '[': m[i] = ']'; break; case ']': m[i] = '['; break; }
        }
        s = m.ToString();
        var o = new StringBuilder();
        for (int i = 0; i < s.Length; i++) {
            char c = s[i]; int r = Row(c);
            if (r < 0) { o.Append(c); continue; }
            int p = i - 1; while (p >= 0 && Mark(s[p])) p--;
            int n = i + 1; while (n < s.Length && Mark(s[n])) n++;
            bool prev = p >= 0 && Dual(s[p]) && T[r,2] > 1;
            if (c == 0x644 && n < s.Length) {
                int lig = s[n] == 0x622 ? 0xFEF5 : s[n] == 0x623 ? 0xFEF7 : s[n] == 0x625 ? 0xFEF9 : s[n] == 0x627 ? 0xFEFB : 0;
                if (lig != 0) { o.Append((char)(lig + (prev ? 1 : 0))); i = n; continue; }
            }
            bool next = T[r,2] == 4 && n < s.Length && JoinsBack(s[n]);
            int form = prev && next ? 3 : next ? 2 : prev ? 1 : 0;
            o.Append((char)(T[r,1] + form));
        }
        return o.ToString();
    }
}
