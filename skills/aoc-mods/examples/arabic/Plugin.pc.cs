using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

[BepInPlugin("fusion.aoc.arabic", "Arabic Language", "0.8.0")]
public class ArabicPlugin : BaseUnityPlugin {
    public static ManualLogSource Logger2;
    static readonly Dictionary<string,string> Map = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    static readonly List<KeyValuePair<Regex,string>> Patterns = new List<KeyValuePair<Regex,string>>();
    static readonly HashSet<string> Missing = new HashSet<string>();
    static string dir;
    static int uiSize = 160, mapSize = 125;

    void Awake() {
        Logger2 = Logger;
        dir = Path.GetDirectoryName(typeof(ArabicPlugin).Assembly.Location);
        Load(Path.Combine(dir, "ar.txt"));
        var go = new GameObject("ArabicScanner");
        DontDestroyOnLoad(go);
        go.hideFlags = HideFlags.HideAndDontSave;
        go.AddComponent<ArabicScanner>();
        Logger.LogInfo("Arabic loaded: " + (Map.Count + Patterns.Count) + " lines from " + dir);
    }

    static void Load(string path) {
        if (!File.Exists(path)) { Logger2.LogWarning("ar.txt not found: " + path); return; }
        foreach (var line in File.ReadAllLines(path)) {
            // the first '=' that is not inside a <tag>
            int i = -1, depth = 0;
            for (int j = 0; j < line.Length; j++) {
                if (line[j] == '<') depth++;
                else if (line[j] == '>') depth--;
                else if (line[j] == '=' && depth <= 0) { i = j; break; }
            }
            if (i < 1 || line.StartsWith("#")) continue;
            if (line.StartsWith("@")) {
                int n;
                if (int.TryParse(line.Substring(i + 1).Trim(), out n)) { if (line.StartsWith("@size")) uiSize = n; else mapSize = n; }
                continue;
            }
            string k = line.Substring(0, i).Trim().Replace("\\n", "\n"), v = line.Substring(i + 1).Trim().Replace("\\n", "\n");
            if (v.Length == 0) continue;
            if (k.Contains("{0}")) {
                var rx = "^" + Regex.Replace(Regex.Escape(k), @"\\\{\d}", "(.+?)") + "$";
                Patterns.Add(new KeyValuePair<Regex,string>(new Regex(rx, RegexOptions.IgnoreCase), v));
            } else Map[k] = v;
        }
    }

    static string Translate(string s) {
        if (string.IsNullOrEmpty(s) || Shaper.HasArabic(s)) return s;
        string key = s.Trim(), v;
        if (Map.TryGetValue(key, out v)) return v;
        // map names are often split over two lines
        if (Map.TryGetValue(Regex.Replace(key, @"\s+", " "), out v)) return v;
        foreach (var p in Patterns) {
            var m = p.Key.Match(key);
            if (!m.Success) continue;
            v = p.Value;
            for (int i = 1; i < m.Groups.Count; i++) v = v.Replace("{" + (i - 1) + "}", Translate(m.Groups[i].Value));
            return v;
        }
        if (key.Length > 1 && key.Length < 200 && Regex.IsMatch(key, "[A-Za-z]{2}") && Missing.Count < 3000 && Missing.Add(key)) {
            try { File.AppendAllText(Path.Combine(dir, "untranslated.txt"), key.Replace("\n", "\\n") + "=\n"); } catch (IOException) {}
        }
        return s;
    }

    static bool Shaped(string s) {
        foreach (char c in s) if (c >= 0xFE70 && c <= 0xFEFC) return true;
        return false;
    }

