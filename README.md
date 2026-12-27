# aoc-mods

A Claude plugin that builds BepInEx mods for Ages of Conflict (Android via FusionCore, and PC/Steam) from a short prompt.

Unofficial fan project, not affiliated with or endorsed by the game's developer.

## Game files are not included
You need your own copy of the game. Zip a folder named `refs` and attach it in the chat:

- `refs/pc/`: DLLs from the game's `Managed` folder, plus `BepInEx.dll` and `0Harmony.dll` from `BepInEx/core` (BepInEx 5.4 x64)
- `refs/android/`: DLLs from `BepInEx/interop` and `BepInEx/core` (BepInEx 6, IL2CPP)

You only need the folder for the platform you build. Tested game version: 4.5.2.

## Usage
Ask for a mod in any language, for example: "Make an AoC mod that shows the year in large text".

The build needs code execution and package downloads (.NET SDK or Mono).

## Credits
The Arabic example includes Noto Sans Arabic, Copyright Google LLC, under the SIL Open Font License 1.1 (https://openfontlicense.org).
