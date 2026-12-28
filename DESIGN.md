# Design

Spoilers! This covers what Fresh Quests is for, how I decide what goes in it, and every quest I've built or might build. Update it whenever a quest is built, a new idea comes up, or my thinking changes.

## Goal

Add quest variety for both newbies and experienced players who know the existing quests by heart. Every quest should be an original concept, not a rehash of one RimWorld already has, and should still be worth playing when it comes around again.

## Principles

These apply to every quest. A quest's own section only covers what's particular to it, including any exceptions.

### Play

- **Give the player something new to do.** Each quest should ask for a kind of decision or task that RimWorld's quests rarely do, such as the gambler's choice of when to stop. A familiar theme is fine if the player's job in it is unfamiliar.
- **Give the player some control over the risk.** They should know the odds or the stakes before each choice, and always be able to say no.
- **Make it personal.** A choice about something the colony already has, or something it needs, is harder than one about a random reward.
- **Make it replayable.** The same quest will come up again, in this game or the next, so it should play out differently. Each one has several stories to tell, and varies what happens where it can. Avoid patterns that a player could learn, because knowing what's coming spoils it.
  - **A few quests only happen once a game**, because more often would spoil what makes them special. If the player turns one down, it comes back later. It should still go differently in the next game.
- **Reloading shouldn't pay.** What a quest decides by chance is settled ahead of time where possible, so loading a save doesn't change it.

### Stories

- **Every quest tells a story.** The people in it have their own reasons for being there, and the player hears more as the quest goes on. That gives them another reason to carry on.
- **Stories the player has heard least come first**, so a repeated quest has something new to say.
- **A story never changes the odds or the pay.** The player can enjoy it without having to study it, or hear all of it.
- **Keep the stories believable.** Visitors are people with hard lives, and their stories reflect that, though not all of them have to be grim. Humor is dry, and in small doses. Anything stranger needs a quest that supports it, as dreams do.

### Immersion

Nothing in a quest should pull an engrossed player out of the world they're playing in.

- **Fresh, but still RimWorld.** Quests can be funny, strange, or warm, but they belong in a harsh world, and the player can always handle them badly. Danger works best as the backdrop, not the whole point.
- **Respect the technology of the game being played.** An ultratech colony shouldn't get a quest made for a neolithic one, or the other way around. Both the colony and the visitor's faction matter. A colony's level comes from its research, not only how it started, so a tribe that learns about electricity starts to hear industrial stories. Mods that advance the colony's level, such as Tech Advancing, don't count, because they can move up long after it's learned something new. Visitors can come from a different background, as they do in the game, but what they ask for and talk about has to make sense on both sides.
  - **Prefer quests and stories that suit any level.** They need no checks, and everyone gets to see them.
  - **If a story suits any tech level, avoid modern words in it.** For example, a ship can have a window, but not a viewport.
  - **If only some of a quest's stories don't fit, leave those out.** A story can set the lowest level it suits. Enough have to be left at every level to keep the quest replayable.
  - **If the idea itself doesn't fit, don't offer the quest.**
- **Stories have to make sense however the quest goes**, whatever the player did and whoever is telling them.
- **Quest text stays in the world.** It says to have a colonist speak with someone, not what to click.

### Compatibility

- **Work with RimWorld's own design.** Reuse its systems, rules, and look wherever possible. For example, attacking a quest giver has the game's normal consequences, with no special rules of mine.
- **Expansions are optional where possible.** A quest can require an expansion or another mod if the idea needs it.
- **The mod can be removed cleanly.** A button in the mod settings clears everything of mine out of a game first. Otherwise, a visitor would stay for good, and my items would leave errors and gaps in storage. A new quest's items, jobs, and people have to be covered too.
- **Support other popular mods where applicable.** Quests should work alongside them, and make use of what they add where it fits. Using the game's own systems helps, because other mods' changes then carry over.

## Spacing

A mod full of quests shouldn't overwhelm players, on top of the game's own quests and those from other mods. These rules apply to every quest, and `SpacingRules.cs` has the numbers.

