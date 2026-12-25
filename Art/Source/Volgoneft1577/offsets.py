"""Estimated sections from doc347 general arrangement. Coordinates in metres."""
import json
from pathlib import Path

path = Path(__file__).resolve().parents[3] / "Assets/ShipSimulator/Data/Vessels/Volgoneft1577.json"
# z, keel, bilge, 1, 2, 3.58 and deck half breadths
lines = [
    (-66.3,0,0,0,0,0,0),(-65,0,0,0,0,0,3.8),(-63,0,0,0,0,2,5.6),
    (-61,0,0,0,0,4.2,6.6),(-58,0,0,0,1.3,5.9,7.35),
    (-55,0.5,1.3,2.4,3.7,6.9,7.8),(-51,3.1,4,5.1,6.25,7.65,8.1),
    (-47,5.7,6.3,6.9,7.55,8.05,8.23),(-42,7.4,7.9,8,8.17,8.25,8.25),
    (-37,7.95,8.25,8.25,8.25,8.25,8.25),(39,7.95,8.25,8.25,8.25,8.25,8.25),
    (45,7.8,8.12,8.21,8.25,8.25,8.25),(50,7.35,7.69,7.91,8.05,8.18,8.24),
    (54,6.5,6.86,7.19,7.53,7.85,8.03),(58,5.03,5.4,5.85,6.3,6.77,7.06),
    (61,3,3.4,3.94,4.45,5.16,5.62),(63,1.25,1.53,1.98,2.54,3.4,3.95),
    (64.5,0,0,.39,.92,1.73,2.38),(65.5,0,0,0,0,.5,1.21),(66.3,0,0,0,0,0,0)]
for i,(z,*b) in enumerate(lines):
    flare = max(0,min(1,(z-37)/18))
    lines[i] = (z,*(x*(1-flare*f) for x,f in zip(b,[.34,.31,.26,.2,.11,0])))
heights = [0,.28,1,2,3.58,5.5]

def sections():
    for a,b in zip(lines,lines[1:]):
        n = max(2,round(b[0]-a[0]))
        for i in range(n):
            yield [round(x+(y-x)*i/n,5) for x,y in zip(a,b)]
    yield lines[-1]

if __name__ == '__main__':
    data = json.loads(path.read_text())
    data['hydrostatics']['sectionTable'] = dict(enabled=True,estimated=True,
        source="Art/Source/Volgoneft1577/offsets.py",halfStripsAcross=8,stripHalfWidthM=8.25,
        tableHeightStepM=.025,capHeightAboveKeelM=5.5,minimumMeanDraftM=.8,maximumMeanDraftM=3.8,
        maximumTrimM=2.2,stations=[dict(localZ=z,heightsAboveKeelM=heights,halfBreadthsM=w)
                                  for z,*w in sections()])
    path.write_text(json.dumps(data,indent=2)+'\n')

