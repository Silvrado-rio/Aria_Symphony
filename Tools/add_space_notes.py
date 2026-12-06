"""Add Space bars to existing charts while preserving note times, routes and counts."""
from pathlib import Path
import json


def add_space_notes(chart):
    previous_lane = 1
    for index, note in enumerate(chart['notes']):
        if (note['type'] in (0, 1) and index >= 8 and index % 8 == 7
                and note['lane'] == previous_lane):
            note['type'] = 4
        previous_lane = note['lane']
    marker = 'Space bars replace selected regular notes without changing their timing.'
    if marker not in chart['provenance']:
        chart['provenance'] += ' ' + marker
    return sum(note['type'] == 4 for note in chart['notes'])


if __name__ == '__main__':
    directory = Path(__file__).resolve().parents[1] / 'Assets/Aria/Resources/Charts'
    for path in sorted(directory.glob('*.json')):
        chart = json.loads(path.read_text(encoding='utf-8'))
        count = add_space_notes(chart)
        path.write_text(json.dumps(chart, indent=2), encoding='utf-8')
        print(f'{path.stem}: {count} Space bars; {len(chart["notes"])} total notes retained')
