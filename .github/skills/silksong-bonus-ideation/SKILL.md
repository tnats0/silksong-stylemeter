---
name: silksong-bonus-ideation
description: Research Hollow Knight Silksong content and create distinct, documented Stylemeter bonus-idea lists for the base game or a named DLC.
---

# Silksong Bonus Ideation

Use this skill when asked to brainstorm, research, or write new Stylemeter bonus ideas for Hollow Knight: Silksong, including a named expansion such as Sea of Sorrow. It produces a speculative Markdown idea list; it does not implement bonuses in the mod.

## Establish the scope

1. Determine the requested game scope: base game, a named DLC/expansion, or separate lists for both.
2. Do not mix expansion-only mechanics into a base-game list. Treat post-launch content as DLC unless the user explicitly requests all content.
3. If one prompt asks for a base-game list but says to research DLC content, and it is unclear whether they want one list or two, ask whether they want base game, DLC, or separate lists before researching or writing.
4. Use the requested idea count. If none is given, ask when the expected count materially affects the deliverable; otherwise use a clearly stated reasonable count.
5. Confirm or derive a concise filename from the game scope. Save under the repository's `MARKDOWN/` directory, preserving existing files.

## Inspect existing material

- Read `docs/BONUSES.md` and, when relevant, `docs/MECHANICS.md` before brainstorming.
- Read any existing idea lists in `MARKDOWN/` that cover the same game or expansion.
- Note existing bonus names, triggers, and broad mechanics. Exclude direct duplicates and superficial renames. A familiar mechanic is acceptable only when the proposed trigger adds a meaningfully distinct condition or interaction.
- Keep ideas proposals only; do not edit the live bonus catalog or scoring code unless separately asked.

## Research the requested content

- Search the web for the exact game and scope. Prioritize primary sources: Team Cherry announcements, official game pages, and official patch notes.
- Use reputable guides or community references to discover detailed mechanics, enemy names, locations, and interactions not covered by official sources. Cross-check important specifics where possible.
- Cite sources inline near the relevant overview or in a short Sources section. Identify unofficial sources as unofficial.
- Do not present rumors, guide claims, or brainstormed mechanics as official facts. If a detail cannot be verified, either omit it or clearly label the proposal as speculative and make its trigger conditional.
- Research the base game for a base-game request and the specified expansion for a DLC request. Do not use DLC research as a substitute for base-game research.

## Generate and edit the ideas

- Generate the requested number of distinct, entertaining ideas that fit Stylemeter's scoring vocabulary and the requested game scope.
- Prefer observable gameplay actions and combinations: movement, combat, environmental hazards, tools, enemies, exploration, or encounter-specific play, as appropriate to the game's verified content.
- Avoid filler ideas based only on generic kills, repeated boss victories, or renamed versions of bonuses already in `docs/BONUSES.md`.
- Give each idea a concise, memorable English bonus name, a draft base-point value, and a clear one-sentence earning condition. State timing, combo, hitless, count, or encounter constraints when needed to distinguish the trigger.
- Keep points explicitly provisional. Do not imply that ideas are implemented, balanced, official, or guaranteed to be technically hookable.
- Group the list into a small number of useful gameplay themes. Number entries consecutively so the requested count can be checked.

## Output format

Write a Markdown file in `MARKDOWN/`, using a scope-specific lowercase filename such as:

- `MARKDOWN/silksong-base-game-bonus-ideas.md`
- `MARKDOWN/sea-of-sorrow-bonus-ideas.md`

Start with a short heading and a note that the names, triggers, and points are fan-made proposals. Include source links and whether they are official or unofficial. Use tables consistent with the existing idea document:

```markdown
## Combat and movement

| # | Bonus | Base points | How to earn it |
|---:|---|---:|---|
| 1 | EXAMPLE NAME | 60 | During one combo, evade an attack and hit its source before it attacks again |
```

## Verify before finishing

- Count the numbered table rows and ensure the total exactly matches the requested number.
- Check that numbering is continuous, names are unique, and no trigger duplicates the live catalog or an existing idea list.
- Check each claim against the cited source and ensure base-game and DLC content are not mixed.
- Confirm every idea has a base-point draft and an unambiguous earning condition.
- Do not claim that a proposed trigger can be hooked in-game unless the game's implementation has been inspected separately.
- Report the output file, idea count, scope, and any research limitations concisely.

## Examples

- “Create 50 ideas for the Silksong base game” means research base-game content only and save a base-game list.
- “Create 50 ideas for Sea of Sorrow” means research that expansion and save an expansion-specific list.
- “Create 50 base-game ideas and research the DLC” is ambiguous about the desired deliverable; ask whether the DLC research is background only or whether they want a second DLC list.
