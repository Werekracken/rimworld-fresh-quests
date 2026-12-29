# Translating Fresh Quests

**This guide and the files it's about have spoilers.** Most of the text is stories, and you'll read every ending.

All of the mod's player-facing text can be translated. Only the development mode actions, the log messages, and the mod's name stay in English. It's a lot of text, about 13,000 words, but you don't have to do all of it: RimWorld shows English for anything a translation leaves out.

## Two ways to share a translation

- **Send it to me** (a pull request, or the files themselves), so it ships with the mod. I prefer this, because it stays in step with new versions.
- **Publish it as your own small mod.** Make a mod with just a `Languages/` folder laid out as below, set it to load after Fresh Quests, and list Fresh Quests as a dependency. RimWorld merges it in.

## Making the files

On Windows, download the repo, and run this from its folder with your language in place of `French`:

```powershell
powershell -ExecutionPolicy Bypass -File ./Tools/NewTranslation.ps1 French
```

That makes a folder for your language with every file you need, already filled in with the English text. Translate the text between the tags, and don't change the tags. Delete anything you don't translate, so that players see the latest English there.

Use the name of RimWorld's own language folder, such as `"French (Français)"`, or just the part before the bracket, such as `French`. RimWorld ignores a folder it doesn't recognize.

## What's in them

```
Languages/French/
  Keyed/                    windows, letters, menus, and conversations
  DefInjected/
    FreshQuests.*Def/       the stories
    QuestScriptDef/         each quest's name and description, and some letters
    RulePackDef/            sculpture descriptions, and the dreams that reveal traits
    the rest                short labels
```

You don't have to do it in one go. A good order is `Keyed` and `QuestScriptDef` first, then the short labels, and then the stories, one quest at a time. A story that's half translated switches languages partway through, so finish each one that you start.

The comments in the files say where each text appears and what the game fills in. Some story texts go inside a longer text in `Keyed`. For example, a gambler's `opening` goes where `{TALE}` is in `Keyed/Gambler.xml`. You can change the text around them to suit your grammar.

## Text in braces and brackets

RimWorld fills in `{...}` and `[...]`. Move them wherever your grammar needs them, but don't add names the English text doesn't have.

- **Numbers** such as `{0}`: keep every one.
- **Other texts** such as `{TALE}`, `{STORY}`, and `[arrivalRemark]`: keep these too. They're parts of the story or the reward.
- **People** such as `{PAWN_nameDef}` and `[visitor_pronoun]`: you can use any of RimWorld's forms, including `_nameDef`, `_nameFull`, `_pronoun`, `_possessive`, and `_objective`.

For words that change with a person's gender:

- **In braces**, use `{PAWN_gender ? he's tired : she's tired}`.
- **In a list of rules**, write the line twice, with a condition on each: `pose(SITTER_gender==Female)->...` and `pose(SITTER_gender!=Female)->...`. If the line already has conditions, add yours after a comma.

`\n` starts a new line. Keep it.

## Lists of rules

Names, descriptions, and dreams that vary are lists of rules, under a tag that ends in `rulesStrings`:

```xml
<li>r_art_name(p=4)->[SITTER_nameDef], [mood_title]</li>
<li>mood_title->unsmiling</li>
```

- **Only translate what's after `->`.** The part before it is the rule's name and conditions. `p` is how likely the line is.
- `[mood_title]` is replaced by one of the lines that start with `mood_title`.
- **Translate the whole list, or delete it.** Your list replaces the English one, so anything that's missing from it is missing from the game.
- You can add or remove lines, and add rules of your own, as long as every rule that's used still has at least one line. In the list of dreams, keep a line for each trait.

## The stories

- **Keep the tone.** These are ordinary people on a harsh world. The humor is dry, and nobody in a story knows they're being funny. Only the dreams are strange.
- **Don't give anything away.** The player never knows if a coin will land their way, if a borrower will come back, or if someone claiming the case is lying. If the English text avoids saying, yours should too.
- **Keep the gambler's stories short.** The window also has to fit both sides of the bet.
- If a joke or a saying doesn't work in your language, write one that does.

## Checking your translation

In RimWorld, turn on Development mode and switch to your language. The debug actions under **Fresh Quests** start each quest and choose which story it tells, so you can see any text without waiting for it.

If you have the .NET SDK, `dotnet test Tests/FreshQuests.Tests` checks every translation for text that doesn't exist in English, names RimWorld can't fill in, missing numbers, and, if RimWorld is installed, folder names it won't recognize.
