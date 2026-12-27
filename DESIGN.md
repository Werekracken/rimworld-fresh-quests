# Design

Spoilers! This covers what Fresh Quests is for, how we decide what goes in it, and every quest we've built or might build. Update it whenever a quest is built, a new idea comes up, or our thinking changes.

## Goal

Add quest variety for experienced players, who know the existing quests by heart. Every quest should be an original concept, not a rehash of one RimWorld already has.

## Principles

These apply to every quest.

- **Work with RimWorld's own design.** Reuse its systems, rules, and look wherever possible. For example, attacking a quest giver has the game's normal consequences, with no special rules of ours.
- **Fresh, but still RimWorld.** Quests can be funny, strange, or warm, but they belong in a harsh world, and the player can always handle them badly. Danger works best as the backdrop, not the whole point.
- **Keep the stories believable.** Visitors are people with hard lives, and their stories reflect that, though not all of them have to be grim. Humor is dry, and in small doses. Anything stranger needs a quest that supports it, as dreams do.
- **Give the player something new to do.** Each quest should ask for a kind of decision or task that RimWorld's quests rarely do, such as the gambler's choice of when to stop. A familiar theme is fine if the player's job in it is unfamiliar.
- **Give the player control over the gamble.** They should know what's at stake, and decide for themselves when to stop.
- **Make it personal.** A choice about something the colony already has, such as its goats, is harder than one about a random reward.
- **Expansions are optional where possible.** A quest can require an expansion or another mod if the idea needs it.
- **Support other popular mods where applicable.** Players use a lot of mods together, so quests should work alongside them, and make use of what they add where it fits. Using the game's own systems helps, because other mods' changes then carry over.

## Spacing

A mod full of quests shouldn't overwhelm players, on top of the game's own quests and those from other mods. These rules apply to every quest, and `SpacingRules.cs` has the numbers.

1. **Use the game's random quest pool by default.** The storyteller decides when a quest comes, and then draws one from the pool, which other mods share. So more quests in the pool means more variety, not more quests. A quest only starts another way if its story needs it, such as the gambler, who comes with a caravan.
2. **One of ours at a time, and at least 10 days after the last one ended.** An offer that's waiting for an answer counts. If one from the pool can't run, the game draws another quest instead, so the player doesn't miss out.
3. **A quest from outside the pool waits until 3 days after any new quest**, including the game's and other mods'. That's the usual gap that most storytellers leave between random quests.
4. **Ours can weigh at most 4 in the pool, all together.** The game's own quests weigh about 7 without expansions, so ours would soon crowd them out if each weighed 1. When we reach the limit, each one has to weigh less.

- **We don't change the storyteller or other mods' quests.** Players chose those. It means that another quest can still arrive just after one of ours.
- **There's no setting for how often quests come.** We can add one if players ask for it.
- **The tests check rules 2 to 4**, including that every quest asks for room before it starts. Debug actions ignore the spacing.

## Built quests

Each quest has its pitch, a table of its paths, and the reasons behind it. Leave out how it works and any numbers that aren't in a table, because the code has those. Update the tables whenever a quest changes.

### The gambler

A guard with a trader caravan offers to bet on a coin flip: something the colony owns against something from the caravan. There are up to three wagers, each for more than the last. Winnings are kept, and a loss ends the game, so the question is when to stop.

| When | The player's choice | What happens | How it ends |
|---|---|---|---|
| Any wager but the last | Skip it (once a game) | That wager is gone, and the next one is offered | The game goes on, with one less prize to win |
| Any wager | Think about it | The gambler waits with the same wager, or another if something in it is gone | The game goes on, until the caravan leaves |
| Any wager | Stop, or never play | The gambler leaves with the caravan | The player keeps any winnings |
| Any wager but the last | Bet, and win | The prize is the player's, and the next stake is bigger | The game goes on |
| The last wager | Bet, and win | The prize is the player's | The best ending: up to three prizes |
| Any wager | Bet, and lose | The stake is gone, but not earlier winnings | The game is over |

**Why it's like this:**

