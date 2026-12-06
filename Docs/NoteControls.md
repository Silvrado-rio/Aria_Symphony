# Timing circle, music notes and Space control

6 December 2026. Base: `6ce8362`, branch: `feature/note-controls`. Unity 6000.6.11f1, URP, Input System, uGUI/TMP. No package was added.

> Follow-up correction: the current flat circle, higher camera and removal of static markers are documented in [FollowingTarget.md](FollowingTarget.md). The descriptions and delivery below record the earlier control release.

## Player behavior

The aircraft has a hollow timing circle ahead of its nose. It follows lateral movement without auto-steering. Incoming notes now reach this circle at their original audio times; the track line, floor receptors and impact feedback use the same world-space judgement plane. Audio timing and grading windows are unchanged.

J is a larger green circle containing a single music-note silhouette. K is a larger blue circle containing a paired music-note silhouette. These filled vector shapes are shared with the HUD legends. The left card contains left arrow/A, right arrow/D and yellow bar/Space. The right card contains yellow bar/Space, green note/J and blue note/K. Keys sit below the icons; a key press briefly highlights its icon. Both Space hints represent one key.

Space is a single yellow line spanning the track. One press takes it from any lane; holding Space does not repeatedly grade it. It never steers the aircraft and is isolated from J/K and directional notes. It uses the existing timing, score, combo, speed, energy and four skill rules. It resolves once even though its hit feedback appears in all three lanes.

The judgement text is placed above the right control card to keep the timing circle unobstructed. The missing CanvasRenderer on custom graphics was corrected for the new legends and the existing edge-effect graphic.

## Chart changes

`Tools/add_space_notes.py` converts selected regular notes in the saved charts. `Tools/build_charts.py` uses the same selection rule for regeneration. Every timestamp, route lane, note count, directional note and song/skill parameter was compared with `6ce8362` and retained. Space bars never replace a lane-change cue.

| Chart | Total | Direction arrows | Space bars | Free lane changes |
| --- | ---: | ---: | ---: | ---: |
| Normal | 363 | 14 | 33 | 2 |
| Hard | 577 | 19 | 70 | 2 |

Type 4 stores the existing route in `lane`, but manual input ignores lane for this type. `DisplayLane` is centered for rendering the full-width line. Types 0/1 remain position-dependent; types 2/3 still steer only through A/D.

## Validation

- Unity script compilation completed without errors.
- 42 deterministic gameplay checks passed, including Space validation, duplicate prevention and its interaction with Auto-note, Judgment Up and Encore.
- 19 runtime note-control checks passed: Space succeeds in each of the three settled lane positions; J/K cannot consume it; repeated Space does not double-score; it does not steer; Auto-note takes it without steering; Encore rescues it once; six rendered control icons exist with Space duplicated only in the legend; timing circle aligns with the judgement plane.
- `py -3.13 Tools/verify_charts.py` passed for both charts. A separate comparison with `6ce8362` verified unchanged times, routes, counts and chart parameters.
- Visual captures at 1600 x 900 checked the target circle, green/blue music glyphs, yellow bar and both three-key legends. These staged captures are layout evidence, not human-playtest proof.
- Normal completed through the ordinary input driver: 363/363 resolved, 360 Perfect, 1 Good, 1 Hit, 1 Miss, 36,110 points and rank A. The three non-Perfect judgements were J/K notes; all 33 Space bars were Perfect. This report is not presented as a human performance result.
- Hard completed through the ordinary input driver: 577/577 Perfect, including all 70 Space bars and 19 arrows; 57,700 points, EX and 577 max combo. The run took approximately 233.9 seconds and observed Judgment Up activation/end.

Images: `Screenshots/SpaceControls.png` shows the staged Space bar and complete control cards; `Screenshots/Gameplay.png` shows the live Normal run. Full-song reports are stored separately from staged visual checks.

Reports: `Validation-NoteControls-Normal.json` and `Validation-NoteControls-Hard.json`. These drivers call the game's ordinary movement and note methods; they do not prove physical-keyboard play on every device. The screenshots were inspected directly, rather than inferred from compilation.

The first automated scene check started in an empty batch-Editor scene; the scene target was corrected to `Assets/Scenes/AriaSymphony.unity` before the successful runtime checks. The initial visual draft exposed the missing CanvasRenderer; the final capture confirms the actual icons render.

## Windows delivery

Build `build_0f17b19bfd85` succeeded for `StandaloneWindows64` with 0 errors in approximately 94.1 seconds. Unity reported 143,493,763 bytes. The existing AI Inference compute-shader warnings and old TMP font-importer metadata warning remain documented; the update adds no package and does not suppress them. Summary: `Validation-NoteControls-Build.json`.

The final player was launched with graphics enabled in a hidden batch-mode window. It stayed alive and responsive; the log contained no detected gameplay exception or missing-reference failure. The existing D3D12 info-queue diagnostic (`0x80004002`) remained, followed by normal renderer initialization. This is a startup smoke check, not a physical-keyboard native playthrough.

Run `Builds/AriaSymphony/AriaSymphony.exe`, or extract all of `Builds/AriaSymphony-Windows-NoteControls-2026-12-06.zip`. The ZIP contains 202 entries including the executable and updated gameplay assembly. It is a separate package from the earlier visual-only release.

The Linux build profile was restored after Windows verification. The pre-existing empty `preloadedAssets` setting was preserved, and is excluded from the source commit. The temporary native process and batch Editor were closed.
