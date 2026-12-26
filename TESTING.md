# Testing Fresh Quests

Spoilers! This is the whole test plan: what's checked automatically, what's checked by playing, and when to do each.

## Overview

Most of the testing is fast and automatic, and playtesting is only for what the other tests can't reach.

| Layer | What it checks | Needs RimWorld | Runs on GitHub |
|---|---|---|---|
| Formatting and style | The C# code is tidy, with no warnings | No | Yes, except the mod's style checks |
| Unit tests | Each quest's rules, such as how the gambler's stakes are picked | No | Yes |
| Mod file tests | The code, defs, and English text agree with each other | No | Yes |
| Integration tests | Things in RimWorld that the mod finds by name still exist | Installed, but not running | No, they're skipped |
| Playtesting | Everything on screen, and what happens to real items, people, and animals | Yes | No |

To keep it that way, put a quest's rules in code that doesn't use RimWorld, as the gambler's `StakeLadder.cs` does, so that unit tests can cover them.

## When to test

- **Before each commit:** run the automated checks.
- **After changing a quest:** playtest the parts that changed.
- **Before each release:** run the automated checks, and playtest every quest.
- **After a RimWorld update:** run the automated checks on a computer with RimWorld installed, and then playtest every quest.

## Automated checks

You need the .NET 10 SDK or newer. This runs the formatting and style checks, the mod build, and all the tests:

```powershell
powershell -ExecutionPolicy Bypass -File ./Tools/Check.ps1
```

The integration tests look for RimWorld in the default Steam folder. If yours is somewhere else, set `RIMWORLD_DIR` to its folder. They're skipped if it isn't found.

## Playtesting

### Setup (once)

1. From the repo folder, build the mod with `dotnet build Source/FreshQuests -c Release`.
2. Run `powershell -ExecutionPolicy Bypass -File ./Tools/LinkMod.ps1`. It makes the mod appear in RimWorld's `Mods` folder, using links, so later builds show up by themselves. Run it again if the mod gets a new top-level folder.
3. Start RimWorld, turn on **Options → General → Development mode**, and activate **Fresh Quests** in **Mods**.

After changing code or XML, build, and then restart RimWorld, which only loads mods when it starts.

### The gambler

Use a colony with several kinds of valuables, some livestock, and a prisoner or slave. These are in the **Debug actions** menu, under **Fresh Quests**:

| Action | What it does |
|---|---|
| gambler: send a caravan with one | Sends a trader caravan with a gambler in it, ignoring the odds and the yearly limit |
| gambler: win every flip | Sets the current gambler's coin so that you win all three rounds |
| gambler: lose the first flip | Sets it so that you lose right away |
| gambler: win two, lose the last | Sets it so that you lose the most valuable stake |

- [ ] **Arrival:** a letter announces the gambler, and a pulsing cyan question mark is above one of the caravan's guards.
- [ ] **Wager:** a colonist can walk over and talk to them. The text reads well, the stakes feel worth thinking about, and what you'd win is something the caravan really has. Hovering over anything in the bet describes it, and its info button works.
- [ ] **Winning:** you get what was promised, and keep your own stake. Win some goods, and an animal or a person.
- [ ] **Losing:** what you bet leaves with the caravan. Lose some goods, and an animal or a person.
- [ ] **Walking away:** you can turn down the wager, skip one to see the next (only once, and never on the last round), stop after a win, or ignore the gambler until the caravan leaves. Unless you ignore them, the gambler has a fitting reply.
- [ ] **Poor colony:** with nothing worth 300 silver to sell, the caravan comes without a gambler.
- [ ] **Save and load:** saving while the gambler is there and loading again works. The coin lands the same way after loading, on purpose, so that players can't reload to win.
- [ ] **No red errors** in the log, with other mods, and with every expansion turned off.

## Reporting problems

Say what you did and what happened, and include the log: `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`.
