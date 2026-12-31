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

A mod full of quests shouldn't overwhelm players, on top of the game's own quests and those from other mods. These rules apply to every quest, and `SpacingRules.cs` and `BalanceRules.cs` have the numbers.

1. **Use the game's random quest pool by default.** The storyteller decides when a quest comes, and then draws one from the pool, which other mods share. So more quests in the pool means more variety, not more quests. A quest only starts another way if its story needs it, as the gambler's does.
2. **One of my quests at a time, and at least 10 days after the last one ended.** An offer that's waiting for an answer counts. If one from the pool can't run, the game draws another quest instead, so the player doesn't miss out.
3. **A quest from outside the pool waits until a day after any new quest**, including the game's and other mods'. Some storytellers send a quest every two or three days, so a longer wait would hardly ever be over.
4. **Each of my quests is as likely as the likeliest quest that isn't mine**, out of the ones that could come at the time, and no likelier. For example, if that's a trade request, then the loan is exactly as likely as a trade request. When the likeliest one changes, mine change with it. That's about what they'd get without expansions if each weighed 1, but a fixed weight would mean something different in every game: with several expansions, the other quests can weigh six times as much, and mine would hardly ever come. A share of the pool wouldn't be fair either, because if only one of mine could come, it would get the whole share. A quest that should be rarer can weigh less than 1 in its def.

- **The balance is worked out as the game goes on**, because it changes as quests unlock, come up, or can't run. Only the weights of my own quests change. Checking which quests can run is slow, so it happens during loading. After that, only the quick ones are checked again, one or two at a time, away from when the storyteller picks a quest.
- **Quests that add colonists don't count toward the balance**, because the game draws those separately.
- **Royalty's rule about favor doesn't hold my quests back.** When no quest has offered royal favor for a while, the game takes up to 99% off the ones that can't. That would keep mine away for long stretches, so the balance removes that factor from my quests, giving them a fair shot.
- **I don't change the storyteller or other mods' quests.** Players chose those. It means that another quest can still arrive just after one of mine.
- **Players can turn off any quest in the mod settings**, and they all start on. The game draws another quest instead, as in rule 2. A quest that's already been offered or started isn't affected.
- **Players can make my quests more or less likely**, with one slider in the mod settings. It changes the odds that one of mine is drawn instead of another quest, and the chance that a caravan brings a gambler. What comes, and when, is still up to the storyteller and luck, and the spacing stays the same. There's no setting for anyone else's quests, because I'm not going to get into the business of modding mods.
- **The tests check the numbers in rules 2 to 4**, and that every quest asks for room before it starts. Debug actions ignore the spacing, and whether a quest is turned off.

## Built quests

Each quest has its pitch, a table of its paths, and the reasons behind it that aren't already in the principles. How it works is in the code, and its stories are in the defs. Update the tables whenever a quest changes.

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

- **It only comes to a colony with somebody assigned to art.** Being able to do it isn't enough, because almost anyone can.
- **The player sees what each sculpture would earn**, and can inspect the heirloom before accepting. The gamble is whether to try again, not a guess at the price.
- **The favorite material can be hard to get, but never ruinous.** It's only needed for the best reward. Ore still hidden in a mountain counts, because the request is a hint that it's there.
- **Pay is based on market value**, so normal work or better always covers the material.
- **The sculpture's description is about the visitor**, not a random event like the game's other art.
- **How the visitor takes it depends on their story and the quality**, but the pay only depends on the quality, the material, and how happy they are.
- **The artists hear the rest of the story**, in two parts at least a day apart. That gives the stay something to look forward to. A fast artist can finish before hearing it all.
- **The visitors are here for their ego.** None of them are sentimental, and only one is played for a laugh, because more of that would be overdone.
- **The best endings often change what the visitor wanted**, without saying so. A great sculpture makes them see themselves differently.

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
| The return | Take the silver, or ignore the borrower | The borrower pays | 130% to 190% back | Returned |
| The return | Let it ride (up to twice) | 10% risk the first time, and 25% the second | All lent again, at a better rate | Held |
| The borrower fails | None | News arrives, and sometimes a raid | Lost | Kept |
| The borrower fails, with a feud | Watch, rescue, or loot | Two groups fight outside the colony | Lost | Lost |
| The borrower fails, with rival raids | Fight both, or let them wear each other down | Two groups attack the colony from different sides, and fight each other too | Lost | Kept, if the colony can hold it |

Each loan has at most one complication: the buyer, a claimant, the second loan, or letting it ride. Having none is just as likely as each of those, which keeps a quiet wait suspenseful.

The venture is what the borrower wants the silver for, and its story runs through the whole quest.

**Why it's like this:**

