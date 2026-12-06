# Gameplay visual update

5–6 December 2026. Unity 6000.6.11f1, Windows, URP 17.6, Unity Pipeline 1.0.1, Unity CLI 1.3.0. Base commit: `fe1ec45`; implementation branch: `feature/gameplay-visuals`.

## Scope

The owner approved the existing chart and skill behavior after playing. This update changes presentation: aircraft, environment, note feedback, skill effects, HUD and transitions. `RhythmSession.cs`, both chart JSON files, input semantics and music playback rules are unchanged. No runtime package was added.

Aircraft motion keeps the original lateral interpolation used for note-position checks. Bank, yaw, gentle pitch, moving ailerons, dimensional wing edges and engine housings add motion and depth. Exhaust consists of animated tapered lines plus particles moving into the air behind the ship.

The track has active-lane shading, subtle panel lines, beat response, orbital gates and beacons. The environment adds a layered procedural nebula, a detailed planet surface, atmosphere and orbit rings. Bloom is restrained and there is no gameplay camera shake, hit-stop or depth-of-field blur.

Hit effects use a fixed pool of 12 wave objects and two particle systems capped at 384 hit particles and 256 exhaust particles. Hit waves expand and fade; Miss waves contract. Skills use cyan, violet or mint orbits. Auto-note additionally uses edge speed streaks and the existing camera zoom. Encore rescue is detected from the actual raw Miss becoming Hit and triggers violet particles and a portrait announcement.

The HUD adds skill start/end/rescue announcements, 25-combo milestones, combo scale feedback, elapsed song time, screen fades and an animated results score. Feedback stays outside the incoming-note corridor as much as practical; edge effects leave the center transparent.

## Validation

- Unity script compilation completed with no errors.
- 35 deterministic rhythm-rule checks passed using `AgentScripts/VerifyRhythmRules.cs`.
- `py -3.13 Tools/verify_charts.py` passed: Normal 363 notes/14 arrows and Hard 577 notes/19 arrows. Git comparison confirms rules and charts are unchanged.
- `VerifyVisualPolish.CheckEffects` passed nine checks: fixed system/object counts after 30 impacts, score isolation, bounded sparks, expiry of particles and rings, and cleanup of sparks/aura/session on restart.
- `VerifyVisualPolish.CheckPause` passed: song time, aircraft position and particle lifetimes remain fixed during a 350 ms pause, then resume. An initial failure exposed ParticleSystem.Emit starting automatic simulation; both emitters now explicitly pause after emission and advance only through the game's presentation delta.
- `VerifyRuntimeSkills.Run` passed: late Hit with Rhythm Assist, free movement, real Encore rescue and its next Miss during cooldown, plus menu transition.
- All five affected custom shaders are supported and have no shader compiler errors (`VerifyVisualPolish.CheckShaders`).
- Normal completed in real time using the Editor input driver: 363/363 resolved, 36,300 points, EX, 363 max combo; Auto-note activation and return to manual observed. This first run predates the final particle pause fix and final wing thickness pass. Final-build checks and Hard results are recorded below.
- Hard completed in real time with the final aircraft/particle implementation using Judgment Up: 577/577 resolved, 57,700 points, EX, 577 max combo and 19/19 manually driven arrows. Skill activation and return from the active state were observed. The driver ran for approximately 233.9 seconds; this was a full song, not an accelerated clock jump. The last follow-up corrected only the origin of the UI speed streaks; that correction was inspected in the Auto-note capture and included in the final player build.
- Runtime material inspection found no missing or default materials. The two particle systems remained bounded and paused under manual simulation during live Hard play.

Full-song reports: `Validation-VisualNormal.json` and `Validation-VisualHard.json`.

`VerifyVisualPolish.Stage(pilot, scenario)` prepares reproducible visual scenarios and pauses the Editor for camera capture. It supplies synthetic session state; these frames are visual-review evidence, not proof of a human playthrough. Separate real-time playthroughs use `AgentScripts/Playthrough.cs` and the game's normal movement/note methods.

