# Design

Spoilers! This covers what Fresh Quests is for, how I decide what goes in it, and every quest I've built or might build. Update it whenever a quest is built, a new idea comes up, or my thinking changes.

## Goal

Add quest variety for both newbies and experienced players who know the existing quests by heart. Every quest should be an original concept, not a rehash of one RimWorld already has, and should still be worth playing when it comes around again.

## Principles

These apply to every quest. A quest's own section only covers what's particular to it, including any exceptions.

### Play

- **Give the player something new to do.** Each quest should ask for a kind of decision or task that RimWorld's quests rarely do, such as the gambler's choice of when to stop. A familiar theme is fine if the player's job in it is unfamiliar.
- **Give the player some control over the risk.** They should know the odds or the stakes before each choice, and decide for themselves when to stop, or whether to accept the quest at all.
- **Make it personal.** A choice about something the colony already has, or something it needs, is harder than one about a random reward.
- **Make it replayable.** The same quest will come up again, in this game or the next, so it should play out differently. Each one has several stories to tell, and varies what happens where it can. Avoid patterns that a player could learn, because knowing what's coming spoils it.
- **Reloading shouldn't pay.** What a quest decides by chance is settled ahead of time where possible, so loading a save doesn't change it.

### Stories

- **Every quest tells a story.** The people in it have their own reasons for being there, and the player hears more as the quest goes on. That gives them another reason to carry on.
- **Stories the player has heard least come first**, so a repeated quest has something new to say.
- **A story never changes the odds or the pay, and doesn't rely on players needing to pay careful attention.** The player can enjoy it without having to study it, and nothing depends on hearing all of it.
- **Keep the stories believable.** Visitors are people with hard lives, and their stories reflect that, though not all of them have to be grim. Humor is dry, and in small doses. Anything stranger needs a quest that supports it, as dreams do.

### Immersion

Nothing in a quest should pull an engrossed player out of the world they're playing in.

- **Fresh, but still RimWorld.** Quests can be funny, strange, or warm, but they belong in a harsh world, and the player can always handle them badly. Danger works best as the backdrop, not the whole point.
- **Respect the technology of the game being played.** An ultratech colony shouldn't get a quest made for a neolithic one, or the other way around. Both the colony and the visitor's faction matter. A colony's level comes from its research, not only how it started, so a tribe that learns about electricity starts to hear industrial stories. Visitors can come from a different background, as they do in the game, but what they ask for and talk about has to make sense on both sides.
  - **Prefer quests and stories that suit any level.** They need no checks, and everyone gets to see them.
  - **If only some of a quest's stories don't fit, leave those out.** A story can set the lowest level it suits. Enough have to be left at every level to keep the quest replayable.
  - **If the idea itself doesn't fit, don't offer the quest.**
- **Stories have to make sense however the quest goes**, whatever the player did and whoever is telling them.
- **Quest text stays in the world.** It says to have a colonist speak with someone, not what to click.

### Compatibility

- **Work with RimWorld's own design.** Reuse its systems, rules, and look wherever possible. For example, attacking a quest giver has the game's normal consequences, with no special rules of mine.
- **Expansions are optional where possible.** A quest can require an expansion or another mod if the idea needs it.
- **Support other popular mods where applicable.** Players use a lot of mods together, so quests should work alongside them, and make use of what they add where it fits. Using the game's own systems helps, because other mods' changes then carry over.

## Spacing

A mod full of quests shouldn't overwhelm players, on top of the game's own quests and those from other mods. These rules apply to every quest, and `SpacingRules.cs` has the numbers.

1. **Use the game's random quest pool by default.** The storyteller decides when a quest comes, and then draws one from the pool, which other mods share. So more quests in the pool means more variety, not more quests. A quest only starts another way if its story needs it, such as the gambler, who comes with a caravan.
2. **One of my quests at a time, and at least 10 days after the last one ended.** An offer that's waiting for an answer counts. If one from the pool can't run, the game draws another quest instead, so the player doesn't miss out.
3. **A quest from outside the pool waits until 3 days after any new quest**, including the game's and other mods'. That's the usual gap that most storytellers leave between random quests.
4. **My quests can weigh at most 4 in the pool, all together.** The game's own quests weigh about 7 without expansions, so mine would soon crowd them out if each weighed 1. When I reach the limit, each one has to weigh less.

- **I don't change the storyteller or other mods' quests.** Players chose those. It means that another quest can still arrive just after one of mine.
- **There's no setting for how often quests come.** I'm not going to get into the business of modding mods.
- **The tests check rules 2 to 4**, including that every quest asks for room before it starts. Debug actions ignore the spacing.

## Built quests

