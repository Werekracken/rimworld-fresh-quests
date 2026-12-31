# Changelog

Each release of Fresh Quests, newest first. The version matches `<modVersion>` in `About/About.xml`, which RimWorld shows in its mod list.

## 1.4.0

- Changed how the loan quest's treasure map ends when it goes wrong. Both crews now raid your colony for the case at the same time, and fight each other as well as you. You keep the case if you can hold them off.

## 1.3.1

- Fixed small continuity and connection errors in some stories.

## 1.3.0

- Rewrote parts of many stories. They should be clearer, and make sense however the quest goes.
- For translators: the text of many stories has changed, so any translation of them needs updating.

## 1.2.0

- Added a slider to the mod settings for how likely these quests are, from 0.5x to 10x. A higher number makes the storyteller more likely to pick them over other quests, but it's still random. It also changes the chance that a trader caravan brings a gambler.
- Added automatic balancing, so these quests get a fair chance whichever expansions and quest mods you have. At 1x, each one now has the same chance as the likeliest random quest from RimWorld, its expansions, or your other mods that could come at the time. Quests that add colonists aren't compared, because the storyteller picks those separately. Only the chances of Fresh Quests are changed, never the others. Before, these quests could be very rare, especially with Royalty.
- The gambler now only waits for a day after any other new quest, instead of 3 days, so frequent quests no longer keep them away. There's still at least a year between gamblers.
- For modders: added a debug action, **shared: show the balance**, under **Fresh Quests** in development mode's **Debug actions** menu. It lists the random quests that could come now, from any mod, with each one's chance and weight. It also shows which quests are slowest to check, which can cause a pause just before a new quest arrives. A button copies the report.

## 1.1.0

- Rewrote several stories so that they belong more clearly in RimWorld, with more of its creatures, dangers, and places.
- Added a story to the sculpture quest: the only survivor of a tribe that was destroyed by mechanoids.
- Replaced the loan quest's cryptocurrency story with one about selling certificates of ownership, which suits any technology level.
- The loan quest's brewery story is now about chemshine. That story and the treasure map now need industrial technology.
- For translators: the text of these stories has changed, so any translation of them needs updating.

## 1.0.1

- The sculpture quest now only comes if you have a colonist who is assigned to do art. Before, it only needed one who was capable of it.

## 1.0.0

- Added a quest: the gambler. A guard with a trader caravan offers you a bet on a coin flip: something your colony could sell, against something of similar value from the caravan's stock. You can turn it down, stop while you're ahead, or keep playing to win more and hear why they gamble.
- Added a quest: the sculpture. A visitor asks you to sculpt their likeness and offers to pay by its quality. If you agree and let them stay with you for a short time, it's up to you when a sculpture is good enough to hand over. And your artists might find out why they want it.
- Added a quest: the loan. A stranger with big plans asks you for a loan, and offers a sealed case as collateral. If you agree, you can wait for them to come back, and hear how those plans turned out, or open the case and settle for what's inside.
- Added a quest: the sleep study. A researcher offers to pay you to let them write down your colonists' dreams for a few nights. If you agree, it could reveal hidden traits, for better or worse, and your colonists will share a strange dream that carries on from night to night. You can end the study at any time if you don't want to continue.
- Added mod settings, where you can turn each quest on or off.
- Added an uninstall tool in the mod settings, which prepares a game for removing the mod.
- All player-facing text can be translated.
