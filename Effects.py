# SPDX-License-Identifier: MIT
# SPDX-FileCopyrightText: 2026 İsmail Efe Telli (Xolmir)
"""Grimveil • Mono PCM effects. Run from any working directory with Python 3."""
import math, random, wave, struct
from pathlib import Path
out=Path(__file__).parent/'Grimveil'/'Art'
rate=22050
rng=random.Random(124)
def render(name,hz,length,material):
    data=[]
    phase=low=0
    for i in range(round(rate*length)):
        t=i/rate
        u=t/length
        noise=rng.uniform(-1,1)
        low=.81*low+.19*noise
        falling=name.endswith('_down')
        impact=name.endswith('_hit')
        pitch=(1-.74*u if falling else 1+.37*math.sin(math.pi*u) if not impact else 1-.5*u)
        phase+=math.tau*hz*max(.15,pitch+.044*math.sin(42*t))/rate
        def ring(r):return math.sin(phase*r)
        def decay(k):return math.exp(-k*u)
        v=(ring(1)+.46*ring(2.012)+.24*ring(3.1))
        if material==0:v=math.tanh(1.7*v+low*1.5)*(.72+.23*ring(.16))
        if material==1:v=.65*v+.46*ring(1.51)+.42*ring(2.82)+.29*low
        if material==2:v=.6*ring(.5)+.7*ring(1.024)+.6*low+ring(1)*(.35+.3*ring(.06))
        if material==3:v=.75*ring(.33)+(.76*ring(3.29)+.54*ring(4.71)+.47*noise)*decay(5)+.4*ring(1)
        if material==4:v=.7*v+.6*ring(1.49)+.48*ring(.5)+low
        if impact:v=(v+2*low+noise*decay(11))*decay(3)
        elif falling:
            v*=math.sin(math.pi*u)**.56
            if u>.52:v+=(2*low+ring(.6))*math.exp(-10*(u-.52))
        else:v=v*decay(1.7)+low*1.3*math.sin(math.pi*u)
        data.append(math.tanh(v)*min(1,t*250,(length-t)*35))
    with wave.open(str(out/(name+'.wav')),'wb') as w:
        w.setparams((1,2,rate,0,'NONE',''))
        w.writeframes(b''.join(struct.pack('<h',round(v*26500)) for v in data))
for kind,pitch,m in [('monk',184,0),('mage',485,1),('grave',277,2),('ram',320,3),('king',137,4)]:
    render(kind+'_hit',pitch*1.6,.22,m)
    render(kind+'_down',pitch,1.12 if m>=3 else .72,m)
    render(kind+'_strike',pitch*.8,.36,m)
for args in [('hero_down',155,1,3),('soul_hit',656,.26,1),('ritual',172,.92,2),('revive',331,.64,4),('edict',89,.72,4),('bow',635,.18,3),('rank',740,.42,1),('shatter',245,1,2)]:render(*args)