Each quest has its pitch, a table of its paths, the reasons behind it that aren't already in the principles, and its stories. Leave out how it works and any numbers that aren't in a table, because the code has those. Update the tables whenever a quest changes.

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
- **No kind of item is favored.** Early versions kept betting the goats.
- **The coin is flipped when the player calls it**, so a reload can change how it lands. Losing again after calling the other side would look like cheating. The offered stakes still don't change.
- **The quest itself says that the coin is fair.** Losing something valuable makes anyone suspicious, and the gambler's own word isn't enough.
- **It isn't called "double or nothing"**, because the prize isn't a copy and winnings are never at risk.
- **The tale is told a part at a time, between the wagers.** Hearing more of it is one more temptation to play on.
- **Turning the gambler down counts as hearing their tale**, but letting them leave without talking doesn't.
- **The gambler could be anyone on this world.** One is an addict who never admits it, and one is a professional who knows exactly what they're doing.

**The tales.** Each is why a gambler plays. All of them suit any technology but the shell, which needs industrial or up:

| Tale | First wager | Second wager | Last wager | The player wins it all | The player loses |
|---|---|---|---|---|---|
| The night watch | Two guards used to flip for the watch | They won, and stayed in bed | Raiders killed the other guard, and they've been trying to lose ever since | They finally lose one | They win again, and hate it |
| The debt | They owe dangerous people, and one good day would clear it | They had enough once, and tried to double it | They'll stop after this one | It has to turn around, and please don't tell the trader | They forget about the debt, and look for another game |
| The land | They want to settle down and start a family | They've picked a place that's easy to defend | Somebody else might take it first | Ten more years of work | They can afford the first room, and somebody at home will be glad |
| The stake | They were a slave, and their owner bet them on a flip | Nobody told them there was a game | They earned their freedom, and were given the coin | This time, they agreed to it | They remember how quick it is |
| The shell | A mortar shell landed by their bed, and didn't go off | They wonder if that used up their luck | Small bets can't tell them | There's a limit, so they'll be careful | There's some left, which worries them |
| The professional | Guarding is only how they travel | The coin is fair, but most people don't know when to stop | They only bet what they can afford to lose | They planned for it | They won't tell you not to try to win it back |

**Ideas for later:** the gambler returns a year later, rich or broke depending on who won. It's a second chapter of their tale, not a quest of its own.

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
- **How the visitor takes it depends on their story and the quality**, but the pay only depends on the quality, the material, and how happy they are.
- **The artists hear the rest of the story**, in two parts at least a day apart. That gives studying the visitor a point, and gives the stay something to look forward to. A fast artist can finish before hearing it all.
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

| Venture | Technology | Why a second loan | Why ride once | Why ride twice | Fails first | Fails after one ride | Fails after two rides | Battle |
|---|---|---|---|---|---|---|---|---|
| Cryptocurrency | Industrial and up | The computer caught fire | Everyone wants some, even mother | A second one, named after the cat | Everyone sells on the same afternoon | The same, and mother sells first | Someone asks what it's for | None |
| Treasure map | Any | The other half costs more now | The chest held another map | And that one held a third | Someone had already dug there | An empty hole, and a note: "Too slow." | It leads back to the first hole | Feud, if it fails first |
| Racing muffalo | Any | He ate a saddle | The championship | A race against a thrumbo | He ran the wrong way, very fast | He saw the crowd, and ran home | The thrumbo noticed that it was a race | None |
| Brewery | Any | The first batch exploded | A town wants it for a festival | Three more towns, and a second brewery | The brewery explodes | The whole festival is ill, and the town takes everything | Both breweries explode | None |
| Wedding | Any | So many cousins | The guests want weddings too | One huge wedding, to end a feud | A cousin insults another's hat | The two brides run off together | The feud is back on | Feud, whenever it fails |
| Ransom | Any | The raiders raised the price | To rob the raiders | To free their other prisoners | They keep the brother | They were waiting | They stay behind to hold off the raiders, and aren't seen again | Raid, if it fails, or once repaid after riding |

**Why it's like this:**

- **The borrower admits the risk before every choice**, including the risk of a battle.
- **The case hints at value without promising any.** The borrower only says that it means a great deal to them. It's never worth more than the loan, and opening a keepsake should sting.
- **Patient players still find out what was inside**, because the borrower opens it for them.
- **A lying claimant can be caught.** The case has a mark that the player can check against their story.
- **Letting it ride has a risk**, or it would always be the right answer. It's worth it on average.
- **The venture decides whether failing leads to a battle**, but never how likely it is to fail.
- **Most ventures are funny and one is serious**, so the player can't assume that every borrower is a fool.
- **A failure has to explain losing everything**, and the case never holds something the venture needs.
- **The feuding groups are made up for the fight**, like the refugees in the game's own quest. Real factions might not be enemies, and shouldn't become enemies over a loan.

**Ideas for later:** the borrower pays in goods worth more than the silver, or dies and an heir comes with part of the money. A case that needs care, such as being kept frozen, was considered and dropped.

