"""Estimate a pulse from supplied audio, then build relaxed phrase charts for a new song."""
from pathlib import Path
import argparse,json,wave
import numpy as np
from scipy.signal import find_peaks
from arrange_phrases import arrange_phrases

parser=argparse.ArgumentParser()
parser.add_argument('--wav',required=True)
parser.add_argument('--id',required=True)
parser.add_argument('--title',required=True)
args=parser.parse_args()
root=Path(__file__).resolve().parents[1]
with wave.open(args.wav) as audio:
    assert audio.getnchannels()==1 and audio.getsampwidth()==2,'Use mono PCM16 analysis audio'
    sr=audio.getframerate()
    samples=np.frombuffer(audio.readframes(audio.getnframes()),dtype='<i2').astype(np.float32)/32768
size,hop=1024,256
frames=np.lib.stride_tricks.sliding_window_view(samples,size)[::hop]
rms=np.sqrt(np.mean(frames**2,axis=1))
spectrum=np.log1p(abs(np.fft.rfft(frames*np.hanning(size),axis=1)))
flux=np.concatenate(([0],np.maximum(np.diff(spectrum,axis=0),0).sum(axis=1)))
flux/=max(float(np.percentile(flux,95)),1e-6)
fps=sr/hop;duration=len(samples)/sr
# Search the actual recording, without changing playback pitch or claiming a verified transcription.
def grid_score(bpm,phase):
    period=60/bpm
    grid=np.arange(phase,duration-8,period);grid=grid[grid>8]
    indices=np.rint(grid*fps).astype(int)
    strengths=np.maximum.reduce([flux[np.clip(indices+s,0,len(flux)-1)] for s in (-1,0,1)])
    return float(np.minimum(strengths,3).mean())
candidates=[]
for bpm in np.arange(85,171,.2):
    phase=max(np.arange(0,60/bpm,.01),key=lambda phase:grid_score(bpm,phase))
    candidates.append((grid_score(bpm,phase),float(bpm),float(phase)))
candidates.sort(reverse=True)
coarse=candidates[0][1]
best=(-1,0,0)
for bpm in np.arange(coarse-.25,coarse+.251,.01):
    for phase in np.arange(0,60/bpm,.002):
        score=grid_score(bpm,phase)
        if score>best[0]:best=(score,float(bpm),float(phase))
_,bpm,offset=best
period=60/bpm
peaks,_=find_peaks(flux,distance=max(1,int(fps*.09)),prominence=.18)
onsets=peaks/fps
quiet=float(np.percentile(rms,16))
output=root/'Assets/Aria/Resources/Charts'/args.id
output.mkdir(parents=True,exist_ok=True)
summary={'id':args.id,'title':args.title,'duration':duration,'estimatedBpm':round(bpm,4),'offset':round(offset,4),'coarseCandidates':[list(c) for c in candidates[:6]],'charts':[]}
for hard in (False,True):
    notes=[];lane=1;transition=0;next_transition=20.;route=[0,1,2,1]
    for beat,t in enumerate(np.arange(offset,duration-2,period/(2 if hard else 1))):
        if t<3.5:continue
        f=min(len(rms)-1,int(t*fps))
        if rms[f]<quiet and beat%4!=0:continue
        if hard and beat%2 and flux[f]<.5:continue
        near=onsets[abs(onsets-t)<.032]
        if len(near):t=float(near[np.argmin(abs(near-t))])
        kind=(len(notes)//2+len(notes)//8)%2 if not hard else len(notes)%2
        previous=lane
        if t>=next_transition:
            destination=route[transition%4];transition+=1
            if transition%8!=0:kind=2 if destination<lane else 3
            lane=destination;next_transition=float(t)+(10 if hard else 13)
        if kind in (0,1) and len(notes)>=8 and len(notes)%8==7 and previous==lane:kind=4
        notes.append({'time':round(float(t),4),'lane':lane,'type':kind})
    name='Hard' if hard else 'Normal'
    chart={'title':args.title,'artist':'Wuthering Waves','difficulty':name,'bpm':round(bpm,6),'offset':round(offset,4),'duration':round(duration,6),'startSpeed':17 if hard else 14,'maxSpeed':30 if hard else 25,'boostMultiplier':1.32,'notesToMaxSpeed':14 if hard else 10,'energyCapacity':28 if hard else 20,'notes':notes}
    arrange_phrases(chart)
    (output/(name+'.json')).write_text(json.dumps(chart,indent=2)+'\n',encoding='utf-8')
    summary['charts'].append({'difficulty':name,'notes':len(chart['notes']),'holds':sum(n.get('duration',0)>0 for n in chart['notes'])})
(root/'Builds/SongLibraryReview'/f'{args.id}-analysis.json').write_text(json.dumps(summary,indent=2)+'\n',encoding='utf-8')
print(json.dumps(summary,indent=2))