1. **Use the game's random quest pool by default.** The storyteller decides when a quest comes, and then draws one from the pool, which other mods share. So more quests in the pool means more variety, not more quests. A quest only starts another way if its story needs it, as the gambler's does.
2. **One of my quests at a time, and at least 10 days after the last one ended.** An offer that's waiting for an answer counts. If one from the pool can't run, the game draws another quest instead, so the player doesn't miss out.
3. **A quest from outside the pool waits until 3 days after any new quest**, including the game's and other mods'. That's the usual gap that most storytellers leave between random quests.
4. **My quests can weigh at most 4 in the pool, all together.** The game's own quests weigh about 7 without expansions, so mine would soon crowd them out if each weighed 1. When I reach the limit, each one has to weigh less.

- **I don't change the storyteller or other mods' quests.** Players chose those. It means that another quest can still arrive just after one of mine.
- **Players can turn off any quest in the mod settings**, and they all start on. The game draws another quest instead, as in rule 2. A quest that's already been offered or started isn't affected.
- **There's no setting for how often quests come**, because I'm not going to get into the business of modding mods.
- **The tests check rules 2 to 4**, including that every quest asks for room before it starts. Debug actions ignore the spacing, and whether a quest is turned off.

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
- **Turning the gambler down counts as hearing their tale**, but letting them leave without talking doesn't.

**The tales.** Each is why a gambler plays, and hearing more of it is one more temptation to play on. All of them suit any technology but the shell, which needs industrial or up:

| Tale | First wager | Second wager | Last wager | The player wins it all | The player loses |
|---|---|---|---|---|---|
| The night watch | Two guards used to flip for the watch | They won, and stayed in bed | Raiders killed the other guard, and they've been trying to lose ever since | They finally lose one | They win again, and hate it |
| The debt | They owe dangerous people, and one good day would clear it | They had enough once, and tried to double it | They'll stop after this one | It has to turn around, and please don't tell the trader | They forget about the debt, and look for another game |
| The land | They want to settle down and start a family | They've picked a place that's easy to defend | Somebody else might take it first | Ten more years of work | They can afford the first room, and somebody at home will be glad |
| The stake | They were a slave, and their owner bet them on a flip | Nobody told them there was a game | They earned their freedom, and were given the coin | This time, they agreed to it | They remember how quick it is |
| The shell | A mortar shell landed by their bed, and didn't go off, so they've counted their lucky breaks ever since | They're up to eleven, and think they're running up a debt | Small bets don't count | There's a limit, so they'll be careful | Another one for the list, like a bill |
| The professional | Guarding is only how they travel | The coin is fair, but most people don't know when to stop | They only bet what they can afford to lose | They planned for it | They won't tell you not to try to win it back |

**Ideas for later:** the gambler returns a year later, rich or broke depending on who won.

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

- **The player sees what each sculpture would earn**, and can inspect the heirloom before accepting. The gamble is whether to try again, not a guess at the price.
- **The favorite material can be hard to get, but never ruinous.** It's only needed for the best reward. Ore still hidden in a mountain counts, because the request is a hint that it's there.
- **Pay is based on market value**, so normal work or better always covers the material.
- **The sculpture's description is about the visitor**, not a random event like the game's other art.
- **How the visitor takes it depends on their story and the quality**, but the pay only depends on the quality, the material, and how happy they are.
- **The artists hear the rest of the story**, in two parts at least a day apart. That gives the stay something to look forward to. A fast artist can finish before hearing it all.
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
| Cryptocurrency | Industrial and up | The computer caught fire | Everyone wants some, even mother | A second one, named after a pet boomrat | Everyone sells on the same afternoon | The same, and mother sells first | Someone asks what it's for | None |
| Treasure map | Any | The other half costs more now, and somebody must have talked | The chest held another map | And that one held a third | Someone had already dug there, and they blame both crews | An empty hole, and a note: "Too slow." | It leads back to the first hole | Feud, if it fails first |
| Racing muffalo | Any | He ate a saddle, and it wasn't his fault | The championship | A race against a thrumbo | He ran the wrong way, very fast | He saw the crowd, and ran home | The thrumbo noticed that it was a race | None |
| Brewery | Any | The first batch exploded | A town wants it for a festival | Three more towns, and a second brewery | The brewery explodes | The whole festival is ill, and the town takes everything | Both breweries explode | None |
| Wedding | Any | So many cousins | The guests want weddings too | One huge wedding, to end a feud | A cousin insults another's hat | The two brides run off together | The feud is back on | Feud, whenever it fails |
| Ransom | Any | The raiders raised the price | To rob the raiders | To free their other prisoners | They keep the brother | They were waiting | They stay behind to hold off the raiders, and aren't seen again | Raid, if it fails, or once repaid after riding |

**Why it's like this:**

