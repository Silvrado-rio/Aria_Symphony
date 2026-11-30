# Unity project context

Aria Symphony is a single-player desktop rhythm flight game. Requirements are in `Docs/PRD.md`.

- Unity 6000.6.11f1, URP 17.6, Input System 1.20, uGUI/TMP 2.6.
- Unity Pipeline 1.0.1 is available through Unity CLI 1.1.0. Target every command with the project path.
- Initial project: `Assets/Scenes/SampleScene.unity`, no first-party runtime implementation or test framework.
- Source changes use the `feature/first-playable` branch. Original dirty settings and scene were copied to `Temp/restore/before-first-playable` before implementation; existing Hub-generated deletions are preserved.
- Runtime code: `Assets/Aria/Scripts`. Deterministic judgement, skills, speed, and ranks live in `RhythmSession`.
- Notes: J/K regular; A/D direction arrows grade timing and steer to a destination lane. Chart starts centered for 20 seconds and holds long lane blocks, mostly arrow-led; rare free movement remains. Auto-note grades arrows Perfect without steering. JSON types 0/1/2/3 correspond to J/K/left/right; arrow lane is destination, visual lane is origin.
- UI uses uGUI/TMP and the existing Input System. No additional runtime packages are required.
- Source music and existing generated character/logo illustrations are copied into `Assets/Aria/Resources`.
- Local verification/build tools are in `AgentScripts` and `Tools`; generated captures/builds stay in ignored `Temp`/`Builds` directories.
- No boss, obstacles, multiplayer, authentication, or unapproved character-unlock rule is added.

Art direction: a luminous orbital runway with a white/cyan aircraft and cyan/violet space lighting. Palette is defined in `AriaPalette.cs`; readable musical cues take priority over background effects.

Initial inspection: 30 November 2026, base commit `c3fb4fd`.
