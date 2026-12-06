"""Check the player's easier lane-route requirements, independent of chart generation."""
from pathlib import Path
import json

root=Path(__file__).resolve().parents[1]
for path in sorted((root/'Assets/Aria/Resources/Charts').glob('*.json')):
    chart=json.loads(path.read_text(encoding='utf-8'))
    lane=1
    arrows=free=0
    transitions=[]
    for note in chart['notes']:
        assert note['type'] in (0,1,2,3,4), 'Unknown note type'
        if note['time']<20:
            assert note['lane']==1 and note['type'] in [0,1,4], 'Intro must stay centered'
        if note['type']==4:
            assert note['lane']==lane, 'Space must not conceal a route change'
            continue
        if note['type'] in [2,3]:
            direction=-1 if note['type']==2 else 1
            assert note['lane']==lane+direction, 'Arrow must lead from the current route lane'
            arrows+=1
            transitions.append(note['time'])
        elif note['lane']!=lane:
            free+=1
            transitions.append(note['time'])
        lane=note['lane']
    minimum=9.9 if chart['difficulty']=='Hard' else 12.9
    assert all(b-a>=minimum for a,b in zip(transitions,transitions[1:])), 'Lane blocks too short'
    assert free<=3 and arrows>=free*5, 'Most route changes must use arrows'
    assert arrows>0, 'Directional notes are missing'
    spaces=sum(note['type']==4 for note in chart['notes'])
    assert spaces>0, 'Space notes are missing'
    print(f"PASS {chart['difficulty']}: {len(chart['notes'])} notes, {arrows} arrows, {spaces} Space bars, {free} free changes, intro 20s, blocks >= {minimum:.1f}s")