- **The case hints at value without promising any.** The borrower only says that it means a great deal to them. Half of the time it's something valuable, though never worth more than the loan, and otherwise it's close to worthless.
- **Players who get paid back never find out what was inside.** The only way to know while they wait is to open the case, and give up the possible return on investment.
- **A lying claimant can be caught.** The case has a mark that the player can check against their story.
- **Letting it ride has a risk**, or it would always be the right answer. It's worth it on average.
- **The venture decides whether failing leads to a battle**, but never how likely it is to fail. The borrower admits both risks before every choice.
- **Some ventures are funny and others are serious**, so the player can't assume that every borrower is a fool.
- **A failure has to explain losing everything**.
- **Only the treasure map ends in rival raids.** Its borrower promises the case to two armed crews while the player still has it, so they come for the player as well. The wedding's families only hate each other, so their feud leaves the colony alone.
- **Each rival raid is three-quarters as strong as a usual raid.** Together they're stronger than one, but they also fight each other.
- **The rival groups are made up for the fight**, like the refugees in the game's own quest. Real factions might not be enemies, and shouldn't become enemies over a loan.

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

## Quests not built yet

None of these need the player to travel, though later ones could.

### What to look for in a new idea

- **A question of its own.** The built quests all turn on when to stop, or whether to wait. More of that would feel the same, however different the story is.
- **A different shape.** The sculpture and the sleep study both have a guest who stays for a few days and pays. A third shouldn't come soon.
- **Played with what RimWorld already has.** Skills, gear, animals, and stockpiles are better to build on than a new system of my own.
- **Feedback.** The player should be able to see how their choices are turning out, and why.
- **No long waits.** Only one of my quests runs at a time, so a long one keeps the others away.
- **Little or no new art.** The game's own has been enough so far.

### The foster beast

*What do I want to come out of there?* Someone leaves an ancient cryptosleep casket that will open in a few days. A large, fully grown animal is inside, and nobody knows what kind. With good care it comes out tame, and might bond with its caretaker. If it's neglected, it almost certainly comes out maddened, for players who want the hunt.

- **Care and safety pull against each other.** It's calmest inside the base, next to someone it knows, with nobody armed nearby.
- **It reacts to the player**, or it would be the loan's case again. Clues build up about what it is and what calms it, and its needs are different each time.
- **The odds are roughly known, but never certain.** Care counts for more than the Animals skill.
- **The player knows which day it opens**, and forcing it early brings the beast out maddened. Otherwise it would be one more quest about when to stop.
- **Still to decide:** who leaves it and why, how to match the beast to the colony, how to stop one plan from always being best, and whether the game's caskets can hold an animal.

### The master

*Who should get this passion, and is it worth the time and materials?* A renowned smith, surgeon, or fighter takes a student from the colony, and sets a few trials in the kind of work it already does. A student who passes gains a passion for that skill, for good. An expert will probably pass, but a beginner would gain more.

- **The reward is about one of the colony's own people.** Adults don't normally gain passions, so the player will notice it for years.
- **Every trial costs something real**, or there'd be no reason to turn the master down.
- **It suits any technology, and each skill could have its own master.**
- **Still to decide:** how often it can come, the trials and their costs, how to keep them from depending on luck, what happens if the student fails or already has a passion, and whether the master stays.

### The expedition

*How much good gear do I risk on a stranger?* An adventurer is heading somewhere deadly, and collects what the colony can spare in six days: weapons, armor, clothes, medicine, and food. Better preparation means better odds, and they come back with a share of what they found, or not at all.

- **The gear has to suit the trip**, such as a parka for the ice. Otherwise, the most expensive things would always be right.
- **The player can see how what they give changes the odds.** That's the difference from the loan.
- **Six days is enough for one person's gear.** A decent set takes one crafter two or three working days.
- **Still to decide:** the adventurers and their stories, what they bring back, whether the gear returns, how long they're gone, and how much each kind of gear helps.

### The growing weapon

*What am I willing to give up for it?* Early in each technology era, someone offers to make the colony a remarkable weapon in return for another weapon and an offering. Each later visit remakes it for the new era. There's only one, and only one colonist can use it.

- **It's earned, not lucky.** The player sees what each offering would do: ordinary things make it excellent, a generous amount a masterwork, and something hard to get, such as an elephant's tusk, legendary.
- **It improves by being remade, not by being used.** However good a bow became, rifles would outclass it.
- **Each visit is a complete quest, and happens once a game.** It comes with the era, not from the pool.
- **It only uses what the base game has**: quality, materials, names, and weapons that are locked to one person.
- **Still to decide:** who visits and why, why it only works for one colonist, the offerings in each era, and what happens if the weapon or its owner is lost.

### The cure

*Who do I cure, and is it worth what they'd lose?* Someone rids one colonist of a bad trait, for good. In return, that colonist loses levels in their best skill.

