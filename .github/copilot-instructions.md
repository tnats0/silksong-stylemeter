# Copilot instructions

## Build, test, and format

The repository pins .NET SDK 10.0.403 in `global.json`.

```powershell
./tools/build.ps1
./tools/build.ps1 -Configuration Dev
dotnet run --project src/Stylemeter.Sim -c Release -- test
dotnet format whitespace src --folder --verify-no-changes
```

`tools/build.ps1` builds the plugin and runs the scoring simulation. The plugin build needs a local Silksong install
with BepInEx; `-GameDir "path"` selects a non-default game folder. `Dev` includes sandbox and research tools; these
are excluded from `Release`. CI runs the simulation and whitespace verification, but does not build the plugin
because the game assemblies are not in the repository. There is no separate linter configured.

The simulation is a custom console runner, not a test-framework project. There is no single-test selector:
`Program.Main` calls `Tests.Run()`, which enumerates the checks in `Tests*.cs`. To isolate one check, temporarily have
`Tests.Run()` call only its containing test method, then run the simulation command above.

## Architecture

- `Plugin` is the Unity/BepInEx composition root: it binds config, initializes `EngineHost`, patches Harmony hooks,
  and updates the HUD.
- `Game` adapts game APIs to the scoring core. `Hooks` captures game events, `HeroProbe` samples player state, and
  `EngineHost` translates both into core calls. `HookGuard` isolates/logs hook failures so they do not propagate
  into game methods.
- `Core` is plain C# and has no Unity or BepInEx dependencies. `StyleEngine` is split into partial files by scoring
  domain; `HeroState` and `HitEvent` carry game observations into it. The engine owns scoring, meter, thread/height
  multipliers, feed, and settings.
- `Stylemeter.Sim` compiles the Core sources directly, runs rule checks, and can replay captured logs. Keep game
  access and Unity types in `Game`, not in `Core`, so this harness remains runnable without the game.
- `Game/Hud` renders engine state and `Game/Menu` presents settings. `Dev` and `*.Dev.cs` are compiled only in the
  `Dev` configuration.

## Repository conventions

- Route Harmony callbacks through `HookGuard`; forward game events through `EngineHost` into focused `StyleEngine`
  event methods. Read continuous player state through `HeroProbe`; use the existing watchers for transient,
  frame-specific state.
- To add or change a bonus, keep its `BonusDef` in the matching section of `Core/Bonuses.cs`, award it from the
  relevant `StyleEngine.*.cs` logic, document its rule and base points in `docs/BONUSES.md`, and cover the behavior
  in the corresponding simulation checks. The settings catalog discovers public static `BonusDef` fields by
  reflection; group and declaration order determine its presentation.
- Treat `docs/MECHANICS.md` and `docs/BONUSES.md` as the scoring contract. Update them when scoring rules or values
  change; the bonus tables and counts are user-facing and should match the engine.
- `src/Directory.Build.props` is the shared source of the package version, warning policy, game path, and output
  paths. Build output goes under `.build`; the plugin project targets `netstandard2.1` and references assemblies
  from `GameDir`.
- Follow `.editorconfig`: four spaces in C#, two in project/config XML, and a 120-character C# line limit. CI's
  whitespace command is the formatting check.
