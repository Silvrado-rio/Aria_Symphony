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
- `FlightEffects` owns two bounded particle systems and skill orbits; the former hit rings and lane receptors were removed during the timing-cue correction. It is constructed by `FlightWorld`; it does not need an extra scene component. Both particle systems are manually simulated and paused after Emit, because Emit can start a stopped system.
- `FlightUI.Bind` constructs the extra presentation layer (edge effects, toast, milestones and CanvasGroups) using existing scene references. Keep `Construct` usable before runtime presentation exists.
- Visual shaders/materials are scene-referenced. `AgentScripts/PolishVisuals.cs` applies lighting, volume and new material slots without rebuilding the entire scene or rewriting PlayerSettings. After recreating a scene with `BuildAria`, run `PolishVisuals.Apply` as a separate command.
- Detailed evidence for the visual pass is in `Docs/VisualPolish.md`; screenshots staged with `VerifyVisualPolish.Stage` are not human playthrough evidence.
- The next request explicitly adds Space notes and changes note visuals. On `feature/note-controls`, type 4 is a full-width yellow Space bar, graded once from any lane. It replaces selected regular notes while preserving timestamps, route lanes, total counts, arrows, speed and skill parameters. Normal has 33 Space bars; Hard has 70.
- `FlightWorld.JudgementZ` (4.2) and `TimingHeight` (0.22) define note arrival. The single flat white circle is parented to Aircraft and positioned ahead of its current x/z each frame, level despite aircraft banking. All note centers share its height; the camera is raised to keep it visible in all lanes and boost states. Static floor receptors, the white judgement bar and hit-wave rings are removed. Space emits one spark burst at the aircraft x. Notes keep their original audio times. See `Docs/FollowingTarget.md` and `AgentScripts/VerifyFollowingTarget.cs`.
- `NoteGlyph` supplies shared vector silhouettes for world music notes and six HUD control icons. Custom uGUI graphics need an explicit CanvasRenderer at construction. Both Space icons pulse for the same key and do not duplicate scoring.
- Current control validation and delivery notes are in `Docs/NoteControls.md`.

Art direction: a luminous orbital runway with a white/cyan aircraft and cyan/violet space lighting. Palette is defined in `AriaPalette.cs`; readable musical cues take priority over background effects.

Initial inspection: 30 November 2026, base commit `c3fb4fd`.

## Orbital menu and phrase charts (6 December 2026)

- The owner now explicitly requests chart and hold mechanics changes. Current charts are 120 Normal / 305 Hard, with phrase rests, half-beat pairs and Space durations. Preserve audio tempo, original anchors used by retained notes, long lane blocks, scoring/ranks and four skill parameters. `Tools/arrange_phrases.py` is also called by `build_charts.py`.
- Optional `ChartNote.duration` > 0 means a Space hold. `RhythmSession` owns hold index, head grade and automatic sustain; `FlightGame` owns physical held state and feeds the frozen/resumed audio clock. Score/energy/combo once at the tail; early release is Miss with normal skill handling. Auto-note acquired at the head carries through the tail.
- `FlightUI` is partial: `FlightMenus.cs` constructs the new menu and pause views in Bind using scene font/portraits. Serialized old view children are disabled; active button references are replaced before listeners are bound. No scene rebuild is required. Runtime menu pages are Dashboard, Song and Pilots; settings/info are modal. One real song and four existing pilots only.
- `OrbitalGraphic` supplies a bounded vector backdrop/record and circular artwork geometry. Art/SongCover.png is the user's supplied image. Record transforms rotate; texture UVs crop to preserve image proportions. No new rendering package.
- Gameplay uses upright pick notes over the flat aircraft-following cue. A/J/Space and D/K/Space are vertically arranged at the sides. Hold ribbons use pooled geometry and a tail bar.
- Local best score, weighted score accuracy and best rank are independently saved per chart version/difficulty. Verification drivers must restore prior PlayerPrefs so automated EX results never become user records.
- Run `VerifyMenuHolds.Rules` and `.Runtime`, plus existing rhythm/control/effect checks. Visual Stage captures are not human performance evidence. Build stays in Builds/AriaSymphony.


## Three-song library and yellow rewards (7 December 2026)

- `FlightSong` is immutable runtime content data. `FlightGame` owns a fixed three-entry array, SelectedSong and CurrentSong; song selection is Menu-only. Scene first-song serialized fields remain intact, while the additions use Resources under Audio/Art/Charts. `CurrentChart`, scheduled music, title/cover/duration and record identity all derive from CurrentSong.
- Songs: WithGlory (existing), DancingThroughFantasies (supplied AAC decoded to stereo WAV), TillDawn (supplied MP3). Original chart JSON is unchanged. New chart totals are 133/368 and 142/365 with 5/29 and 9/20 holds. All use the established four skills, scoring and pause rules.
- `FlightMenus` builds three dashboard discs and detail arrows. Dynamic detail/pause art uses aspect-preserving UV crop. `FlightUI` HUD/results use the session chart title. First-song record keys are preserved verbatim; new keys add song ID.
- All successful grades now share thin short yellow sparks; Miss stays rose. Particle pool and manual clock remain bounded. `FlightEffects` overrides spark renderer brightness through MaterialPropertyBlock, so no material instance or exhaust-color change is needed.
- `build_song_charts.py` estimates beat/onset anchors and calls the phrase arranger. It never touches the original two charts. `arrange_phrases.py` must protect free route changes during Space conversion. `verify_charts.py` recursively checks all six charts and uses each chart's own half-beat duration.
- `VerifySongLibrary.Run` covers all songs/difficulties/skills, decoded samples, selection metadata, distinct record keys and the hit-to-reward integration. `.Audio` checks live playback/pause/resume; `.Stage` is visual-only. See Docs/SongLibrary.md and Validation-SongLibrary.json for exact limits.

## Menu audio and previews (7 December 2026)

- `FlightGame.PlayMenuMusic` reuses the music source for the collection instrumental or selected song preview. `FlightUI.ShowMenuPage` selects the mode; difficulty/pilot changes preserve the same clip's position. Preview loops a 25-second segment with short fades, at 55% of saved Music volume. StartRun always resets gain, looping and sample position before scheduling the original chart clock.
- Audio/MenuMagicSpace is CodeManu's CC0 instrumental; Audio/NoteHit is a 120 ms edit of Kenney's CC0 confirmation chime. `Resolve` emits the latter once per successful final result, through the existing Effects volume. Resources assets must not be destroyed as temporary synthesized clips. Credits: Docs/AudioCredits.md; live audio verification: AgentScripts/VerifyMenuAudio.cs.