### The sleep study

A researcher stays for three nights to write down what the colonists mumble in their sleep, and pays for each one studied. The dreams can also reveal hidden traits, which are permanent, and can be good or bad. The question is whether to risk bad traits in the hope of good ones, and when to stop.

Everyone they study also shares one dream, which goes on from night to night.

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
- **The mood penalty is the game's own.** A researcher walking around at night disturbs people's sleep, so another penalty would be one too many.
- **Only colonists who are studied count.** The silver, the lost sleep, and the risk all come from the same hour by the bed. The length of the night limits the pay, so there's no need for a cap.
- **The researcher is a night owl, but keeps the hours that suit the colony.** They're normally up at night, but in a colony that sleeps in the day, they sleep at another time. Otherwise, a colony of night owls would have nobody to study.
- **Children are left out.** They're still growing into their traits.
- **The researcher brings the dreams, and draws out the traits.** That's their story, and the player works it out from clues that build up: nobody at home will sleep near them, their notes are dated too early, and they know the dream a little too well. Nobody ever says it outright, because working it out is more fun than being told.
- **The shared dream ends on the last night**, so stopping early means never hearing how it ends. It never promises that something will really happen, because nothing does.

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
| The play | They're on a stage, and nobody knows the lines | They do their chores, and the audience gasps | The curtain falls, but the clapping goes on |
| The slow chase | Something chases them, very slowly | Both sides stop for lunch | It runs straight past them, away from something else |
| Quiet days | An ordinary day, and nothing happens | Another one, and somebody checks the walls twice | They can't stand it, and somebody sets fire to a wall |

## Quests not built yet

None of these need the player to travel. Quest givers come to the colony, or something on the colony's map starts the quest. Later quests don't have to share that.

### What to look for in a new idea

Building the first four quests showed what the next ones need, on top of the principles:

- **A question of its own.** The first four all turn on when to stop, or whether to wait. More of that would feel the same, however different the story is.
- **A different shape.** The sculpture and the sleep study both have a guest who stays for a few days and pays. A third shouldn't come soon.
- **Feedback.** The player should be able to see how their choices are turning out, and why.
- **No long waits.** Only one of my quests runs at a time, so a long one keeps the others away.
- **Little or no new art.** The game's own has been enough so far.

| Quest | The question it asks |
|---|---|
| The gambler | Do I bet again? |
| The sculpture | Is this one good enough? |
| The loan | Can I leave it alone? |
| The sleep study | Do I risk bad traits in the hope of good ones? |
| The foster beast | What do I want to come out of there? |
| Neutral ground | How do I keep both sides happy? |

### The foster beast

Someone leaves an ancient cryptosleep casket that's slowly failing. There's a large animal inside, but nobody knows what kind. In a few days it will come out fully grown, and tame, wild, or maddened. The player can care for it, prepare to fight it, or do some of each.

| What the player wants | What they do | What they hope for |
|---|---|---|
| A rare animal | Care for it, and keep someone it knows beside it when it opens | It comes out tame, and might bond with its caretaker |
| A challenging hunt | Leave it alone, and prepare a place to fight it | It comes out maddened, but on the colony's terms. They get the meat, the leather, and perhaps tusks |
| To see what happens | Some of each | Anything. A wild one can be hunted, tamed, or left to wander off |

**Care and safety pull against each other**, so the player can't have all of both:

| What makes it tamer | What it costs in safety |
|---|---|
| Someone it knows is beside it when it opens | They're the first one it reaches if it's maddened |
| It's sheltered, and at the right temperature | It's probably inside the base |
| It's quiet, with nobody armed nearby | The shooters are too far away to help at first |

**Why it's like this:**

- **It began as a strange egg.** The game's eggs hatch babies, and a maddened baby isn't frightening. A casket explains why nobody knows what's inside, and why it's fully grown.
- **A casket suits any technology.** Tribes already find ancient ones in the game. Nobody has to understand it, including whoever leaves it, so looking after it can't need electricity, hacking, or research.
- **The player knows which day it opens, and can't open it early in safety.** Otherwise it would be one more quest about when to stop. Breaking it open brings the beast out maddened. The time to say no is at the offer.
- **It has to react to the player**, or it would be the loan's case again. Clues build up about how heavy it is, what it eats, what it sounds like, and what calms it.
- **Learning the signs doesn't spoil it.** The animal and what it needs are different each time, and knowing what it needs isn't the same as being able to provide it.
- **The player has a rough idea of the odds, but is never certain.** Even the best care leaves a small chance that it's maddened.
- **Neglect almost guarantees a maddened beast**, so that hunters get what they came for. There's no bounty, because the fight and the carcass are the reward.
- **The caretaker's Animals skill matters, but less than the care does.** The game uses it for taming, so players will expect it to help. Skilled caretakers do more good, and learn more from the clues, which helps hunters too. A patient novice should still beat an expert who rarely visits, or colonies without a handler would be shut out.
- **The best person to stand beside it is the one the colony can least afford to lose.**
- **Keeping it tame is up to the player**, by the game's own rules. The offer should hint that it's a big responsibility.

