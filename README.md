# Incremental TD

An incremental tower-defence game built in Unity 6 with C#. Defend the core, earn currency, spend it on a skill tree of upgrades, and come back stronger each wave.

![Incremental TD gameplay](docs/demo.gif)

**Play it in your browser:** [lukamaker.github.io](https://lukamaker.github.io/#play-incremental)

## How it's built

- **Data-driven waves.** Wave composition lives in `Assets/StreamingAssets/waves.csv` and is parsed at runtime by `WaveLoader`. A custom editor window, `WaveDataExporter`, exports wave data, so balancing a level means editing a spreadsheet rather than code.
- **Upgrades and skill tree.** `UpgradeStorage` holds upgrade state, `Upgrade` applies it, and `SkillTree`, `SkillNavigation` and `SwapTree` drive the tree UI.
- **Towers and projectiles.** `PlacementMode` handles placing towers on the board. `Tower` and `Bullet` cover the tower types, including chain-lightning and pulse attacks.

About 4,000 lines of C#.

## How to play

Buy the square tower on the upgrades screen, open **Base**, place your towers on the board, then press **Start** in the bottom right. Press **R** to reset your save data.

## Third-party assets

The VhsFx post-processing effect (NullTale, Unity Asset Store) is **not included**, because its licence doesn't allow redistribution. The game runs without it; you'll just see a missing renderer feature warning and no VHS effect.
