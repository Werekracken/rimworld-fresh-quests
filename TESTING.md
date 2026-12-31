# Testing Fresh Quests

Spoilers! This is the whole test plan: what's checked automatically, what's checked by playing, and when to do each.

## Overview

Most of the testing is fast and automatic, and playtesting is only for what the other tests can't reach.

| Layer | What it checks | Runs on GitHub |
|---|---|---|
| Formatting and style | The C# code is tidy, with no warnings | Yes, except the mod's style checks |
| Unit tests | Each quest's rules, and that the code, defs, and English text agree with each other | Yes |
| Integration tests | Things in RimWorld that the mod refers to by name still exist, and don't need an expansion | No, they need RimWorld installed |
| Playtesting | Everything on screen, and what happens to real items, people, and animals | No |

Put a quest's rules in code that doesn't use RimWorld, as `StakeLadder.cs` does, so that unit tests can cover them. Before adding a playtest check, see if a test could do it instead.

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
- [ ] **Balance:** `shared: show the balance` gives each of my quests the same chance as the likeliest other quest, unless it came too recently or is too early. Moving the slider in the mod settings changes it, and it's still set after restarting RimWorld.
- [ ] **Turn quests off** in the mod settings, and restart RimWorld. They're still off, and don't come up in a year at high speed, but one that had already started carries on. Debug actions still work.
- [ ] **Remove the mod** from a copy of a save with a visitor staying, a loan running, somebody working on a sculpture, and sealed cases and visitor sculptures in a stockpile, on a shelf, and on display. Use the button in the mod settings, save, turn off the mod, and load it. The visitor leaves, the items and their places in storage are gone, the social logs work, and the log has no errors about Fresh Quests.

Each quest below has debug actions in the **Debug actions** menu, under **Fresh Quests**. They ignore the spacing and the mod settings. The ones that change a story don't change the quest's description.

### The gambler

Use a colony with several kinds of valuables, some livestock, and a prisoner or slave.

- [ ] **Play a whole game:** the bets are worth thinking about, and the gambler's story carries on between them and reads well. Goods, animals, and people you win or lose end up on the right side.
- [ ] **Walk away:** skip a wager, think about one and come back to it, stop after a win, and ignore the gambler until the caravan leaves.

### The sculpture

Use a colony with an art bench and a colonist assigned to art.

- [ ] **Play it through:** the visitor lives with you, artists study them now and then without chasing them around and hear their story in two parts, and the sculptures and their descriptions suit them. They pay what the window says, and leave.
- [ ] **Do badly:** hand over awful work, run out of time, and harm the visitor.

### The loan

Use a colony with at least 500 silver in storage. Skipping counts the skipped days as passed, and skipping to the end leaves out a complication that hasn't come yet.

- [ ] **Wait for repayment:** the story carries on through every visit, what's owed keeps growing, and the borrower pays what was promised.
- [ ] **Open the case:** you're warned first, and then get what the letter says.
- [ ] **Meet each visitor:** the buyer, both kinds of claimant, the second loan, and letting it ride. The text reads well, and they leave as soon as you've answered.
- [ ] **Fail into a battle:** the ransom brings a raid. The wedding brings two families who fight outside the colony, and don't fight again after you rescue someone from each. The treasure map brings two crews who attack from different sides, and fight you and each other. The case is still there.

### The sleep study

Use a colony with at least three adult colonists. Skipping to the morning counts every colonist as studied.

- [ ] **Play it through** without skipping: the researcher is a night owl, who sleeps in the day and sits up with sleeping colonists at night. Each morning brings pay for the colonists who were studied, the next part of the shared dream, and any traits that were found. They leave after the third.
- [ ] **End it early** by talking to the researcher, and check that nothing more is revealed.

## Reporting problems

Say what you did and what happened, and include the log: `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`.
