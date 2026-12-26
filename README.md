# Fresh Quests

A RimWorld 1.7 mod that adds new kinds of quests, made for players who know the existing ones by heart.

**In development:** the first quest, the gambler, is built but still being tested. [DESIGN.md](DESIGN.md) covers what's built, what's planned, and why, with spoilers.

## Building and testing

You need the .NET 10 SDK or newer. Run every check from the repo folder:

```powershell
powershell -ExecutionPolicy Bypass -File ./Tools/Check.ps1
```

To make the mod appear in RimWorld's mod list, build it, and then run `powershell -ExecutionPolicy Bypass -File ./Tools/LinkMod.ps1`. [PLAYTESTING.md](PLAYTESTING.md) covers testing the quests, and also has spoilers.

## Shortnames

Each quest has a shortname: one lowercase word, listed in [DESIGN.md](DESIGN.md). Everything a quest adds uses it, so that it's clear what belongs to which quest:

| What | Example |
|---|---|
| Debug actions | `gambler: win every flip` |
| Defs and text keys | `FQ_Gambler`, `FQ_GamblerIntro` |
| Folders for its code and tests | `Source/FreshQuests/Gambler`, `Tests/FreshQuests.Tests/Gambler` |
| Files for its defs and text | `Script_Gambler.xml`, `Gambler.xml` |

Anything that several quests share uses `shared` in place of a shortname.

## AI disclosure

Sometimes AI assistance is used for code and documentation, but not for art or audio.

## License

[MIT](LICENSE).
