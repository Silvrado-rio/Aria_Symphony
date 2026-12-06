"""Arrange existing audio anchors into short playable phrases; preserve route cues."""
from pathlib import Path
import json

def arrange_phrases(chart):
    hard=chart['difficulty']=='Hard'
    period=60/chart['bpm']
    offset=chart['offset']
    selected=[]
    regular=0
    previous_lane=1
    for note in chart['notes']:
        beat=(note['time']-offset)/period
        phase=beat%16
        # Original arrow cues retain the established lane route, including the quiet phrases.
        route_change=note['lane']!=previous_lane
        previous_lane=note['lane']
        keep=route_change or note['type'] in (2,3) or (phase<(12 if hard else 9) and (hard or round(beat)%2==0))
        # Hard keeps the former normal beat density; additional half-beats are deliberate accents below.
        if hard and not route_change and note['type'] not in (2,3) and abs(beat-round(beat))>.23:keep=False
        if not keep:continue
        selected.append(dict(note))
    # Removing a regular note must never hide one of the rare free route changes.
    lane=1
    for note in selected:
        if note['type']==4 and note['lane']!=lane:note['type']=0
        lane=note['lane']
    accents=[]
    for i,note in enumerate(selected[:-1]):
        if note['type'] not in (0,1):continue
        regular+=1
        gap=selected[i+1]['time']-note['time']
        phase=((note['time']-offset)/period)%16
        if regular%(8 if hard else 16)==0 and gap>period*.8 and phase<(10 if hard else 7):
            accents.append({'time':round(note['time']+period*.5,4),'lane':note['lane'],'type':1-note['type']})
    selected=sorted(selected+accents,key=lambda n:n['time'])
    # Reintroduce sparse Space cues if the source's periodic Space selection fell in a rest.
    regular=0
    route_lane=1
    for n in selected:
        route_change=n['lane']!=route_lane
        route_lane=n['lane']
        if n['type'] in (0,1):
            regular+=1
            if regular%13==0 and not route_change:n['type']=4
    last_end=-10
    space=0
    for n in selected:
        if n['type']!=4:continue
        if n['time']<last_end+.4:
            n['type']=0
            continue
        space+=1
        if space%2==0:
            n['duration']=round(period*(3 if hard and space%4==0 else 2),4)
            if n['time']+n['duration']>=chart['duration']-1:n.pop('duration')
            else:last_end=n['time']+n['duration']
    # A held Space key never has to produce a second Space press inside its ribbon.
    hold_end=-10
    for n in selected:
        if n['type']==4 and n['time']<hold_end+.35:n['type']=0;n.pop('duration',None)
        if n.get('duration',0)>0:hold_end=n['time']+n['duration']
    chart['notes']=selected
    chart['provenance']='Phrase arrangement v2: original audio anchors, 16-beat phrases with breathing gaps, half-beat accent pairs and Space holds. Existing lane cues retained; not a verified musical transcription.'
    return chart

if __name__=='__main__':
    root=Path(__file__).resolve().parents[1]
    for path in (root/'Assets/Aria/Resources/Charts').glob('*.json'):
        chart=json.loads(path.read_text())
        if chart.get('provenance','').startswith('Phrase arrangement v2:'):raise SystemExit('Already arranged; regenerate with build_charts.py to avoid filtering twice.')
        arrange_phrases(chart)
        path.write_text(json.dumps(chart,indent=2)+'\n',encoding='utf-8')
        print(chart['difficulty'],len(chart['notes']),'notes',sum(n.get('duration',0)>0 for n in chart['notes']),'holds')
