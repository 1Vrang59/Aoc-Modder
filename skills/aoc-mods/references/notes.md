# Lessons from real runs (Ages of Conflict 4.5.2)

## Android (FusionCore)
- IL2CPP, .NET 10, BepInEx 6. A PC (Mono) DLL silently does not load.
- Harmony patching crashes (/data/.cache is not writable). Poll from a MonoBehaviour instead.
- Game fields appear as properties in the interop DLLs (e.g. BigNationName.isCurved).
- MonoBehaviours need the `(IntPtr ptr) : base(ptr)` constructor.
- Find objects with Resources.FindObjectsOfTypeAll(Il2CppType.Of<T>()) then TryCast<T>().
- Mod folder goes in BepInEx/plugins. Log: BepInEx/LogOutput.log.

## PC (Steam)
- Mono, BepInEx 5.4 x64. Some game fields are private: use HarmonyLib.Traverse.

## Text (TextMeshPro)
- SetText(char[]) leaves .text stale; GetParsedText() shows what is drawn. Assigning the same string as .text is ignored: set "" first.
- Arabic: join letters and emit visual order (examples/arabic/Shaper.cs). isRightToLeftText mirrored English text written later.
- Map country names are bent letter by letter: set isCurved=false on BigNationName / BigAllianceName.
- The nation name box is a TMP_InputField: do not rewrite typed text.
- Font: TMP_FontAsset.CreateFontAsset(path,...) added to TMP_Settings.fallbackFontAssets.

## Exploring the game code
- `apt-get install mono-utils`; then `monodis $AOC_REFS/pc/Assembly-CSharp.dll > acs.il`, then grep class, field and method names.
- Names come from the PC build; if a member is missing on Android, the compiler will say so.
