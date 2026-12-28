# Fresh Quests

A RimWorld 1.7 mod that adds new kinds of quests, made for players who know the existing ones by heart.

[DESIGN.md](DESIGN.md) covers each quest and why it works the way it does, plus ideas for more. It has spoilers.

You can turn each quest on or off in the mod settings.

## Building and testing

You need the .NET 10 SDK or newer. Run every automated check from the repo folder:

```powershell
powershell -ExecutionPolicy Bypass -File ./Tools/Check.ps1
```

To make the mod appear in RimWorld's mod list, build it, and then run `powershell -ExecutionPolicy Bypass -File ./Tools/LinkMod.ps1`. [TESTING.md](TESTING.md) has the whole test plan, including playtesting, and also has spoilers.

Everything a quest adds is named after its folder in `Source/FreshQuests`, such as `FQ_GamblerIntro` and `gambler: win every flip`. Anything shared between quests uses `shared`.

## AI disclosure

Sometimes AI assistance is used for code and documentation, but not for art or audio.

## License

[MIT](LICENSE).
