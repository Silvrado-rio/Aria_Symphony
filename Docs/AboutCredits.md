# Information menu and creator credits

The home information button is now a 56 x 56 circular vector control. The existing OrbitalGraphic draws its disc and border; no sprite, texture or package is added. Existing record/backdrop enum values remain unchanged.

The information modal keeps the controls guide and lists:

1. Rionaldi Suhandafa - 245150200111045
2. Rimba Nevada - 245150201111013
3. Muhammad Naufal Dzakwan - 245150207111098

It also displays the requested disclosure: **Dalam pembuatan game ini dibantu dengan AI**.

The modal was opened/closed three times through its actual UI buttons. All seven requested name/ID/disclosure strings were checked at runtime, and TextMeshPro reported no overflow. Fresh 1600 x 900 and 1280 x 720 captures were visually inspected. Menu music continues while reading the panel.

Screenshots: `Screenshots/AboutCredits.png` and `Screenshots/HomeInformationButton.png`.

No chart, scoring, skill or audio-playback code changed. Desktop build and release results are in `Validation-AboutCredits.json`.

Both desktop builds completed with 0 errors (500 Windows and 978 Linux warnings from installed shader packages remain). Both ZIPs passed CRC/file-size checks; all seven strings were also verified inside each packaged managed runtime assembly. Windows stayed responsive during a 15-second startup with no detected gameplay exception. A fresh optional live-output audio check returned zero samples in the batch Editor; decoded audio and playback clocks were valid, so audible output is not claimed as freshly revalidated. No audio playback code changed.
