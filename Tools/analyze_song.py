"""Estimate a beat grid from the supplied recording; never change the source audio."""
from pathlib import Path
import json
import sys
import wave

import numpy as np
from scipy.signal import find_peaks

root = Path(__file__).resolve().parents[1]
with wave.open(str(root / 'Temp/AudioAnalysis/song.wav')) as audio:
    sr = audio.getframerate()
    samples = np.frombuffer(audio.readframes(audio.getnframes()), dtype='<i2').astype(np.float32) / 32768
hop, size = 256, 1024
frames = np.lib.stride_tricks.sliding_window_view(samples, size)[::hop]
spectra = abs(np.fft.rfft(frames * np.hanning(size), axis=1))
flux = np.maximum(np.diff(np.log1p(spectra), axis=0), 0).sum(axis=1)
flux = np.concatenate(([0], flux))
flux /= max(float(np.percentile(flux, 95)), 1e-6)
fps = sr / hop
times = np.arange(len(flux)) / fps
active = (times > 8) & (times < len(samples)/sr - 8)
candidates = []
for bpm in np.arange(85, 181, .05):
    period = 60 / bpm
    best = (-1, 0)
    for phase in np.arange(0, period, .01):
        grid = np.arange(phase, times[-1], period)
        grid = grid[(grid > 8) & (grid < times[-1]-8)]
        indices = np.rint(grid * fps).astype(int)
        strengths = np.maximum.reduce([flux[np.clip(indices + shift, 0, len(flux)-1)] for shift in [-1, 0, 1]])
        score = float(np.mean(strengths))
        if score > best[0]: best = (score, phase)
    candidates.append((best[0], float(bpm), float(best[1])))
candidates.sort(reverse=True)
best = candidates[0]
summary = {'duration':len(samples)/sr, 'bpmEstimate':round(best[1], 2), 'offsetEstimate':round(best[2], 3), 'topCandidates':[list(x) for x in candidates[::1][:12]]}
(root/'Temp/AudioAnalysis/analysis.json').write_text(json.dumps(summary, indent=2), encoding='utf-8')
print(json.dumps(summary, indent=2))
