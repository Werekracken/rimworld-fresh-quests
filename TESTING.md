# Testing Fresh Quests

Spoilers! This is the whole test plan: what's checked automatically, what's checked by playing, and when to do each.

## Overview

Most of the testing is fast and automatic, and playtesting is only for what the other tests can't reach.

| Layer | What it checks | Needs RimWorld | Runs on GitHub |
|---|---|---|---|
| Formatting and style | The C# code is tidy, with no warnings | No | Yes, except the mod's style checks |
| Unit tests | Each quest's rules, such as how the gambler's stakes are picked | No | Yes |
| Mod file tests | The code, defs, and English text agree with each other, and everything a quest keeps track of is saved | No | Yes |
| Integration tests | Things in RimWorld that the mod refers to by name still exist, and don't need an expansion | Installed, but not running | No, they're skipped |
| Playtesting | Everything on screen, and what happens to real items, people, and animals | Yes | No |

To keep it that way, put a quest's rules in code that doesn't use RimWorld, as the gambler's `StakeLadder.cs` does, so that unit tests can cover them. Before adding a playtest check, see if a test could do it instead. Keep the checklists to a few broad checks for each quest.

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

### Every quest

- [ ] **Save and load** partway through, during a visit if there is one. It carries on as before.
- [ ] **No red errors** in the log, with other mods, and with every expansion turned off.
- [ ] **Spacing:** over a year at high speed, without debug actions, no two of my quests are active together.
- [ ] **Turn quests off** in the mod settings, and restart RimWorld. They're still off, and don't come up in a year at high speed, but one that had already started carries on. Debug actions still work.
- [ ] **Remove the mod** from a copy of a save with a visitor staying, a loan running, somebody working on a sculpture, and sealed cases and visitor sculptures in a stockpile, on a shelf, and on display. Use the button in the mod settings, save, turn off the mod, and load it. The visitor leaves, the items and their places in storage are gone, the social logs work, and the log has no errors about Fresh Quests.

### The gambler

Use a colony with several kinds of valuables, some livestock, and a prisoner or slave. These are in the **Debug actions** menu, under **Fresh Quests**:

| Action | What it does |
|---|---|
| gambler: send a caravan with one | Sends a trader caravan with a gambler in it, ignoring the odds and the yearly limit |
| gambler: win every flip | Sets the current gambler's coin so that you win all three rounds |
| gambler: lose the first flip | Sets it so that you lose right away |
| gambler: win two, lose the last | Sets it so that you lose the most valuable stake |
| gambler: change the tale... | Changes the story they tell. The quest's description keeps the old one |

- [ ] **Play a whole game:** the bets are worth thinking about, and the gambler's story carries on between them and reads well. Goods, animals, and people you win or lose end up on the right side.
- [ ] **Walk away:** skip a wager, think about one and come back to it, stop after a win, and ignore the gambler until the caravan leaves.

### The sculpture

Use a colony with an art bench and an artist. These are in the same menu:

| Action | What it does |
|---|---|
| sculpture: offer the quest | Offers the quest now, if the colony can have it |
| sculpture: make one of each quality | Drops seven sculptures of the visitor in their favorite material, and an excellent wooden one |
| sculpture: change the story... | Changes why the visitor wants a sculpture, and starts their story again. The quest's description and the leaving letter keep the old one |
| sculpture: run out of time | Makes the visitor start to leave |

- [ ] **Play it through:** the visitor lives with you, artists study them now and then without chasing them around and hear their story in two parts, and the sculptures and their descriptions suit them. They pay what the window says, and leave.
- [ ] **Do badly:** hand over awful work, run out of time, and harm the visitor.

### The loan

Use a colony with at least 500 silver in storage. These are in the same menu:

| Action | What it does |
|---|---|
| loan: offer without a complication | Sends a borrower. There's also one of these for let it ride, the buyer, an honest claimant, a lying claimant, and the second loan |
| loan: fail now | Ruins the borrower, and brings the news at once |
| loan: change the venture... | Changes what the borrower wants the silver for, at any point. The quest's description keeps the old one |
| loan: skip to the next step | Brings whatever happens next forward to now, and counts the skipped days as passed |
| loan: skip to the end | The same, but goes straight to the borrower's return, or to the news that they're ruined or caught. A complication that hasn't come yet is left out |

- [ ] **Wait for repayment:** the story carries on through every visit, what's owed keeps growing, and the borrower pays what was promised.
- [ ] **Open the case:** you're warned first, and then get what the letter says.
- [ ] **Meet each visitor:** the buyer, both kinds of claimant, the second loan, and letting it ride. The text reads well, and they leave as soon as you've answered.
- [ ] **Fail into a battle:** the ransom brings a raid. The wedding brings two families who fight outside the colony, and don't fight again after you rescue someone from each.

### The sleep study

Use a colony with at least three adult colonists. These are in the same menu:

| Action | What it does |
|---|---|
| sleep: offer the quest | Offers the quest now, if the colony can have it |
| sleep: skip to the morning | Brings the results now, as if every colonist had been studied |
| sleep: skip to the morning, and reveal everyone | The same, but reveals a hidden trait in everyone who doesn't have one yet |
| sleep: change the shared dream... | Starts a different dream, from its first night |

- [ ] **Play it through** without skipping: the researcher is a night owl, who sleeps in the day and sits up with sleeping colonists at night. Each morning brings pay for the colonists who were studied, the next part of the shared dream, and any traits that were found. They leave after the third.
- [ ] **End it early** by talking to the researcher, and check that nothing more is revealed.

## Reporting problems

Say what you did and what happened, and include the log: `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`.