- **The case hints at value without promising any.** The borrower only says that it means a great deal to them. It's never worth more than the loan, and opening a keepsake should sting.
- **Patient players still find out what was inside**, because the borrower opens it for them.
- **A lying claimant can be caught.** The case has a mark that the player can check against their story.
- **Letting it ride has a risk**, or it would always be the right answer. It's worth it on average.
- **The venture decides whether failing leads to a battle**, but never how likely it is to fail. The borrower admits both risks before every choice.
- **Most ventures are funny and one is serious**, so the player can't assume that every borrower is a fool.
- **A failure has to explain losing everything**, and the case never holds something the venture needs.
- **The feuding groups are made up for the fight**, like the refugees in the game's own quest. Real factions might not be enemies, and shouldn't become enemies over a loan.

**Ideas for later:** the borrower pays in goods worth more than the silver, or dies and an heir comes with part of the money.

### The sleep study

A researcher stays for three nights to write down what the colonists mumble in their sleep, and pays for each one studied. The dreams can also reveal hidden traits, which can be good or bad, and are there for good. The question is whether to risk bad traits in the hope of good ones, and when to stop.

Everyone they study also shares one dream, which goes on from night to night.

| When | The player's choice | What happens | How it ends |
|---|---|---|---|
| The offer | Decline it, or let it expire | The researcher never comes | Nothing gained or lost |
| Each morning | None | 40 silver for each colonist who was studied that night. Their sleep was probably disturbed, which lowers their mood, as it always does in the game | The study goes on |
| Each morning | None | 50% chance that at least one hidden trait is revealed | The study goes on |
| Any time | End the study | The researcher goes home | The player keeps the silver, and any traits |
| The last morning | None | The researcher goes home | The player keeps the silver and any traits, and gains 10 goodwill |
| Any time | Harm the researcher | The game's usual consequences | Failure, and goodwill lost |

**Why it's like this:**

- **Something will probably turn up, but it might not.** A whole study has about a 7 in 8 chance to reveal something, in a colony of any size. More colonists means that it could be anyone, not that there's more to find.
- **Nobody has more than one hidden trait**, even over several studies. Otherwise, colonists would slowly collect them.
- **Traits are picked the way the game picks them for new people**, so they never repeat or conflict with what someone has, and traits from other mods can turn up.
- **Only colonists who are studied count.** The silver, the lost sleep, and the risk all come from the same hour by the bed.
- **The researcher is a night owl, but keeps the hours that suit the colony.** Otherwise, a colony that sleeps in the day would have nobody to study.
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

None of these need the player to travel, though later ones could.

### What to look for in a new idea

Building the first four quests showed what the next ones need, on top of the principles:

- **A question of its own.** The first four all turn on when to stop, or whether to wait. More of that would feel the same, however different the story is.
- **A different shape.** The sculpture and the sleep study both have a guest who stays for a few days and pays. A third shouldn't come soon.
- **Played with what RimWorld already has.** Skills, gear, animals, and stockpiles are better to build on than a kind of play from another game, or a new system of my own.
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
| The master | Who should get this passion, and is it worth the time and materials? |
| The expedition | How much good gear do I risk on a stranger? |
| The growing weapon | What am I willing to give up for it? |
| The cure | Who do I cure, and is it worth what they'd lose? |
| The prototype | Can I live with what's wrong with it? |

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
| Someone it knows is beside it when it opens | They're the first one it reaches if it's maddened, and the best person for it is the one the colony can least afford to lose |
| It's sheltered, and at the right temperature | It's probably inside the base |
| It's quiet, with nobody armed nearby | The shooters are too far away to help at first |

**Why it's like this:**

- **It began as a strange egg.** The game's eggs hatch babies, and a maddened baby isn't frightening. A casket explains why nobody knows what's inside, and why it's fully grown.
- **A casket suits any technology.** Tribes already find ancient ones in the game. Nobody has to understand it, so looking after it can't need electricity, hacking, or research.
- **The player knows which day it opens, and breaking it open early brings the beast out maddened.** Otherwise it would be one more quest about when to stop.
- **It has to react to the player**, or it would be the loan's case again. Clues build up about how heavy it is, what it eats, what it sounds like, and what calms it.
- **Learning the signs doesn't spoil it.** The animal and its needs are different each time, and knowing what it needs isn't the same as being able to provide it.
- **The player has a rough idea of the odds, but is never certain.** Even the best care leaves a small chance that it's maddened.
- **Neglect almost guarantees a maddened beast**, so that hunters get what they came for. There's no bounty, because the fight and the carcass are the reward.
- **The caretaker's Animals skill matters, but less than the care does.** Skilled caretakers do more good, and learn more from the clues, which helps hunters too. A patient novice should still beat an expert who rarely visits, or colonies without a handler would be shut out.
- **Keeping it tame is up to the player**, by the game's own rules. The offer should hint that it's a big responsibility.

