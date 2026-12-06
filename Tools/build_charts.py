"""Build editable prototype charts from an estimated pulse and nearby audio onsets."""
from pathlib import Path
import json
import wave
from arrange_phrases import arrange_phrases
import numpy as np
from scipy.signal import find_peaks

root=Path(__file__).resolve().parents[1]
with wave.open(str(root/'Temp/AudioAnalysis/song.wav')) as audio:
    sr=audio.getframerate()
    data=np.frombuffer(audio.readframes(audio.getnframes()),dtype='<i2').astype(np.float32)/32768
hop,size=256,1024
frames=np.lib.stride_tricks.sliding_window_view(data,size)[::hop]
spec=abs(np.fft.rfft(frames*np.hanning(size),axis=1))
flux=np.concatenate(([0],np.maximum(np.diff(np.log1p(spec),axis=0),0).sum(axis=1)))
flux/=np.percentile(flux,95)
fps=sr/hop
duration=len(data)/sr
bpm=320/3  # strong recurring pulse in this recording; 160 BPM is a related candidate.
period=60/bpm
best=(-1,0)
for phase in np.arange(0,period,.001):
    grid=np.arange(phase,duration,period)
    grid=grid[(grid>8)&(grid<duration-8)]
    indices=np.rint(grid*fps).astype(int)
    score=np.maximum.reduce([flux[np.clip(indices+s,0,len(flux)-1)] for s in [-1,0,1]]).mean()
    if score>best[0]: best=(score,float(phase))
offset=best[1]
peaks,_=find_peaks(flux,distance=8,prominence=.14)
onsets=peaks/fps
rms=np.sqrt(np.mean(frames**2,axis=1))
quiet=float(np.percentile(rms,16))
output=root/'Assets/Aria/Resources/Charts'
output.mkdir(parents=True,exist_ok=True)
for difficulty in ['Normal','Hard']:
    notes=[]
    hard=difficulty=='Hard'
    grid=np.arange(offset,duration-2,period/(2 if hard else 1))
    counter=0
    lane=1
    transition=0
    next_transition=20.0
    block_seconds=10.0 if hard else 13.0
    route=[0,1,2,1]
    arrows=0
    free_transitions=0
    for beat,t in enumerate(grid):
        if t<3.5: continue
        f=min(len(rms)-1,int(t*fps))
        if rms[f]<quiet and beat%4!=0: continue
        if hard and beat%2 and flux[f]<.50: continue
        near=onsets[abs(onsets-t)<.032]
        if len(near): t=float(near[np.argmin(abs(near-t))])
        kind=0 if counter<8 else ((counter//2+counter//8)%2 if not hard else counter%2)
        previous_lane=lane
        if t>=next_transition:
            destination=route[transition%len(route)]
            transition+=1
            if transition%8==0:
                free_transitions+=1
            else:
                kind=2 if destination<lane else 3
                arrows+=1
            lane=destination
            next_transition=float(t)+block_seconds
        if kind in (0,1) and counter>=8 and counter%8==7 and lane==previous_lane:
            kind=4
        notes.append({'time':round(float(t),4),'lane':lane,'type':kind})
        counter+=1
    chart={'title':'With Glory I Shall Fall','artist':'Wuthering Waves','difficulty':difficulty,
           'provenance':'Prototype: estimated pulse/onsets; first 20 seconds centered; long lane blocks led by A/D arrows; rare free lane changes. Space bars replace selected regular notes without changing their timing. Not a verified transcription.',
           'bpm':round(bpm,6),'offset':round(offset,4),'duration':round(duration,6),
           'startSpeed':17 if hard else 14,'maxSpeed':30 if hard else 25,'boostMultiplier':1.32,
           'notesToMaxSpeed':14 if hard else 10,'energyCapacity':28 if hard else 20,'notes':notes}
    chart=arrange_phrases(chart)
    notes=chart['notes']
    assert all(notes[i]['time']<notes[i+1]['time'] for i in range(len(notes)-1))
    (output/f'{difficulty}.json').write_text(json.dumps(chart,indent=2),encoding='utf-8')
    assert all(n['lane']==1 and n['type'] in (0,1,4) for n in notes if n['time']<20)
    print(f'{difficulty}: {len(notes)} notes; {arrows} arrows; {free_transitions} free transitions; blocks {block_seconds:.0f}s; centered intro 20s')