- **It happens once a game.** RimWorld is about playing around people's problems, and even a few cures would take that away.
- **The colonist pays for it, not the stockpile.** The choice is between a brilliant surgeon who sets fires, and a calm one who isn't as good.
- **The player knows the price first, and the cure always works.**
- **It's the opposite of the master**, so the two shouldn't come close together.
- **Still to decide:** who offers it in each era, which traits count, how many levels each costs, how to stop it from being cheap for someone whose best skill hardly matters, and when it comes.

### The prototype

*Can I live with what's wrong with it?* A surgeon offers a colonist a free, untested body part. It works very well, but a side effect shows itself after some days, such as a tireless arm that leaves them always hungry.

- **Most side effects are good and bad at once.** A few are only good or only bad, so the player can never be sure.
- **The surgeon doesn't come back to fix it.** If the player can't live with it, they can cut it off. That sets it apart from the sleep study, whose traits are there for good.
- **The quest is over once the part is in**, so it doesn't hold up my other quests.
- **Still to decide:** the surgeon's story, the parts and side effects, how much the player is told, and whether low-tech colonies get a version.

### Ideas that need more thought

- **The wounded.** The player says how many wounded they'll take from a nearby battle, and is paid for each one who lives. It needs something more, because the Hospital mod already brings in paying patients.
- **The contest.** A traveling champion challenges the colony's best shooter or drinker. It needs a real choice, such as whether to beat a champion who has a lot to lose.
- **The thief.** One of several guests is a thief, and the player has clues and one accusation. It's a lot of work, the clues have to be different each time, and reloading would let the player accuse someone else.

## Quests I don't plan to build

These are here so that I remember why. An idea can come back if something solves its problem.

| Idea | Why not |
|---|---|
| The dilemma: two visitors claim the same thing | There's no way to know if you chose well, and it would depend on studying the stories |
| Restraint: a monk pays if nobody kills anything for 10 days | A raid or an unlucky shot could decide it instead of the player |
| Neutral ground: host two groups with bad blood | It's a twist on peace talks, and could easily feel like a checklist |
| The grudge: a raider who fled comes back | Other mods already have enemies who remember the colony |
| The prospectors: a crew pays to dig on your land | It isn't exciting enough for how hard it would be to build |
| Hiding someone from searchers, digging out a trapped miner, promising goods, judging travelers, or running a shop | They stray too far from how RimWorld plays |
| The blind auction: three covered crates, with a vague clue for each | It's the loan's case three times, with less of a story |
| The investment: an inventor takes materials, and returns in a year | It's a slower loan with no choices along the way, and would keep my other quests away |
| The hungry artifact: costlier offerings for bigger blessings | It's one more quest about when to stop, with no person in it |
| The firewalled mystery box or cargo pod: hack it in time, or lose what's inside | It doesn't suit a low-tech colony, and the player mostly waits |
| The seed vault: grow an unknown seed | It's a slower foster beast, and needs a custom plant |
| A noble's commission: a coat or a feast, paid by its quality | It's the sculpture again |

## Story chains

A side story told over about five quests, which starts once a game.

- **The player chooses to follow it**, and each step is worth doing by itself, so stopping early doesn't feel like a loss.
- **Each step says what to do next**, and plays differently from the ones before it.
- **It has to be worth following to the end**, with an impressive reward, and a different one for a colony that already has everything.
- **It needs its own spacing.** With 10 days between my quests, five steps would take at least 40 days, and keep my other quests away.

## Supporting other mods' quests

Other modders could build on this mod. I'm not sure that it's worth doing.

- **Story packs** are the easiest. Stories are defs, so XML alone should be enough, and they make the same quests more replayable. They'd need a guide and an example.
- **Sharing my spacing and settings** would let their quests take turns with mine. But the more quests there are, the less often anyone would see a particular one.
- **A quest framework** would have to be clearly better at something than RimWorld's own, and needs more quests behind it first.
- **Anything that other mods use is a promise.** Even a fourth night in the sleep study would break every dream that has three.

## What RimWorld already does

Rough shares of RimWorld 1.7's random quest pool, worked out from the selection weights in the quest defs (Core, Royalty, Ideology, Biotech, and Odyssey). Real odds vary with the expansions and the colony.

| Formula | Share | Examples |
|---|---|---|
| Accept a threat, get a reward or a recruit | ~40% | Chased joiners, shuttle crash |
| Travel to a site to fight, loot, rescue, or deliver | ~35% | Bandit camp, item stash, trade request |
| Host or guard someone | ~15% | Refugees, prisoners, animals |
| Build, lend, or store something | ~10% | Monuments, pawn lending, toxic waste |

Popular quest mods mostly add more travel. What's rare is **control over the gamble** (how much to stake, when to stop, whether to open the case), and **graded work**, where better work earns a better reward.