**Still to decide:**

- Who leaves a casket like this, why with this colony, and the other stories it can tell.
- How to choose a beast that's dangerous enough for a colony that's had days to prepare, but doesn't wipe out a small one. It could come out groggy, as people do from cryptosleep.
- How to stop one plan from always being the best, such as walling it in with one brave colonist. Different needs might be enough: one beast wants open sky, and another can't stand to be shut in.
- Whether the game's caskets can hold an animal, and how their art looks when it's big enough for an elephant.

### The master

A renowned smith, surgeon, or fighter is looking for someone worth teaching. The player picks a student, and the master sets a few trials for them, in the kind of work the colony already does: a difficult operation, a well-made coat, a dangerous hunt. A student who passes gains a passion for that skill, for good.

| The student | Why pick them | Why not |
|---|---|---|
| The colony's expert | They'll probably pass | They may already have the passion, and have less left to learn |
| A promising beginner | They'd gain the most from it | They could fail, and waste what the trials cost |

**Why it's like this:**

- **The reward is about one of the colony's own people**, not an item. Adults don't normally gain passions in RimWorld, so the player will notice it for years.
- **Every trial costs something real**, such as good materials, or days away from other work. If they were free, there'd be no reason to turn the master down.
- **It's replayable by nature, and suits any technology.** Each of RimWorld's 12 skills could have its own master, trials, and story, and every colony uses them.

**Still to decide:**

- How often it can come. Too often, and passions stop being rare. One for each colonist, or one for each skill, might be enough of a limit.
- What the trials are for each skill, what they cost, and how long they take. Skills that don't use materials, such as Social, need another kind of price.
- How to keep a trial from depending on luck, such as waiting for somebody to need an operation.
- What happens if the student fails or dies, and what one who already has some passion gains.
- Whether the master stays as a guest, or sets the trials, leaves, and comes back to judge.
- Whether it works with mods that change how passions work.

### The expedition

An adventurer is heading somewhere deadly, and needs equipment. The player decides what to give them from the colony's own stock: weapons, armor, clothes, medicine, and food. Better preparation means better odds, and they share what they find.

| The colony | What the quest is to them |
|---|---|
| Has gear piled up, waiting for a trader who'll buy it | An easy way to put it to use |
| Has good crafters, and materials to spare | A chance to make the right things |
| Has neither | A challenge, or an offer to turn down |

1. **The offer.** They say where they're going and what the dangers are. It stays open for a few days, so a careful player gets a head start.
2. **The preparation.** They come back in six days to collect the gear, or sooner if it's ready.
3. **The journey.** The adventurer is gone for a while, and the player waits for news.
4. **The return.** They come back with a share of what they found, or they don't come back.

**Why it's like this:**

- **Six days is enough for one person's gear, but not for a whole party's.** A decent set takes one crafter two or three working days.
- **The gear has to suit the trip**, such as a parka for the ice, or medicine for a town with a plague. Otherwise, giving them the most expensive things would always be right.
- **What the player gives changes the odds, and they can see how.** That's the difference from the loan, where the silver is out of their hands once it's lent.

**Still to decide:**

- Who the adventurers are, where they go, and what they tell the player afterward.
- What they bring back, and whether the gear comes back with them.
- How long they're gone.
- How much each kind of gear helps, and what worn-out or tainted clothes are worth.

### The growing weapon

Early in each technology era, someone offers to make the colony a remarkable weapon in return for what it's willing to give up. The first visit makes the weapon, and each later one remakes it for the new era. There's only ever one of these weapons, and only one colonist can use it.

| Visit | What the player chooses | What they get |
|---|---|---|
| The first | A weapon to give up, which decides what kind this one will be, what to offer with it, and who it's for | The weapon |
| One in each later era | What to give up this time, and whether to change the kind of weapon and who it's for | The old weapon is turned in, and comes back as one that suits the new era |

