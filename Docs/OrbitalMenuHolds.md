# Orbital menus, upright picks and Space holds

6 December 2026. Branch: `feature/orbital-menu-holds`, based on `dd92760`.

## Requested behavior

The dashboard has a rotating vinyl record using the supplied SongCover image, a settings modal, an information modal and exit. Selecting the disc opens song details, Normal/Hard selection and local records. Four existing pilots appear as portrait cards with their established skills; confirmation returns to the song. Crossed-out reference features and fictional extra songs are omitted. The supplied reference art guides composition; this remains Aria Symphony with its own existing characters and rules.

The gameplay legends are larger and vertical: A/J/Space on the left, D/K/Space on the right. Shared rounded-pick geometry points down for green J and up for blue K. Incoming notes stand 15 degrees from vertical over the retained flat aircraft-following timing cue. The yellow Space line remains on that cue's height.

A short Space bar takes one press. A long ribbon requires a timed head press followed by holding until the tail; release within the last 100 ms is accepted. One hold is one note: head timing is retained, and score/combo/energy resolve once at completion. Early release resolves one Miss, with normal Encore/skill behavior. Auto-note acquiring a hold sustains it through the tail even if boost expires meanwhile. Pause freezes the supplied song clock, ribbon progress and skill timers; restart clears the held-key state.

The pause screen follows the two-panel stage/partner overview, showing actual difficulty, elapsed song time and selected skill, plus return/restart/resume buttons. Audio and input rules remain in the existing owners.

## Chart pacing

| Chart | Notes | Arrows | Space taps | Space holds | Gaps >= 1.5 s | Half-beat pairs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Normal | 120 | 14 | 9 | 9 | 36 | 3 |
| Hard | 305 | 19 | 22 | 22 | 26 | 38 |

Gap counts subtract the preceding hold duration, so a held ribbon is not called a rest. The longest such gaps are about 5.64 s and 3.40 s. These are chart statistics, not measured difficulty ratings or proof of final musical balance.

The audio pitch and tempo are unchanged. Retained notes keep original audio anchor times; selected pairs add a half-beat accent. Phrases span 16 estimated beats, with longer rests on Normal. Original directional route cues and the two rare free route changes remain, with 20 seconds centered at the start. Hard is closer to the former Normal density than the old 577-note Hard. `arrange_phrases.py` runs as the final step of `build_charts.py`; it is deliberately not applied twice to already arranged JSON.

## Implementation and compatibility

- Runtime menu construction extends the existing uGUI/TMP `FlightUI` in `FlightMenus.cs`. Serialized scene references remain intact; old menu/pause children are disabled before active references and listeners are bound. No scene rebuild or package addition.
- `OrbitalGraphic` draws the bounded background/record geometry and circular artwork, with image proportions retained by UV crop. UI record transforms rotate; the procedural geometry is not regenerated each frame.
- `ChartNote.duration` is optional and defaults to zero, preserving older tap-only charts. Only Space may have positive duration. `RhythmSession` owns hold state and judgement; `FlightGame` supplies keyboard press/release and audio time.
- Hold rendering reuses each pooled note view, a four-vertex ribbon and one tail line. No spawning per hold/frame.
- Local records keep best score, weighted-score accuracy and best rank independently. The chart-version key avoids presenting records from the former note totals. Automated full-song drivers restore prior records after verification.
- The current Windows build stays in `Builds/AriaSymphony`; no separate second game folder is required.

## Verification

Compilation and deterministic/runtime checks are recorded in `Validation-OrbitalMenuHolds.json`. Screenshots are staged layout evidence and were inspected directly. An ordinary-input real-time playthrough is recorded separately; neither synthetic nor real-time automated drivers are presented as human performance or physical keyboard proof.


- 42 core rule checks, 17 hold rule checks, 40 menu/hold runtime checks, 19 existing control checks, 32 timing-circle/camera checks and 9 effect checks passed. Five Input System keyboard-event checks and three independent local-record checks passed. Pause/resume and record rotation also passed; the visible disc moved about 4.9 degrees during the 450 ms observation.
- The synthetic chart driver obtained all Perfect for both charts with each of the four skills, including hold heads/tails and other notes during a hold.
- Normal real-time Auto-note driver: 120/120 resolved, 119 Perfect, one J Miss at 218.503 s, 11,900 points, rank A. The cause of that Miss was not established; it is retained in the report rather than presented as a perfect run.
- Hard real-time Judgment Up driver: 305/305 Perfect, 30,500 points, EX, 305 max combo; all 19 arrows were manually taken. Both real-time runs lasted about 233.9 seconds and observed skill activation and ending.
- Inspected final 1600 x 900 captures cover Dashboard, Song, Pilots, Gameplay and Pause; Song was also checked at 1280 x 720 without clipping. Images are in `Screenshots/Orbital*.png`.
- Early keyboard-fixture attempts invoked input during paused Editor updates and read the Editor input buffer. The final fixture queues events through live player frames, and all five checks pass. The older Auto-note control fixture also needed a controlled active-skill window after chart spacing changed; gameplay skill duration was not modified.


## Windows artifact

Build `build_fd1d68aca7a8` succeeded for Windows x64 with 0 errors in 69.954 seconds. The 498 existing AI Inference/TMP warnings remain. A graphics-enabled hidden native launch stayed alive and responsive with no detected gameplay exception; the existing D3D12 info-queue diagnostic was followed by normal renderer initialization. This is startup evidence, not physical-keyboard native play.

Run `Builds/AriaSymphony/AriaSymphony.exe` or extract all of `Builds/AriaSymphony-Windows-OrbitalMenu-Holds-2026-12-06.zip`. The ZIP has 203 entries, checked against the current build, under the single `AriaSymphony` folder. The temporary native process and agent-owned Editor were closed; Linux profile and the original empty preloaded-assets setting were restored. No unrelated PlayerSettings change is included in the commit.
