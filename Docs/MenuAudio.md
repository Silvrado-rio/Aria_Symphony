# Menu music, song previews and hit feedback

Implemented on 7 December 2026, based on commit `1d3965d`.

The collection page loops CodeManu's instrumental **Magic Space**. Opening a song's detail page plays a 25-second excerpt starting at 35 seconds for the three current songs. Changing songs selects the corresponding audio. Difficulty changes and visits to pilot selection preserve the current preview position. Returning to the collection restores the instrumental. Settings and information modals preserve the underlying page's audio.

The existing music AudioSource handles both menu playback and scheduled gameplay. Menu/preview gain is 55% of the saved Music volume, with a 400 ms fade-in and a fade-out before each preview loop. Gameplay stops the preview, restores full configured gain, disables looping, seeks to sample zero and uses the existing 750 ms scheduled start. No preview time enters the chart clock. Pause/resume and restart retain their existing behavior.

The existing effects AudioSource plays a short 120 ms confirmation chime for every successful resolved note, including automatic and rescued successes. Space holds keep the established single success at completion. Misses and repeated resolution do not emit this sound. Music and Effects sliders still work independently. No scene rebuild, package, mixer framework or additional AudioSource is required. Imported clips are owned by Resources; only the existing synthesized click/finish clips are destroyed at teardown.

Audio provenance and license links: [AudioCredits.md](AudioCredits.md).

## Validation

- Unity compilation completed without errors.
- `AgentScripts/VerifyMenuAudio.cs`: 45 live checks passed, including advancing audio output samples, all three disc buttons, preview loop boundaries, pilot/difficulty continuity, scheduled gameplay alignment, pause/resume, mute, successful grades, Miss isolation and duplicate isolation. The initial assertion sampled the instrumental's quiet opening too early; allowing 2.2 seconds confirmed its live signal. Runtime behavior was unchanged by this test correction.
- Existing song-library/reward checks: 117 passed; hold rules: 17 passed; core rhythm rules: 42 passed. Total numeric checks: 221.
- All six charts and all four skills were exercised by the existing synthetic ordinary-input driver. This is not a human listening review or an uninterrupted musical playthrough.
- Original chart files, scoring, song pitch and skill parameters are unchanged. The pre-existing empty `preloadedAssets` setting is preserved outside the feature commit.

Desktop build/package results are recorded in `Validation-MenuAudio.json`.

Both desktop builds succeeded with 0 errors (Windows: 500 warnings; Linux: 978, mainly installed AI Inference/Sentis shaders). The new audio assets are present in both detailed build reports. Windows stayed responsive during a 15-second native startup without detected gameplay exceptions. Linux initialized OpenGL 4.5 under WSL with a nosound audio driver; native desktop audio remains unverified. Both refreshed local ZIPs passed integrity and file-size checks, include audio credits, and omit debug backup folders. Linux execute permission is retained. GitHub Release assets were not replaced.