**Still to decide:**

- Who leaves a casket like this, why with this colony, and the other stories it can tell.
- How to choose a beast that's dangerous enough for a colony that's had days to prepare, but doesn't wipe out a small one. It could come out groggy, as people do from cryptosleep.
- How to stop one plan from always being the best, such as walling it in with one brave colonist. Different needs might be enough: one beast wants open sky, and another can't stand to be shut in.
- Whether the game's caskets can hold an animal, and how their art looks when it's big enough for an elephant.

### Neutral ground

Two groups with bad blood between them need somewhere neutral to meet for an evening, such as for a truce or a funeral. The player hosts it, and has to keep both sides happy.

It turns the game's peace talks around. There, the player sends their best talker away, and one roll settles it. Here, both sides come to the colony, and the player's preparation settles it. Biotech's sanguophages also meet at the colony, but the player only provides the place, and might have to defend it.

1. **The requests.** Each side sends someone ahead. Some of what they ask for is easy, and some of it conflicts. For example, one side wants weapons left outside, and the other won't come unarmed.
2. **The preparation.** The player has a few days to get the room, the food, and the seating ready.
3. **The evening.** Problems come up that depend on what was prepared, and the player sends colonists to smooth them over.
4. **The result.** How well it went, for both sides, decides the reward.

**Why it's like this:**

- **The conflicting requests are the heart of it.** Without them, it's a checklist. About three is enough.
- **Hosting is the challenge.** If it goes badly, that should come from how it was hosted, not from a raid.
- **The player can see how both sides feel all evening**, and why.
- **The game already measures rooms and meals**, so the quest can use its rules for what's impressive.
- **It isn't a wedding**, because the loan already has one that ends a feud.

**Still to decide:**

- Who the two sides are. Two families from the same real faction would let the evening affect goodwill, without turning factions against each other.
- What the conflicting requests are, and enough of them to keep it replayable.
- What each side's story is.

### Ideas that need more thought

- **The contest.** A traveling champion challenges the colony's best shooter or drinker. As it is, the player only has to send their best colonist. It needs a real choice, such as whether to beat a champion who has a lot to lose.
- **The thief.** One of several guests is a thief, and the player has clues and one accusation. Nothing else plays like it, but it's a lot of work. The clues have to be different each time, and reloading would let the player accuse someone else.

A suggested first release is six quests: the four that are built, the foster beast, and neutral ground.

## Quests I don't plan to build

These are here so that I remember why. An idea can come back if something solves its problem.

| Idea | What it was | Why not |
|---|---|---|
| The dilemma | Two visitors claim the same thing, and the player decides who gets it | There's no right answer, and no way to know if you chose well, so it's hard to make it fun. It would also depend on studying the stories |
| Restraint | A monk pays if nobody in the colony kills anything for 10 days | The game is built around killing, so a raid or an unlucky shot could decide it instead of the player |
| The blind auction | A broker sells three covered crates, with a vague clue for each | It's the loan's sealed case three times, with less of a story |
| The investment | An inventor takes materials, and returns a year later with a great device, a flawed one, or an apology | It's a slower loan with no choices along the way, and it would keep my other quests away for a year |
| The hungry artifact | An artifact asks for costlier and costlier offerings, for bigger blessings | It's one more quest about when to stop, with no person in it, and it probably needs its own art |
| The firewalled mystery box, and the sealed cargo pod | Hack something open before the time runs out, or lose what's inside | They don't suit a low-tech colony. The player mostly waits once it starts, and matching the difficulty to the colony makes a good hacker pointless. Ideology and Odyssey already have hacking |
| The seed vault | A botanist leaves an unknown seed that needs careful growing | It's a slower foster beast, and needs a custom plant |
| A noble's commission | A noble orders a coat or a feast, and pays by its quality | The coat is the sculpture again, and the feast is part of neutral ground |

## Story chains

A side story told over several quests, about five to start with. None are planned yet.

- **The player chooses to follow it.** Each step can be accepted, dismissed, or ignored, like any other quest.
- **It starts once per game.** The opening can be found in several ways, but stops appearing after it's been found.
- **Each step says what to do next**, and plays differently from the ones before it.
- **Each step is worth doing by itself**, so stopping early doesn't feel like a loss.
- **The final reward is impressive.** For example, a masterwork, legendary, or unique weapon, or a technology that's still far out of the colony's reach. A colony that already has everything needs a different one.
- **It needs its own spacing.** With 10 days between my quests, five steps would take at least 40 days, and keep my other quests away.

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