| What they offer | Quality |
|---|---|
| Ordinary things, which any colony can find | Excellent |
| A generous amount, such as fine weapons or precious metals | Masterwork |
| Something hard to get, such as an elephant's tusk | Legendary |

**Why it's like this:**

- **The weapon is earned.** The player sees what each offering would do before deciding, and nothing is left to chance. A powerful weapon that just turned up would feel like luck.
- **Each era asks for one or two special things**, which give the player something to go after. They're never required, because not every colony can find an elephant. What counts is how hard something is to get, not its price.
- **It has a name and a history.** Its description mentions what went into it.
- **It comes with the era, not from the pool**, while it's still a big improvement on what the colony is using. A tribe with a legendary bow in its first year has something special, even though a great crafter could make one eventually.
- **It improves by being remade, not by being used.** A bow would be outclassed once everyone has rifles, however good it became. Improving through use would also depend on when fights happen.
- **Each visit is a complete quest, and happens once a game.** Nothing stays open between eras, and stopping after any visit still leaves the colony with a good weapon.
- **It can start in any era**, but it's at its best for a colony that starts low. A tribe could get four visits, from neolithic to spacer. One that starts at industrial could get two. Eras that other mods add don't count.
- **It only uses what the base game has**: quality, materials, names, and weapons that are locked to one person. Special traits were considered, but adding them to the base game is too big a job for one quest, and Royalty's and Odyssey's only cover some weapons.

**Still to decide:**

- Who visits, why they do this, and whether it's the same person each time. Eras can be many years apart.
- Why it only works for one colonist, in a way that suits a tribe. The game's own locked weapons use technology.
- What the special offerings are in each era, and how to make sure that the colony has some way to get them.
- What counts as generous for a poor colony and a rich one, and whether the old weapon counts toward the new one.
- What happens if the weapon is lost or destroyed, or its owner dies.
- Whether the visitor says what they'd like to see next time, to give the player a goal without keeping a quest open.

### The cure

Someone offers to rid one colonist of a bad trait, for good. In return, that colonist loses levels in their best skill. It's a miracle, but one that suits the era, such as a healer's ritual for a tribe, or an operation on the brain for a colony that would believe in one.

**Why it's like this:**

- **It happens once a game.** RimWorld is about playing around people's problems, and even a few cures would take that away. Having only one also makes it matter who gets it.
- **The colonist pays for it, not the stockpile.** The choice is between a brilliant surgeon who sets fires, and a calm one who isn't as good.
- **The player knows the price first, and the cure always works.** The choice is hard enough without a gamble.
- **It's the opposite of the master**, who gives a colonist something for good. The two shouldn't come close together.

**Still to decide:**

- Who offers it in each era, and why. It's one big decision, so the story needs a way to unfold around it.
- Which traits count as bad, including ones from other mods, and how many levels each costs.
- How to stop it from being cheap for someone whose best skill hardly matters to the colony.
- When it comes. The colony needs somebody worth curing, and time to have learned to live with them.

### The prototype

A surgeon offers a colonist a free artificial body part that's never been tested on a person. It works very well, but it has a side effect that only shows itself after some days.

| Part | The good | The bad |
|---|---|---|
| An arm | Works tirelessly | They're always hungry |
| A leg | Very fast | Aches badly in the cold |
| An eye | Sees perfectly in the dark | Can't stand daylight |

**Why it's like this:**

- **Most side effects are good and bad at once.** A few are only good or only bad, so the player can never be sure.
- **The surgeon doesn't come back to fix it.** If the player can't live with it, they can cut it off, and make do with a stump or whatever else they can get. That's very RimWorld.
- **That's also what sets it apart from the sleep study**, whose traits are there for good. Here, the player finds out first, and then decides.
- **It's tempting for a colony with somebody who's lost a limb**, and a harder choice for one that would have to replace a healthy one.
- **The quest is over once the part is in**, so it doesn't hold up my other quests while the side effect waits to show itself.

**Still to decide:**

- Who the surgeon is, why they need a volunteer, and how the player hears the rest of the story once they've gone.
- Whether a low-tech colony gets a version of its own, or isn't offered it.
- What the parts and side effects are, and how much the player is told before accepting.

### Ideas that need more thought

