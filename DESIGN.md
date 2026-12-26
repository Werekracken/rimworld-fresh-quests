# Design

Spoilers! This covers what Fresh Quests is for, how we decide what goes in it, and every quest we've built or might build. Update it whenever a quest is built, a new idea comes up, or our thinking changes.

Each quest is listed with its shortname, in `code style`. The [README](README.md#shortnames) explains how those are used.

## Goal

Add quest variety for experienced players, who know the existing quests by heart. Every quest should be an original concept, not a rehash of one RimWorld already has.

## Principles

These apply to every quest.

- **Work with RimWorld's own design.** Reuse its systems, rules, and look wherever possible. For example, attacking a quest giver has the game's normal consequences, with no special rules of ours.
- **Fresh, but still RimWorld.** Quests can be funny, strange, or warm, but they belong in a harsh world, and the player can always handle them badly. Danger works best as the backdrop, not the whole point.
- **Give the player something new to do.** Each quest should ask for a kind of decision or task that RimWorld's quests rarely do, such as the gambler's choice of when to stop. A familiar theme is fine if the player's job in it is unfamiliar.
- **Give the player control over the gamble.** They should know what's at stake, and decide for themselves when to stop.
- **Make it personal.** A choice about something the colony already has, such as its goats, is harder than one about a random reward.
- **Expansions are optional where possible.** A quest can require an expansion or another mod if the idea needs it.
- **Support other popular mods where applicable.** Players use a lot of mods together, so quests should work alongside them, and make use of what they add where it fits. Using the game's own systems helps, because other mods' changes then carry over.

## Built quests

### `gambler`: The gambler (0.1.0)

A guard with a trader caravan turns out to be a gambler, and offers to bet on a coin flip. The colony bets something it owns against something from the caravan. There are up to three rounds, each for a more valuable stake than the last. Winnings are kept, and a loss ends the game, so the player decides when to stop.

- **Arrives with a caravan, as one of its guards.** They come and go with the caravan, and there's no extra visitor to manage. Each caravan has a 50% chance of bringing one, at most once a year.
- **Never comes to a colony with too little to bet.** The colony needs something it can sell worth at least 300 silver.
- **Anything that can be traded can be bet**, on both sides, including animals, slaves, and prisoners. It follows the game's trade rules, but ignores what each kind of trader would refuse to buy.
- **Winnings are the caravan's real stock**, of about the same value, with silver to make up the difference. An earlier version won you a copy of your own item, but it felt odd to win things the caravan wasn't carrying.
- **Limits keep the stakes interesting.** Each side bets at most five of one kind of animal, person, or item in a game, and at most two full stacks of goods. A stake is worth at most 5% of the colony's wealth, but that limit is never below 400 silver or above 5,000.
- **One wager can be skipped to see the next.** A dull wager shouldn't end the game. Skipping only works once, and a skipped wager is gone, because unlimited skips would make the early rounds pointless.
- **Similar things are bet together**, such as several animals, weapons, or textiles. It's how a person would make an offer. The groups are the game's own item categories, and one bet has up to three kinds of things.
- **No group is favored, and rounds don't repeat one if they can help it.** Every group with something worth enough is equally likely, however much of it the colony owns. Early versions kept betting the goats, and a pattern like that spoils the surprise.
- **Stakes are picked when the colonist starts talking**, so none of them can go missing first.
- **The coin is a fair 50/50, and decided when the gambler arrives.** Reloading a save doesn't change how it lands.
- **Not called "double or nothing",** because the prize isn't a copy and winnings are never at risk.

## Quests not built yet

None of these need the player to travel. Quest givers come to the colony, or something on the colony's map starts the quest. Later quests don't have to share that.

### Gambles

- `loan`: **The loan.** A stranger asks to borrow silver. The player chooses between a few amounts, which are increasing percentages of what the colony has. The stranger leaves a sealed case as security. The player either waits for repayment, without knowing how long it will take, or opens the case. Waiting is worthwhile, based on how much was borrowed and how long repayment took. Opening the case at best recoups the loan, but may be worth a lot less, and the loan then counts as repaid.
- `auction`: **The blind auction.** A broker sells three covered crates, one at a time. The player gets a vague clue for each, and only enough time to bid or pass.
- `investment`: **The investment.** An inventor asks for materials, and returns exactly a year later with a great device, a flawed one, or an apology.
- `artifact`: **The hungry artifact.** An odd artifact (a building, in RimWorld terms) asks for offerings. Each one brings a bigger blessing, but the requests get costlier, and stopping has a price. The player decides when to walk away.

### Race the clock

These two are close to each other. Merge them, or make them clearly different.

- `box`: **Firewalled mystery box.** There's a small chance to find one for sale from a trader. Starting to hack it begins a countdown of a couple of days. Finish in time and the colony gets the loot. Fail, and the box catches fire with the loot in it. The hacking needed should be challenging for the colony, and is calculated when the countdown starts. The loot is always randomized, but worth much more than the player paid, so the pawns' time and the drama are worth it.
- `pod`: **Sealed cargo pod.** Can be placed during map generation. Hacking it open starts a timer. Several things might be in the pod. Each has a bad effect if the timer runs out first, and a good effect or reward if the hacking finishes in time.

### Careful nurturing

These overlap as well, so consider releasing them apart.

- `beast`: **Foster beast.** Someone leaves a strange egg, with care instructions that are partly wrong. The player watches how it reacts to temperature and care. Cared for well, it hatches tame. Cared for poorly, it hatches maddened. Otherwise, it hatches wild.
- `seed`: **The seed vault.** A botanist leaves one unknown seed that needs careful growing. It could yield a rare crop, a medicine, or something that bites. It probably needs a custom plant that hides what it is until it matures.

### Discovery

- `dreams`: **Sleep study.** A researcher pays to monitor the colonists' dreams. It reveals hidden traits, but the player may not be happy with what's discovered.

### Graded work

- `bust`: **The bust** (from the ghostwriter idea, but strictly about art). A visitor offers to stay for a few days while the colony makes a bust in their likeness, in a material of their choosing. The reward matches the quality of the result.

## Story chains

A side story told over several quests, about five to start with. None are planned yet.

- **The player chooses to follow it.** Each step can be accepted, dismissed, or ignored, like any other quest.
- **It starts once per game.** The opening can be found in several ways, but stops appearing after it's been found.
- **Each step says what to do next**, and plays differently from the ones before it.
- **Each step is worth doing by itself**, so stopping early doesn't feel like a loss.
- **The final reward is impressive.** For example, a masterwork, legendary, or unique weapon, or a technology that's still far out of the colony's reach.

## Styles worth adding

Suggestions to balance the mix. None are decided yet.

| Style | Example | Likely effort |
|---|---|---|
| Restraint | A monk pays if nobody in the colony kills anything for 10 days | Low |
| More graded work | A noble commissions a coat or a feast | Low |
| Dilemma | Two visitors claim the same child, animal, or heirloom, and the player decides | Low to medium |
| Contest | A traveling champion challenges the colony's best shooter, cook, or drinker | Medium |
| Deduction | One of four guests is a thief, and the player has clues and one accusation | High |
| Callback | The gambler returns a year later, rich or broke depending on who won | Low to medium |

A suggested first release is about eight quests: three gambles, two graded work, and one each of restraint, dilemma, and nurturing.

## What RimWorld already does

Rough shares of RimWorld 1.7's random quest pool, worked out from the selection weights in the quest defs (Core, Royalty, Ideology, Biotech, and Odyssey). Real odds vary with the expansions and the colony. Special triggers and most of Odyssey's discovered sites aren't counted.

| Formula | Share | Examples |
|---|---|---|
| Accept a threat, get a reward or a recruit | ~40% | Chased joiners, shuttle crash, "draw the raiders to you" |
| Travel to a site to fight, loot, rescue, or deliver | ~35% | Bandit camp, item stash, trade request |
| Host or guard someone | ~15% | Refugees, prisoners, animals |
| Build, lend, or store something | ~10% | Monuments, pawn lending, toxic waste |

- Popular quest mods, such as the Vanilla Quests Expanded series and Go Explore!, mostly add more travel.
- Staying at the colony isn't new by itself: over half the pool already does, but it's mostly defending or hosting.
- Hidden outcomes aren't new by themselves either: there's a joiner with a mystery threat, refugees who may betray you, and peace talks.
- What's rare is **control over the gamble** (how much to stake, when to stop, whether to open the case), and **graded work**, where better work earns a better reward.
