# Fresh Quests

A RimWorld 1.7 mod that adds new kinds of quests, for new players and for those who know the existing ones by heart.

[DESIGN.md](DESIGN.md) covers each quest and why it works the way it does, plus ideas for more. It has spoilers.

You can turn each quest on or off in the mod settings.

## Translations

All player-facing text can be translated, and translations are welcome. The [TRANSLATING.md](TRANSLATING.md) guide explains how. It has spoilers, because the stories are most of the text.

## Building and testing

You need the .NET 10 SDK or newer. Run every automated check from the repo folder:

```powershell
powershell -ExecutionPolicy Bypass -File ./Tools/Check.ps1
```

To make the mod appear in RimWorld's mod list, build it, and then run `powershell -ExecutionPolicy Bypass -File ./Tools/LinkMod.ps1`. [TESTING.md](TESTING.md) has the whole test plan, including playtesting, and also has spoilers.

Everything a quest adds is named after its folder in `Source/FreshQuests`, such as `FQ_GamblerIntro` and `gambler: win every flip`. Anything shared between quests uses `shared`.

`Workshop/Description.bbcode` is the text for the Steam Workshop page. It describes each quest in the same words as the mod settings, which come from the quest's def.

`About/Preview.png` is the preview image for the Workshop and the mod list. It's made from a screenshot of a trader caravan with a gambler, and must stay under 1 MB.

## AI disclosure

Sometimes AI assistance is used for code and documentation, but not for art or audio.

## License

[MIT](LICENSE).
