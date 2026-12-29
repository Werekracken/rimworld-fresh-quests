# Fresh Quests

A RimWorld 1.7 mod that adds new kinds of quests, for new players and for those who know the existing ones by heart.

- **The Gambler.** A guard with a trader caravan offers you a bet on a coin flip.
- **The Loan.** A stranger asks you for a loan, and offers a sealed case as collateral.
- **The Sculpture.** A visitor asks you to sculpt their likeness, and offers to pay by its quality.
- **The Sleep Study.** A researcher offers to pay you to let them write down your colonists' dreams.

Each one has decisions to make and stories to follow, and you can turn it on or off in the mod settings. [DESIGN.md](DESIGN.md) covers how each quest works and why, plus ideas for more. It has spoilers.

## Requirements

RimWorld 1.7. No expansions or Harmony needed.

## Compatibility

- **Other quest mods:** work alongside this one.
- **Items, materials, and traits from other mods:** can turn up in the quests.
- **Existing saves:** safe to add. Stockpiles you already have won't accept the sealed case or the visitor's sculpture until you allow them in the stockpile's storage settings.
- **Removing it:** prepare the game first. Load it, go to **Options → Mod settings → Fresh Quests**, and choose **Prepare to remove this mod**. Then save, and turn off the mod.

## Translations

All player-facing text can be translated, and translations are welcome. The [TRANSLATING.md](TRANSLATING.md) guide explains how. It has spoilers, because the stories are most of the text.

## Building and testing

You need the .NET 10 SDK or newer. Run every automated check from the repo folder:

```powershell
powershell -ExecutionPolicy Bypass -File ./Tools/Check.ps1
```

To make the mod appear in RimWorld's mod list, build it, and then run `powershell -ExecutionPolicy Bypass -File ./Tools/LinkMod.ps1`. [TESTING.md](TESTING.md) has the whole test plan, including playtesting, and also has spoilers.

Everything a quest adds is named after its folder in `Source/FreshQuests`, such as `FQ_GamblerIntro` and `gambler: win every flip`. Anything shared between quests uses `shared`.

## Publishing

The published mod is `About/`, `1.7/`, `Defs/`, `Languages/`, and `LICENSE`. RimWorld's Workshop uploader uploads everything in the mod's folder, so upload from the folder that `Tools/LinkMod.ps1` sets up, which holds only those. Never upload the whole repository: when you build, `Source/FreshQuests/obj/` holds build metadata with local file paths.

`About/Preview.png` is the preview image for the Workshop and the mod list. It's made from a screenshot of a trader caravan with a gambler, and must stay under 1 MB.

`About/ModIcon.png` is the icon in the mod options. It's RimWorld's own question mark in the blue that `QuestMark.cs` gives it above people's heads, because RimWorld can't color an icon that it loads from the game.

The first upload writes `About/PublishedFileId.txt`. Commit it: it ties future uploads to the same Workshop page.

RimWorld doesn't upload the page text. On the Workshop page, paste `Workshop/Description.bbcode` into the description. It describes each quest in the same words as the mod settings, which come from the quest's def. Update it whenever the README changes, so they stay in step.

For each release, bump `<modVersion>` in `About/About.xml` and add the release's notes to [CHANGELOG.md](CHANGELOG.md). RimWorld's uploader only sends an automatic change note, so after uploading, replace it with the release's notes on the Workshop page's **Change Notes** tab.

## AI disclosure

Sometimes AI assistance is used for code and documentation, but not for art or audio.

## License

[MIT](LICENSE).

Portions of the materials used to create this content/mod are trademarks and/or copyrighted works of Ludeon Studios Inc. All rights reserved by Ludeon. This content/mod is not official and is not endorsed by Ludeon.