    public static void Apply(TMP_Text t) {
        // Typed text (the nation name box) is never translated; only the placeholder is.
        var input = t.GetComponentInParent<TMP_InputField>();
        if (input != null && (input.placeholder == null || input.placeholder.gameObject.GetInstanceID() != t.gameObject.GetInstanceID())) return;
        string s = t.text;
        if (string.IsNullOrEmpty(s)) return;
        if (Shaped(s)) {
            Straighten(t);
            // SetText(char[]/StringBuilder) changes what is drawn but leaves .text old
            string shown = t.GetParsedText();
            if (shown == null) return;
            shown = shown.Trim('\0', '\u200B', ' ');
            if (shown.Length == 0 || Shaper.HasArabic(shown)) return;
            s = shown;
        }
        string tr = Translate(s);
        if (!Shaper.HasArabic(tr)) {
            if (tr != s && tr != s.Trim()) { t.text = ""; t.text = tr; } // Latin-only replacements, e.g. credits
            return;
        }
        // map labels are world text and already large
        bool ui = t is TextMeshProUGUI && t.GetComponentInParent<BigNationName>() == null && t.GetComponentInParent<BigAllianceName>() == null;
        t.text = ""; // after SetText() the same string would be ignored
        string fixedText = Shaper.Fix(tr);
        t.text = tr.Contains("<size=") ? fixedText : "<size=" + (ui ? uiSize : mapSize) + "%>" + fixedText + "</size>";
        Straighten(t);
    }

    // The game bends and stretches map names one glyph at a time, which breaks joined letters.
    static void Straighten(TMP_Text t) {
        if (t.characterSpacing != 0) t.characterSpacing = 0;
        var nation = t.GetComponentInParent<BigNationName>();
        if (nation != null && Curved(nation)) { Flatten(nation); t.ForceMeshUpdate(false, true); }
        var alliance = t.GetComponentInParent<BigAllianceName>();
        if (alliance != null && Curved(alliance)) { Flatten(alliance); t.ForceMeshUpdate(false, true); }
    }

    // isCurved is private in the PC build
    static bool Curved(object o) { return Traverse.Create(o).Field("isCurved").GetValue<bool>(); }
    static void Flatten(object o) { Traverse.Create(o).Field("isCurved").SetValue(false); }

    static TMP_FontAsset font;
    public static void LoadFont() {
        string path = Path.Combine(dir, "arabic.ttf");
        try { font = TMP_FontAsset.CreateFontAsset(path, 0, 90, 6, GlyphRenderMode.SDFAA, 1024, 1024); }
        catch (Exception e) { Logger2.LogWarning("Font from path failed: " + e.Message); }
        if (font == null) { Logger2.LogError("Arabic font not loaded"); return; }
        font.hideFlags = HideFlags.HideAndDontSave;
        var list = TMP_Settings.fallbackFontAssets;
        if (list == null) { list = new System.Collections.Generic.List<TMP_FontAsset>(); TMP_Settings.fallbackFontAssets = list; }
        list.Add(font);
        Logger2.LogInfo("Arabic font ready");
    }
}

public class ArabicScanner : MonoBehaviour {
    float next;
    bool fontTried, failed;
    readonly System.Collections.Generic.List<TMP_Text> cache = new System.Collections.Generic.List<TMP_Text>();
    readonly System.Collections.Generic.Dictionary<int,string> last = new System.Collections.Generic.Dictionary<int,string>();

    // LateUpdate: after the game has written its text, before the frame is drawn
    void LateUpdate() {
        try {
            if (Time.unscaledTime >= next) {
                next = Time.unscaledTime + 0.15f;
                var all = Resources.FindObjectsOfTypeAll<TMP_Text>();
                if (all.Length == 0) return;
                if (!fontTried) { fontTried = true; ArabicPlugin.LoadFont(); }
                cache.Clear();
                for (int i = 0; i < all.Length; i++) {
                    var t = all[i];
                    if (t == null) continue;
                    cache.Add(t);
                    if (t.isActiveAndEnabled) Handle(t);
                }
                return;
            }
            foreach (var t in cache) {
                if (t == null || !t.isActiveAndEnabled) continue;
                string s = t.text, old;
                if (last.TryGetValue(t.GetInstanceID(), out old) && old == s) continue;
                Handle(t);
            }
        } catch (Exception e) {
            if (!failed) { failed = true; ArabicPlugin.Logger2.LogError("Scan error: " + e); }
        }
    }

    void Handle(TMP_Text t) {
        ArabicPlugin.Apply(t);
        last[t.GetInstanceID()] = t.text;
    }
}