- **Winnings are the caravan's real stock.** Winning a copy of your own item felt odd.
- **Only one wager can be skipped.** A dull one shouldn't end the game, but unlimited skips would make the early wagers pointless.
- **Thinking about it doesn't change the wagers.** If something in one is used up or traded away in the meantime, another takes its place, as long as there's something that fits.
- **No kind of item is favored.** Early versions kept betting the goats, and a pattern like that spoils the surprise.
- **The coin is flipped when the player calls it.** Deciding it in advance would stop players from reloading for a better result, but losing again after calling the other side looks like cheating. The offered stakes still don't change after a reload.
- **The player is told that the coin is fair**, with the odds, before they play. Losing something valuable makes anyone suspicious, and the gambler's own word isn't enough.
- **It isn't called "double or nothing"**, because the prize isn't a copy and winnings are never at risk.
- **Every gambler has a reason to play**, told a part at a time between the wagers. Playing on also means hearing more of it, which is one more temptation.
- **The tales only change the story, never the odds or the stakes**, and nothing in them hints at how the coin will land.
- **Tales that the player hasn't heard come first.** Turning the gambler down counts, but letting them leave without talking doesn't.
- **The gambler could be anyone on this world.** Each has a believable reason. One is an addict who never admits it, and one is a professional who knows exactly what they're doing.

**The tales.** Each is why a gambler plays:

| Tale | First wager | Second wager | Last wager | The player wins it all | The player loses |
|---|---|---|---|---|---|
| The night watch | Two guards used to flip for the watch | They won, and stayed in bed | Raiders killed the other guard, and they've been trying to lose ever since | They finally lose one | They win again, and hate it |
| The debt | They owe dangerous people, and one good day would clear it | They had enough once, and tried to double it | They'll stop after this one | It has to turn around, and please don't tell the trader | They forget about the debt, and look for another game |
| The land | They want to settle down and start a family | They've picked a place that's easy to defend | Somebody else might take it first | Ten more years of work | They can afford the first room, and somebody at home will be glad |
| The stake | They were a slave, and their owner bet them on a flip | Nobody told them there was a game | They earned their freedom, and were given the coin | This time, they agreed to it | They remember how quick it is |
| The shell | A mortar shell landed by their bed, and didn't go off | They wonder if that used up their luck | Small bets can't tell them | There's a limit, so they'll be careful | There's some left, which worries them |
| The professional | Guarding is only how they travel | The coin is fair, but most people don't know when to stop | They only bet what they can afford to lose | They planned for it | They won't tell you not to try to win it back |

### The sculpture

A visitor stays for a few days while the colony sculpts their likeness, and pays by its quality. They have a favorite material, and an heirloom to give for excellent work in it. The question is when a sculpture is good enough to hand over, and when to risk more time and materials on a better one.

| When | The player's choice | What happens | How it ends |
|---|---|---|---|
| The offer | Decline it, or let it expire | The visitor never comes | Nothing gained or lost |
| The visit | Hand over a sculpture | The visitor pays by quality, as below | The quest ends, even if there's time left |
| The visit | Keep trying for a better one | More time and materials spent | The choice comes up again |
| Time runs out | Hand one over before they're off the map | The same as during the visit | The same as during the visit |
| Time runs out | Hand over nothing | The visitor goes home | Failure, with no goodwill lost |
| Any time | Harm the visitor | The game's usual consequences | Failure, and goodwill lost |

| Quality | Silver | Goodwill | Heirloom, if it's in the favorite material |
|---|---|---|---|
| Awful | None, and the visitor refuses it | -15 | No |
| Poor | Market value | -5 | No |
| Normal | Market value + 150 | +5 | No |
| Good | Market value + 300 | +10 | No |
| Excellent | Market value + 500 | +15 | Yes |
| Masterwork | Market value + 750 | +20 | Yes |
| Legendary | Market value + 1,100 | +25 | Yes |

A happy visitor pays a bigger bonus on top of market value and gives more goodwill, and an unhappy one less of both.

**Why it's like this:**

