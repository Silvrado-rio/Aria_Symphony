# Aircraft-following flat timing circle

6 December 2026. Base: `9ef22d2`; branch: `fix/follow-plane-timing-target`.

## Player behavior

One flat white circle sits below and ahead of the aircraft, follows its actual lateral position every frame, and stays level while the aircraft banks. The three permanent runway circles, transverse white judgement bar and expanding hit-ring effects are removed. Colored skill orbits remain around the aircraft.

The camera is higher and points farther down so the circle clears the aircraft nose in every lane, both normally and during Auto-note. J/K, directional notes and the yellow Space bar share the circle's arrival height and judgement position. Press when the note center, or the Space bar, reaches the circle center. Space still works from any lane and now emits one hit-spark burst ahead of the aircraft.

This correction changes presentation and hit feedback only. Chart data, authored audio beats, input, grading windows, scores, ranks and skill parameters are unchanged.

## Validation

- Unity compilation completed without errors.
- `VerifyFollowingTarget.Run`: 32 checks passed, covering all three lanes in ordinary/boost camera states, circle ownership and position, visibility ahead of the nose, movement following, arrival of all five note types and absence of removed markers.
- `VerifyNoteControls.Run`: 19 runtime checks passed for Space, lane independence, isolated keys, duplicate prevention, Auto-note, Encore and six HUD icons.
- `VerifyRhythmRules.Run`: 42 checks passed.
- `VerifyVisualPolish.CheckEffects`: 9 checks passed; pause/resume also froze and resumed the song clock, aircraft and particles correctly.
- Screenshots at 1600 x 900 were inspected directly: `Screenshots/FollowingTarget.png` (ordinary center lane) and `Screenshots/FollowingTarget-Space.png` (right lane during Auto-note, Space at circle center). These are staged layout checks, not human playthrough evidence.

No full-song run was repeated for this presentation correction. Earlier Normal/Hard driver results remain in `NoteControls.md` and its JSON reports.

## Windows delivery

Build `build_64dd244d7520` succeeded in 47.39 seconds with 0 errors. The 498 warnings comprise the existing AI Inference compute-shader warnings and TMP font-importer metadata warning. No dependency was added or upgraded.

A graphics-enabled hidden native startup stayed responsive, with no detected gameplay exception. The existing D3D12 info-queue diagnostic was followed by normal renderer initialization. This verifies startup, not native physical-keyboard play. Summary: `Validation-FollowingTarget-Build.json`.

Run `Builds/AriaSymphony/AriaSymphony.exe`. After the previous game was closed, the latest build was consolidated into this original folder and the separate revision folder was removed. For transfer, extract all of `Builds/AriaSymphony-Windows-FollowingTarget-2026-12-06.zip`; its 202 entries include the executable and current gameplay assembly under `AriaSymphony`.

The Linux build profile and original empty preloaded-assets setting were restored after verification. The latter remains excluded from the commit. The temporary native smoke process was closed and the agent-owned batch Editor was asked to quit; the user's existing game was left running.