- **The wounded.** A battle nearby leaves more wounded than anyone can handle. The player says how many they'll take, and is paid for each one who lives. It's dramatic, and uses what RimWorld already does well, but the Hospital mod already brings in paying patients, sometimes many at once. It needs something more of its own.
- **The contest.** A traveling champion challenges the colony's best shooter or drinker. As it is, the player only has to send their best colonist. It needs a real choice, such as whether to beat a champion who has a lot to lose.
- **The thief.** One of several guests is a thief, and the player has clues and one accusation. Nothing else plays like it, but it's a lot of work. The clues have to be different each time, and reloading would let the player accuse someone else.

A suggested first release is seven quests: the four that are built, the foster beast, the master, and the expedition.

## Quests I don't plan to build

These are here so that I remember why. An idea can come back if something solves its problem.

| Idea | What it was | Why not |
|---|---|---|
| The dilemma | Two visitors claim the same thing, and the player decides who gets it | There's no right answer, and no way to know if you chose well, so it's hard to make it fun. It would also depend on studying the stories |
| Restraint | A monk pays if nobody in the colony kills anything for 10 days | The game is built around killing, so a raid or an unlucky shot could decide it instead of the player |
| Neutral ground | Two groups with bad blood meet at the colony for an evening, and the player keeps both sides happy | It's only a twist on quests that RimWorld already has, such as peace talks. It would also be a lot of work, and could easily feel like a checklist |
| The grudge | A raider who once fled comes back to settle things | Other mods already have enemies who remember the colony |
| The prospectors | A crew pays to dig on the colony's land, and the player chooses where | It isn't exciting enough for how hard it would be to build |
| The search party, the cave-in, the promise, the checkpoint, and the stall | Hide someone from searchers, dig toward a trapped miner, promise an amount of goods, judge travelers, or run a shop | They're new, but stray too far from how RimWorld plays |
| The blind auction | A broker sells three covered crates, with a vague clue for each | It's the loan's sealed case three times, with less of a story |
| The investment | An inventor takes materials, and returns a year later with a great device, a flawed one, or an apology | It's a slower loan with no choices along the way, and it would keep my other quests away for a year |
| The hungry artifact | An artifact asks for costlier and costlier offerings, for bigger blessings | It's one more quest about when to stop, with no person in it, and it probably needs its own art |
| The firewalled mystery box, and the sealed cargo pod | Hack something open before the time runs out, or lose what's inside | They don't suit a low-tech colony, and the player mostly waits. Matching the difficulty to the colony also makes a good hacker pointless |
| The seed vault | A botanist leaves an unknown seed that needs careful growing | It's a slower foster beast, and needs a custom plant |
| A noble's commission | A noble orders a coat or a feast, and pays by its quality | It's the sculpture again, with a coat or a meal |

## Story chains

A side story told over several quests, about five to start with. The growing weapon is close to one, but each of its visits stands alone.

- **The player chooses to follow it.** Each step can be accepted, dismissed, or ignored, like any other quest.
- **It starts once a game.** The opening can be found in several ways, but stops appearing after it's been found.
- **Each step says what to do next**, and plays differently from the ones before it.
- **Each step is worth doing by itself**, so stopping early doesn't feel like a loss.
- **It has to be worth following to the end**, with everything else that's going on in the colony. The final reward is impressive, such as a legendary weapon, or a technology that's still far out of reach. A colony that already has everything needs a different one.
- **It needs its own spacing.** With 10 days between my quests, five steps would take at least 40 days, and keep my other quests away.

## Supporting other mods' quests

Other modders could build on this mod. I'm not sure that it's worth doing.

| Idea | What other mods could add | What it would take |
|---|---|---|
| Story packs | More stories for my quests, such as another gambler's tale | Little. Stories are defs, so XML alone should be enough. It needs a guide, and an example to prove it |
| Shared spacing and settings | Their own quests, which follow my spacing and appear in my mod settings | Some. Both only recognize my own quests |
| A quest framework | Their own quests, built from my visitors, conversations, and stories told in parts | A lot. RimWorld already has a quest system that modders know, so mine would have to be clearly better at something |

- **More quests make each one rarer.** That's my main doubt. They'd share the same random pool, and if they shared my spacing too, only one of all of them could run at a time. The more that people added, the less often anyone would see a particular quest, including mine.
- **Story packs don't have that problem.** They make the same quests more replayable, though each story comes up less often.
- **Anything that other mods use is a promise.** Changing it later could break them. Even a fourth night in the sleep study would break every dream that has three.
- **A framework needs more quests behind it first.** The ones I've built are too few, and too alike, to show what others would need. Code that my own quests share is worth having either way.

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
