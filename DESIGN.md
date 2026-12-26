# Design

Spoilers! This covers what Fresh Quests is for, how we decide what goes in it, and every quest we've built or might build. Update it whenever a quest is built, a new idea comes up, or our thinking changes.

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

### `gambler`: The gambler (complete)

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

### `bust`: The visitor sculpture (complete)

A visitor from another faction offers to stay for a few days while the colony makes a bust in their likeness. They have a favorite material, and pay by the quality of the result. The player decides when a sculpture is good enough to hand over, or whether to risk the time and materials on a better one.

- **It can be turned down.** The offer is an ordinary quest, and the visitor only comes if the player accepts. It comes from the random quest pool, at most once a year, and never in the first 30 days, because it's for a colony settled enough to spend time and materials on art.
- **It's only offered if it's possible.** The colony needs someone who can do artistic work, an art bench or the research to build one, and at least one suitable favorite material. The game's own art bench needs no research, but mods can change that. A bench doesn't have to be built yet.
- **The visitor is a temporary colonist for five days**, like the guests in the game's own quests. They need food and a bed, but don't work, so they can't make their own sculpture. An earlier version had them camp outside like a trader, but the point is that they're staying with you. A small sculpture takes about 7 hours of work at normal speed, so there's time for a few tries.
- **Make as many as you like, but hand over one.** Doing that ends the quest, and the visitor pays and leaves. It can be done early.
- **When time runs out, the visitor starts to leave**, and a letter says so. A sculpture can still be handed over until they're off the map. After that the quest fails, with no loss of goodwill. If the visitor is killed, kidnapped, banished, or otherwise mistreated, it also costs 5 goodwill, like in the game's own guest quests. Arresting them has the game's usual, much worse consequences.
- **The window shows what each sculpture would earn** before the player hands one over, so the choice is whether to try again, not a guess at the price.
- **Artists study the visitor.** About twice a day, colonists assigned to art work seek them out to ask about their life, before going back to the bench. It gives the artist a little skill, and the visitor a small mood boost.
- **A well-treated visitor pays more.** If their mood is 70% or higher at the handover, they pay 20% more silver and give 5 more goodwill. Below 35%, it's that much less. It never changes the heirloom, or what happens with awful work. The window says which one applies.
- **It has to be made for this visitor**, with a special bill that's only at the art bench while they're there. Other artwork doesn't count. When the quest ends, the bills are removed, and anything half finished gives back most of its material, as canceling it would.
- **The description is about the visitor**, not a random event like the game's other art. It mentions their name, age, work, or home, and awful work gets an unflattering one.
- **Players see "sculpture", not "bust" or "portrait"**. "Betsy's Bust" can be read another way, and other mods add portraits and paintings. The item is a "visitor sculpture", to tell it apart from the game's own sculptures.

**The favorite material** is only needed for the best reward, so it can be hard to get, but it should never be ruinous. To be chosen, it has to pass both of these:

- **The colony can get it, or can spare it.** Either it can be mined on the map, harvested, or made at a workbench the colony has, or one sculpture uses at most a quarter of what's in stock. Silver and gold always have to be in stock, because a sculpture takes 500 of either.
- **The colony can afford it.** The material for one sculpture is worth at most 5% of the colony's wealth, but that limit is never below 400 silver or above 5,000, like the gambler's. So silver needs 2,000 in stock and a wealth of 10,000, and gold needs 2,000 in stock and a wealth of 100,000.

Ore still hidden in a mountain counts. The player may not find it in time, but the request is a hint that it's there.

**The reward** is silver for the work, goodwill for the quality, and an heirloom as the top prize. These are the amounts for a visitor who's neither happy nor unhappy.

| Quality | Silver | Goodwill |
|---|---|---|
| Awful | None, and the visitor refuses the sculpture | -15 |
| Poor | The sculpture's market value | -5 |
| Normal | Market value + 200 | +5 |
| Good | Market value + 400 | +10 |
| Excellent | Market value + 700 | +15 |
| Masterwork | Market value + 1,000 | +20 |
| Legendary | Market value + 1,500 | +25 |

- **Paying market value covers the material** at normal quality or better. The game lowers the value of poor work, so a poor sculpture in an expensive material usually loses money.
- **The heirloom needs excellent quality or better, in the favorite material.** Each try has roughly a 2% chance of that at Artistic 6, 13% at 10, and 30% at 14.
- **The heirloom is something the visitor carries**, a fine weapon or piece of apparel out of the ones the game gives as high-quality rewards. The player can inspect it before accepting, so they know what they're playing for. Taking it by force has the game's normal consequences.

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