- **The visitor lives with the colony.** An earlier version had them camp outside like a trader, but the point is that they're staying with you.
- **The player sees what each sculpture would earn**, and can inspect the heirloom before accepting. The gamble is whether to try again, not a guess at the price.
- **The favorite material can be hard to get, but never ruinous.** It's only needed for the best reward. Ore still hidden in a mountain counts, because the request is a hint that it's there.
- **Pay is based on market value**, so normal work or better always covers the material.
- **The sculpture's description is about the visitor**, not a random event like the game's other art.
- **Every visitor has a reason to want a sculpture**, and how they take it depends on both that and the quality. It never changes what they pay.
- **The artists hear the rest of the story**, in two parts at least a day apart. That gives studying the visitor a point, and gives the stay something to look forward to.
- **Nothing depends on hearing it**, because a fast artist can finish first.
- **Stories that the player hasn't been offered come first.**
- **The visitors are here for their ego.** None of them are sentimental, and only one is played for a laugh, because more of that would be overdone.
- **The best endings often change what the visitor wanted**, without saying so. A great sculpture makes them see themselves differently.

**The stories.** Each is why a visitor wants a sculpture:

| Story | What they say | What the artists hear | Awful | Excellent, in the favorite material |
|---|---|---|---|---|
| The rival | A rival got a sculpture for holding the gate | They both held it, but only the rival was wounded | They'd have lost twice | Putting it next to the rival's seems petty now |
| The toppled leader | Their settlement pulled down their sculpture | They decided who ate when food ran low, and people they'd fed cheered as it fell | It would have been pulled down sooner | They look sure of themselves, but weren't always right |
| The good side | They're good-looking, and want a record of it | They stay at the back in a fight, to protect their face | They ask if somebody hit it | It matters less what happens to the real one |
| The empty grave | Raiders took them, and home gave them up for dead | They escaped alone, and found a grave and their things shared out | The people who buried them treated them better | They'll have the grave filled in, and put it by their front door |
| The bad likeness | They were honored with a sculpture that looks nothing like them | They can't complain, because the sculptor was wounded in a raid, and is proud of it | They already have one like that | They'd started to think that the other one was accurate |
| The crows | They need a decoy for some angry crows | They threw a rock once, and now have to plant at night | The crows aren't blind | It's too good to leave in a field |

### The loan

A stranger borrows silver and leaves a sealed case as collateral. What they owe grows every day, but they won't say when they'll be back. Like the marshmallow experiment, it tests whether the player can wait for the best return, or gives in and opens the case.

| When | The player's choice | What happens | Silver | Case |
|---|---|---|---|---|
| The offer | Turn it down, or ignore it | The borrower leaves | Kept | None |
| The offer | Lend some | The borrower leaves the case, and the wait begins | Lent | Held |
| The wait | Open the case | The loan is settled | Lost | Opened, for what's inside |
| The wait | Lose the case, or move it away | The borrower only pays back what they borrowed | Back, with no profit | Lost |
| The buyer | Sell the case | The loan is settled | 110% to 125% back | Sold |
| The buyer | Keep the case | The wait goes on | Still lent | Held |
| An honest claimant | Hand over the case | Their faction repays the loan, and is grateful | Back, with no profit | Returned |
| An honest claimant | Refuse, or ignore them | Goodwill lost, and the borrower is caught | Lost | Kept, always with valuables |
| A lying claimant | Hand over the case | They were lying | Lost | Lost |
| A lying claimant | Refuse, or ignore them | The wait goes on | Still lent | Held |
| The second loan | Help | 75% chance that the borrower succeeds | More lent | Held |
| The second loan | Refuse, or ignore them | 50% chance that the borrower succeeds | Still lent | Held |
| The return | Take the silver, or ignore the borrower | The borrower pays, and shows what was inside if someone talks to them | 130% to 190% back | Returned |
| The return | Let it ride (up to twice) | 10% risk the first time, and 25% the second | All lent again, at a better rate | Held |
| The borrower fails | None | News arrives, and sometimes a raid | Lost | Kept |
| The borrower fails, with a feud | Watch, rescue, or loot | Two groups fight outside the colony | Lost | Lost |

