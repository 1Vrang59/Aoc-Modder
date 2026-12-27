---
name: aoc-mods
description: Build BepInEx mods for Ages of Conflict (Android via FusionCore, and PC/Steam) from a short prompt, with templates included (the user supplies the game DLLs). Use whenever the user asks for an AoC or Ages of Conflict mod, a new feature, a translation, a change or a bug fix to one, in any language (e.g. "سوي مود aoc"), even if they don't say "skill".
---
# Ages of Conflict mods

The user wants to type one prompt and get a working zip. Reply in their language. Game files are not included. If there is no refs folder yet, ask the user for one from their own copy of the game (layout in the plugin README), unzip it, and set AOC_REFS to the folder that holds pc/ and android/. Otherwise ask one question only if the feature itself is unclear.

1. Read references/notes.md. It records what already broke in real runs.
2. Find the real class and field names in the game code before writing (see "Exploring the game code"). Guessed names waste a round of testing.
3. Copy templates/<platform>/Plugin.cs to a new work folder and replace __ID__ and __NAME__.
4. Unless told otherwise, build both platforms:
   `bash <skill>/scripts/build.sh android MyMod src-android /mnt/user-data/outputs`
   `bash <skill>/scripts/build.sh pc MyMod src-pc /mnt/user-data/outputs`
5. Present the zips. Say that it compiled but was not tested in the game, give the install folder (BepInEx/plugins), and ask for a screenshot and LogOutput.log if something is wrong.

When fixing a mod, raise the version number so the log shows which build is running.
examples/arabic/ is a full working translation mod (font, shaping, text scanning).

The notes were checked against game version 4.5.2. After a game update, ask for new DLLs. Never redistribute the user's game files.
