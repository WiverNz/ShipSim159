"""Reconstructed moulded sections for 2-95A/R, metres above baseline."""
import json
from pathlib import Path
path = Path(__file__).resolve().parents[3] / "Assets/ShipSimulator/Data/Vessels/VolgoBalt295AR.json"
heights = [0,.28,1.1,2.25,3.6,3.85,5.5]
lines = [
    (-56.935,0,0,0,0,0,0,0),(-56,0,0,0,0,.2,1.9,3.2),
    (-54,0,0,0,0,3.6,4.2,4.8),(-52,0,0,.25,.5,4.95,5.2,5.65),
    (-50,.23,.43,.75,1.5,5.65,5.8,6.12),(-48,1.1,1.45,2,3.6,6,6.2,6.35),
    (-45,3,3.42,4,5.24,6.32,6.4,6.47),(-41,5,5.48,5.9,6.2,6.5,6.5,6.5),
    (-36,6.1,6.45,6.5,6.5,6.5,6.5,6.5),(-34,6.22,6.5,6.5,6.5,6.5,6.5,6.5),
    (35,6.22,6.5,6.5,6.5,6.5,6.5,6.5),(40,6.1,6.42,6.48,6.5,6.5,6.5,6.5),
    (45,5.5,5.85,6,6.23,6.38,6.4,6.48),(48,4.6,4.99,5.34,5.75,6,6.04,6.24),
    (51,3.1,3.49,3.98,4.55,4.97,5.05,5.4),(53,1.45,1.82,2.4,3.04,3.78,3.94,4.36),
    (54.5,0,.16,.9,1.72,2.54,2.68,3.18),(55.5,0,0,0,.43,1.29,1.42,2.1),
    (56.935,0,0,0,0,0,0,0)]


# Fair the shoulders to match the two displacement volumes.
for i,(y,*width) in enumerate(lines):
    t = min(1,max(0,(abs(y)-30)/17))
    lines[i] = (y,*(w*(1-t*f) for w,f in zip(width,[.305,.285,.221,.136,.088,.088,0])))

def sections():
    for a,b in zip(lines,lines[1:]):
        n = max(2,round(b[0]-a[0]))
        for i in range(n):
            yield [round(x+(y-x)*i/n,5) for x,y in zip(a,b)]
    yield lines[-1]

if __name__ == '__main__':
    data = json.loads(path.read_text(encoding='utf8'))
    data['hydrostatics']['sectionTable'] = dict(enabled=True,estimated=True,
        source="Art/Source/VolgoBalt295AR/offsets.py",halfStripsAcross=8,stripHalfWidthM=6.5,
        tableHeightStepM=.025,capHeightAboveKeelM=5.5,minimumMeanDraftM=.8,maximumMeanDraftM=4.2,
        maximumTrimM=3.5,stations=[dict(localZ=z,heightsAboveKeelM=heights,halfBreadthsM=w)
                                  for z,*w in sections()])
    path.write_text(json.dumps(data,indent=2)+'\n',newline='\n')