Each loan has at most one complication: the buyer, a claimant, the second loan, or letting it ride. Having none is just as likely as each of those, which keeps a quiet wait suspenseful.

**The ventures** are what the borrower wants the silver for. Each one is a story that runs through the whole quest.

| Venture | Factions | Why a second loan | Why ride once | Why ride twice | Fails first | Fails after one ride | Fails after two rides | Battle |
|---|---|---|---|---|---|---|---|---|
| Cryptocurrency | Industrial and up | The computer caught fire | Everyone wants some, even mother | A second one, named after the cat | Everyone sells on the same afternoon | The same, and mother sells first | Someone asks what it's for | None |
| Treasure map | Any | The other half costs more now | The chest held another map | And that one held a third | Someone had already dug there | An empty hole, and a note: "Too slow." | It leads back to the first hole | Feud, if it fails first |
| Racing muffalo | Any | He ate a saddle | The championship | A race against a thrumbo | He ran the wrong way, very fast | He saw the crowd, and ran home | The thrumbo noticed that it was a race | None |
| Brewery | Medieval and up | The first batch exploded | A town wants it for a festival | Three more towns, and a second brewery | The brewery explodes | The whole festival is ill, and the town takes everything | Both breweries explode | None |
| Wedding | Any | So many cousins | The guests want weddings too | One huge wedding, to end a feud | A cousin insults another's hat | The two brides run off together | The feud is back on | Feud, whenever it fails |
| Ransom | Any | The raiders raised the price | To rob the raiders | To free their other prisoners | They keep the brother | They were waiting | They stay behind to hold off the raiders, and aren't seen again | Raid, if it fails, or once repaid after riding |

**Why it's like this:**

- **The player always knows the odds or the stakes.** The borrower admits the risk before every choice, including a battle.
- **The case hints at value without promising any.** The borrower only says that it means a great deal to them. It's never worth more than the loan, and opening a keepsake should sting.
- **Patient players still find out what was inside**, because the borrower opens it for them.
- **A lying claimant can be caught.** The case has a mark that the player can check against their story.
- **Letting it ride has a risk**, or it would always be the right answer. It's worth it on average.
- **Ventures only change the story, never the odds**, and nobody's remarks hint at how it will end. Most are funny and one is serious, so the player can't assume that every borrower is a fool.
- **The stories have to make sense.** A failure has to explain losing everything, and the case never holds something the venture needs. Each venture also suits the borrower's technology, for medieval playthroughs.
- **The feuding groups are made up for the fight**, like the refugees in the game's own quest. Real factions might not be enemies, and shouldn't become enemies over a loan.

**Ideas for later:** the borrower pays in goods worth more than the silver, or dies and an heir comes with part of the money. A case that needs care, such as being kept frozen, was considered and dropped.

### The sleep study

A researcher stays for three nights to write down what the colonists mumble in their sleep, and pays for each one studied. The dreams can also reveal hidden traits, which are permanent, and can be good or bad. The question is whether the silver is worth finding out, and when to stop.

Everyone they study also shares one dream, which goes on from night to night. It's only a story, and never changes what the study pays or finds.

| When | The player's choice | What happens | How it ends |
|---|---|---|---|
| The offer | Decline it, or let it expire | The researcher never comes | Nothing gained or lost |
| Each morning | None | 40 silver for each colonist who was studied that night. Their sleep was probably disturbed, which the game takes off their mood | The study goes on |
| Each morning | None | 50% chance that at least one hidden trait is revealed | The study goes on |
| Any time | End the study | The researcher goes home | The player keeps the silver, and any traits |
| The last morning | None | The researcher goes home | The player keeps the silver and any traits, and gains 10 goodwill |
| Any time | Harm the researcher | The game's usual consequences | Failure, and goodwill lost |

**Why it's like this:**

