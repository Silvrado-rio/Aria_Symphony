# Unity project context

Aria Symphony is a single-player desktop rhythm flight game. Requirements are in `Docs/PRD.md`.

- Unity 6000.6.11f1, URP 17.6, Input System 1.20, uGUI/TMP 2.6.
- Unity Pipeline 1.0.1 is available through Unity CLI 1.3.0 (verified 5 December 2026). Target every command with the project path.
- Initial project: `Assets/Scenes/SampleScene.unity`, no first-party runtime implementation or test framework.
- Source changes use the `feature/first-playable` branch. Original dirty settings and scene were copied to `Temp/restore/before-first-playable` before implementation; existing Hub-generated deletions are preserved.
- Runtime code: `Assets/Aria/Scripts`. Deterministic judgement, skills, speed, and ranks live in `RhythmSession`.
- Notes: J/K regular; A/D direction arrows grade timing and steer to a destination lane. Chart starts centered for 20 seconds and holds long lane blocks, mostly arrow-led; rare free movement remains. Auto-note grades arrows Perfect without steering. JSON types 0/1/2/3 correspond to J/K/left/right; arrow lane is destination, visual lane is origin.
- UI uses uGUI/TMP and the existing Input System. No additional runtime packages are required.
- Source music and existing generated character/logo illustrations are copied into `Assets/Aria/Resources`.
- Local verification/build tools are in `AgentScripts` and `Tools`; generated captures/builds stay in ignored `Temp`/`Builds` directories.
- No boss, obstacles, multiplayer, authentication, or unapproved character-unlock rule is added.
- Visual work uses `feature/gameplay-visuals`, based on `fe1ec45`. The pre-existing local PlayerSettings change (empty preloadedAssets) is preserved and excluded from the visual commit.
- On 5 December the owner approved chart and skill behavior after playing. Preserve `RhythmSession.cs`, chart JSON, input semantics and audio timing during visual work.
- `FlightEffects` owns fixed pools of hit rings, two bounded particle systems, lane receptors and skill orbits. It is constructed by `FlightWorld`; it does not need an extra scene component. Both particle systems are manually simulated and paused after Emit, because Emit can start a stopped system.
- `FlightUI.Bind` constructs the extra presentation layer (edge effects, toast, milestones and CanvasGroups) using existing scene references. Keep `Construct` usable before runtime presentation exists.
- Visual shaders/materials are scene-referenced. `AgentScripts/PolishVisuals.cs` applies lighting, volume and new material slots without rebuilding the entire scene or rewriting PlayerSettings. After recreating a scene with `BuildAria`, run `PolishVisuals.Apply` as a separate command.
- Detailed evidence for the visual pass is in `Docs/VisualPolish.md`; screenshots staged with `VerifyVisualPolish.Stage` are not human playthrough evidence.
- The next request explicitly adds Space notes and changes note visuals. On `feature/note-controls`, type 4 is a full-width yellow Space bar, graded once from any lane. It replaces selected regular notes while preserving timestamps, route lanes, total counts, arrows, speed and skill parameters. Normal has 33 Space bars; Hard has 70.
- `FlightWorld.JudgementZ` (4.2) and `TimingHeight` (0.22) define note arrival. The single flat white circle is parented to Aircraft and positioned ahead of its current x/z each frame, level despite aircraft banking. All note centers share its height; the camera is raised to keep it visible in all lanes and boost states. Static floor receptors, the white judgement bar and hit-wave rings are removed. Space emits one spark burst at the aircraft x. Notes keep their original audio times. See `Docs/FollowingTarget.md` and `AgentScripts/VerifyFollowingTarget.cs`.
- `NoteGlyph` supplies shared vector silhouettes for world music notes and six HUD control icons. Custom uGUI graphics need an explicit CanvasRenderer at construction. Both Space icons pulse for the same key and do not duplicate scoring.
- Current control validation and delivery notes are in `Docs/NoteControls.md`.

Art direction: a luminous orbital runway with a white/cyan aircraft and cyan/violet space lighting. Palette is defined in `AriaPalette.cs`; readable musical cues take priority over background effects.

Initial inspection: 30 November 2026, base commit `c3fb4fd`.