One older input-driver capture initially failed because its `Temp/UIReview` directory did not exist. `Playthrough.Begin` now creates the directory. No runtime game exception was attributed to that capture failure, and the Console was not cleared to conceal it.

## Visual review

Reviewed at 1600 x 900, including normal gameplay, each skill, Miss, menu and aircraft close-up. The first camera capture used the batch Editor's 640 x 480 Game View and stretched the overlay; `GameViewSize.Set` restored 1600 x 900 before final review. Player settings were not changed to fix the capture.

Internal visual assessment, not a player-study score:

Palette discipline: 4/5 — consistent cyan/violet/mint/gold signals over navy.

Style uniformity: 3/5 — deliberate faceted aircraft and orbital environment; existing pilot portraits are retained.

Lighting depth: 4/5 — readable ceramic surfaces, cool rims, shaded planet and luminous atmosphere.

Silhouette: 3/5 — swept wings, fins, engine pods and canopy read from gameplay and close-up.

UI intentionality: 4/5 — existing deck layout, portrait announcements, quiet transitions and aligned score/time.

Feedback visibility: 4/5 — hit waves, colored particles, contracting Miss feedback and distinct skill states.

The review pass added the planet surface detail, dimensional wing edges/engine housings, reduced the center judgement text, and corrected pause behavior.

Saved examples are in `Screenshots/Gameplay.png` (live Hard), `AutoNote.png` (staged effect), `Encore.png` (staged rescue), `Aircraft.png` (close-up), `Menu.png` and `Results.png` (staged results matching the full-song Hard report). After the overnight unattended session, a camera-overlay capture used a stale Canvas scale; the results were recaptured after explicitly selecting 1600 x 900 and confirming Canvas scale 1. The actual UI was checked in the resulting screen capture.

## Windows build and startup

Final build: `build_0008d90fe01f`, `StandaloneWindows64`, Succeeded, 0 errors, 143,487,555 bytes reported by Unity, approximately 55.4 seconds. Summary: `Validation-VisualBuild.json`. The executable and the updated gameplay assembly were verified on disk.

The build reports 497 shader warnings from the preinstalled AI Inference/Sentis compute shaders. None is an Aria shader error. An earlier build additionally reported an old TMP TrueTypeFontImporter metadata version; no package or font importer was changed to hide the warning.

The final Windows player was launched in a hidden batch-mode window with graphics enabled. The process remained alive and responsive; the startup log contained no detected gameplay exception, missing-reference failure or shader-loading failure. It did contain the existing D3D12 info-queue diagnostic (`0x80004002`), followed by successful Direct3D 12 initialization on the local GPU. This is a native startup smoke check, not a physical-keyboard native playthrough.

Ready-to-run executable: `Builds/AriaSymphony/AriaSymphony.exe`. The entire directory is required. A portable copy is packaged in `Builds/AriaSymphony-Windows-2026-12-06.zip`. The existing Linux profile is retained; the older Linux build directory is not claimed to contain this visual update.

## Reproduction

With this project open in Unity:

```powershell
unity command script run --project-path "C:\UnityProjects\Aria Symphony" --caller plugin --skill unity-pipeline -- --file AgentScripts/PolishVisuals.cs --entry PolishVisuals.Apply
```

Run that scene/material command in Edit Mode. Runtime effect checks require Play Mode. `CheckPause` advances real time; staged captures intentionally pause the Editor and must be followed by unpause or exit Play Mode. All these helpers stay outside `Assets` and are excluded from the player.

## Evidence boundaries

Full-song input-driver checks exercise the actual runtime methods, not physical keyboard input. The owner supplied the human playtest approval for the existing rules/chart; the new visuals still need the owner's subjective review. One Editor performance sample does not establish a hardware-wide frame-rate guarantee. Music content and redistribution terms are unchanged by this update.
