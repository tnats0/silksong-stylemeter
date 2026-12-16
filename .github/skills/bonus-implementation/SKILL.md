---
name: bonus-implementation
description: Implement Stylemeter bonuses from an idea list end-to-end, including verified game hooks, scoring logic, documentation, tests, and requested build/install validation.
---

# Stylemeter Bonus Implementation

Use this skill when asked to turn one or more entries in `docs/BONUSES.md` or an idea list into working Stylemeter bonuses.

## Establish scope

1. Identify the exact idea-list section and entries to implement; do not silently expand to adjacent categories.
2. Read `docs/BONUSES.md`, `docs/MECHANICS.md`, the idea list, the relevant `Bonuses` definitions, the matching `StyleEngine` partials, game hooks, and simulation tests.
3. Check `git status` before editing. Preserve existing user changes; integrate changes in files that are already modified.
4. If the requested trigger is materially ambiguous, ask a focused question before changing its behavior.

## Verify every trigger against the game

- Inspect the installed `Assembly-CSharp.dll` and nearby game-side code for the exact method, state, event, or type needed by each trigger. Use metadata/decompilation tools available in the local game installation.
- Do not infer a Harmony target from a game object's visible name, a fan-made proposal, or a guessed method name.
- Prefer existing hooks and observations. Add a narrow hook only when the exact game method or state is verified.
- Route hook callbacks through `HookGuard`, then `EngineHost`, then a plain-C# `StyleEngine` method. Keep Unity and game-assembly types out of `Core`.
- For timed or multi-step conditions, track the necessary state explicitly and reset it at the right boundary: combo, scene, arena, damage, landing, or game event.
- If an event cannot be distinguished reliably (for example, an enemy faction without a stable identity signal), do not award from an approximation. Implement the supported subset and clearly report which triggers need better game telemetry, or ask whether the user wants a revised rule.
- Keep diagnostic telemetry separate from scoring. Do not treat log output as a scoring implementation.

## Implement the scoring contract

For each supported bonus:

1. Add one `BonusDef` in the matching section and group of `Core/Bonuses.cs`, preserving declaration order conventions.
2. Add focused rule logic in the matching `StyleEngine.*.cs` partial. Reuse shared event types and engine helpers; avoid game types in Core.
3. Add/update the game hook and `EngineHost` forwarding only when needed to obtain verified game data.
4. Document the exact implemented rule and base points in `docs/BONUSES.md`; update its section and total counts.
5. Add focused simulation checks in the existing `Tests*.cs` runner for awarding conditions, required edge cases, and non-trigger cases.
6. If the referenced idea list still says the idea is merely proposed, mark implemented entries as implemented or otherwise keep the proposal status accurate.

## Validate

- Run the simulation test command and whitespace verification from the repository instructions.
- If the user specifies a build/install command, use it exactly. In particular, when requested, run:

  ```powershell
  ./tools/build.ps1 -Configuration Dev -Install
  ```

- `-Install` copies the plugin into the local game's BepInEx plugin directory; run it only when requested.
- Report each command's actual result. Do not claim a build, install, or test passed when it was denied, unavailable, or not run.
- Check the final diff and `git diff --check`; leave unrelated pre-existing formatting failures untouched.

## Example

For a proposed “three island regions in one combo” bonus, verify the game's map-zone API and names first, pass only a stable region identifier into Core, track distinct qualifying regions during the combo, and test fewer than three regions, three distinct regions, a repeated region, and a combo reset. Do not count three arbitrary scenes merely because their names differ.