- **Something will probably turn up, but it might not.** A whole study has about a 7 in 8 chance to reveal something, in a colony of any size. More colonists means that it could be anyone, not that there's more to find.
- **Nobody has more than one hidden trait**, even over several studies. Otherwise, colonists would slowly collect them.
- **Traits are picked the way the game picks them for new people**, so they never repeat or conflict with what someone has, and traits from other mods can turn up.
- **Results come one night at a time**, so the player can stop when they've learned enough.
- **What turns up is decided when the quest is made**, so reloading a save doesn't change a night's results, as long as the same colonists are studied.
- **The mood penalty is the game's own.** A researcher walking around at night disturbs people's sleep, so another penalty would be one too many.
- **Only colonists who are studied count.** The silver, the lost sleep, and the risk all come from the same hour by the bed. The length of the night limits the pay, so there's no need for a cap.
- **The researcher is a night owl, but keeps the hours that suit the colony.** They're normally up at night, but in a colony that sleeps in the day, they sleep at another time. Otherwise, a colony of night owls would have nobody to study.
- **Children are left out.** They're still growing into their traits.
- **The researcher brings the dreams, and draws out the traits.** That's their story, and the player works it out from clues that build up: nobody at home will sleep near them, their notes are dated too early, and they know the dream a little too well. Nobody ever says it outright, because working it out is more fun than being told.
- **The shared dream ends on the last night**, so stopping early means never hearing how it ends. It never promises that something will really happen, because nothing does.
- **Dreams that the colony hasn't had come first**, so another study tells a new story.

**The shared dreams.** One is picked when the player accepts:

| Dream | First night | Second night | Last night |
|---|---|---|---|
| The extra door | Someone is knocking on a door that isn't there by day | Behind it is the same colony, reversed | They meet themselves, and agree not to ask who's the dream |
| The trial | A muffalo judge reads the charges | The witnesses are damning | Guilty, but the judge sees that they already live like muffalo |
| The ship | It has a seat for everyone | Everyone they left behind is aboard | They choose to stay |
| The potato | It grows as big as a house | They move in | They have to eat it |
| One too many | There's an extra person at dinner | Everyone can prove they belong | They send people away until one is left, who counts two |
| The sea under the floor | They hear waves | People in a boat are fishing upward | They're caught, and thrown back for being too small |
| The mountain | It gets closer each time they look | It's sleepwalking | They turn it around, and walk it home |
| The boomrat king | It takes charge | It rules well | It leaves them the crown, which ticks, and they understand its laws |

## Quests not built yet

None of these need the player to travel. Quest givers come to the colony, or something on the colony's map starts the quest. Later quests don't have to share that.

### Gambles

- **The blind auction.** A broker sells three covered crates, one at a time. The player gets a vague clue for each, and only enough time to bid or pass.
- **The investment.** An inventor asks for materials, and returns exactly a year later with a great device, a flawed one, or an apology.
- **The hungry artifact.** An odd artifact (a building, in RimWorld terms) asks for offerings. Each one brings a bigger blessing, but the requests get costlier, and stopping has a price. The player decides when to walk away.

### Race the clock

These two are close to each other. Merge them, or make them clearly different.

- **Firewalled mystery box.** There's a small chance to find one for sale from a trader. Starting to hack it begins a countdown of a couple of days. Finish in time and the colony gets the loot. Fail, and the box catches fire with the loot in it. The hacking needed should be challenging for the colony, and is calculated when the countdown starts. The loot is always randomized, but worth much more than the player paid, so the pawns' time and the drama are worth it.
- **Sealed cargo pod.** Can be placed during map generation. Hacking it open starts a timer. Several things might be in the pod. Each has a bad effect if the timer runs out first, and a good effect or reward if the hacking finishes in time.

### Careful nurturing

These overlap as well, so consider releasing them apart.

- **Foster beast.** Someone leaves a strange egg, with care instructions that are partly wrong. The player watches how it reacts to temperature and care. Cared for well, it hatches tame. Cared for poorly, it hatches maddened. Otherwise, it hatches wild.
- **The seed vault.** A botanist leaves one unknown seed that needs careful growing. It could yield a rare crop, a medicine, or something that bites. It probably needs a custom plant that hides what it is until it matures.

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
