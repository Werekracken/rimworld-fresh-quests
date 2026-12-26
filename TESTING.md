# Testing Fresh Quests

Spoilers! This is the whole test plan: what's checked automatically, what's checked by playing, and when to do each.

## Overview

Most of the testing is fast and automatic, and playtesting is only for what the other tests can't reach.

| Layer | What it checks | Needs RimWorld | Runs on GitHub |
|---|---|---|---|
| Formatting and style | The C# code is tidy, with no warnings | No | Yes, except the mod's style checks |
| Unit tests | Each quest's rules, such as how the gambler's stakes are picked | No | Yes |
| Mod file tests | The code, defs, and English text agree with each other | No | Yes |
| Integration tests | Things in RimWorld that the mod refers to by name still exist | Installed, but not running | No, they're skipped |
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

### The visitor sculpture

Use a colony with an art bench and an artist. These are in the same menu:

| Action | What it does |
|---|---|
| bust: offer the quest | Offers the quest now, if the colony can have it |
| bust: make one of each quality | Drops seven sculptures of the visitor in their favorite material, and an excellent wooden one |
| bust: run out of time | Makes the visitor start to leave |

- [ ] **Offer:** the quest reads well, and the favorite material suits the colony. The heirloom can be inspected before accepting. Declining works.
- [ ] **Visit:** the visitor joins as a temporary colonist, with a home faction and a time to leave. They don't work, and their heirloom can't be taken from their gear.
- [ ] **Sculpting:** the bill is only at the art bench while the visitor is there. Each sculpture's title and description are about them, and read well at different qualities.
- [ ] **Studying:** colonists assigned to art work seek out the visitor about twice a day. Their log shows them asking about the visitor's life, and the visitor gets a mood boost.
- [ ] **Handing over:** right-clicking the visitor lists the sculptures and what each would earn, with nothing cut off, and says how the visitor's mood changes it. Try a favorite that earns the heirloom, a poor one, and an awful one. The payment, goodwill, and reply all match, and the visitor leaves with the sculpture. Any bills left, even "do forever", are gone.
- [ ] **Running out of time:** a letter says they're leaving, and a sculpture can still be handed over on their way out. If not, the quest fails once they're gone.
- [ ] **Harm:** if the visitor is arrested, banished, or killed, the quest fails and their faction minds.
- [ ] **Save and load:** saving during the visit and loading again works.
- [ ] **No red errors** in the log, with other mods, and with every expansion turned off.

## Reporting problems

Say what you did and what happened, and include the log: `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`.
