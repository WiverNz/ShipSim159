"""Plot the CSV from VolgoBaltTrials.Run using only the Python standard library."""
from collections import defaultdict
import csv
from pathlib import Path
import sys

folder = Path(__file__).parent
rows = defaultdict(list)
with Path(sys.argv[1]).open() as stream:
    for name, *values in list(csv.reader(stream))[1:]:
        rows[name].append(list(map(float,values)))

svg = ['<svg xmlns="http://www.w3.org/2000/svg" width="1180" height="780" viewBox="0 0 1180 780">',
       '<rect width="100%" height="100%" fill="#f3f6f7"/>',
       '<g font-family="Segoe UI, sans-serif" fill="#193445">']
def label(x,y,s,size=14,color="#193445"):
    svg.append(f'<text x="{x}" y="{y}" font-size="{size}" fill="{color}">{s}</text>')

def chart(x,y,title,names,keys,ranges,ticks,unit):
    x0,x1,y0,y1=ranges
    w,h=462,226
    if unit=='East (m)':
        w=h*(x1-x0)/(y1-y0)
        x+=round((462-w)/2)
    def point(a,b):
        return x+w*(a-x0)/(x1-x0),y+h*(y1-b)/(y1-y0)
    label(x,y-38,title,20)
    for i in range(ticks[0]+1):
        a=x0+(x1-x0)*i/ticks[0]
        u,v=point(a,y0)
        svg.append(f'<path d="M{u} {y}v{h}" stroke="#cddbe0"/>')
        label(u-10,v+21,f'{a:g}')
    for i in range(ticks[1]+1):
        b=y0+(y1-y0)*i/ticks[1]
        u,v=point(x0,b)
        svg.append(f'<path d="M{x} {v}h{w}" stroke="#cddbe0"/>')
        label(x-44,v+4,f'{b:g}')
    label(x+w-56,y+h+40,unit)
    for i,name in enumerate(names):
        color=['#006c78','#d46b2d','#444fb4'][i]
        label(x+120*i,y-12,name,14,color)
        pairs=[point(r[keys[0]],r[keys[1]]) for r in rows[name] if x0<=r[keys[0]]<=x1]
        pts=' '.join(f'{a:.2f},{b:.2f}' for a,b in pairs)
        svg.append(f'<polyline points="{pts}" stroke="{color}" stroke-width="2.6" fill="none"/>')

label(38,40,"VOLGO-BALT 2-95A/R    /    Loaded manoeuvring trials     •     4,760 t     •     40 ms integration step",24)
chart(75,121,"Surge speed through water (km/h)",['Ahead','Shoal','Single'],(0,3),(0,1200,0,24),(6,6),'Time (s)')
chart(662,121,"Full reverse from 10 kn (m)",['Stop'],(0,2),(0,350,0,800),(7,8),'Time (s)')
chart(75,476,"Turning tracks, north (m)",['Port','Starboard','Turn15'],(1,2),(-400,800,-150,550),(6,7),'East (m)')
chart(662,476,"10°/10° zigzag heading (°)",['Zigzag'],(0,4),(0,1200,-40,40),(6,4),'Time (s)')
svg.append('</g></svg>')
(folder/'Trials.svg').write_text('\n'.join(svg), encoding='utf-8', newline='\n')

