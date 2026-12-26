"""所有声音都是这里算出来的。改数字，再运行：python sounds.py （需要 numpy 和 scipy）
All sounds are made here. Five notes: G A B D E. Short, bright, plucked or whistled: nothing low, long or like a human voice.
Writes ../Data/Sounds/*.wav."""
import numpy as np, os, sys
SR=44100; R=np.random.default_rng(7); OUT=sys.argv[1] if len(sys.argv)>1 else os.path.join(os.path.dirname(os.path.abspath(__file__)),'../Data/Sounds'); os.makedirs(OUT,exist_ok=True)
G4=391.995; ST=[0,2,4,7,9]; F=[G4*2**(s/12) for s in ST]
def T(d): return np.arange(int(d*SR))/SR
def lp(x,fc,n=1):
    a=1-np.exp(-2*np.pi*fc/SR)
    from scipy.signal import lfilter
    for _ in range(n): x=lfilter([a],[1,-(1-a)],x)
    return x
def hp(x,fc,n=1):
    for _ in range(n): x=x-lp(x,fc)
    return x
def bp(x,lo,hi): return hp(lp(x,hi,2),lo,2)
def noise(d): return R.standard_normal(int(d*SR))
def pad(x,d): return np.r_[x,np.zeros(max(0,int(d*SR)-len(x)))][:int(d*SR)]
def ir(d=1.1,dec=.26,lo=350,hi=7500):
    t=T(d); n=bp(noise(d),lo,hi)*np.exp(-t/dec); n[:int(.004*SR)]=0; return n/np.sqrt((n*n).sum())
IR=ir(); IR2=ir(1.8,.42,400,6500)
def rev(x,w=.2,i=None,tail=.7):
    from scipy.signal import fftconvolve
    i=IR if i is None else i; y=pad(x,len(x)/SR+tail); return y+w*fftconvolve(y,i)[:len(y)]
def fade(x,d=.04): n=int(d*SR); x=x.copy(); x[-n:]*=np.linspace(1,0,n)**2; return x
BANK={}
def put(name,x,peak=.7):
    x=fade(np.asarray(x,float)); x=x/np.abs(x).max()*peak; BANK[name]=x
def osc(f,t,ph=0): return np.sin(2*np.pi*np.cumsum(np.broadcast_to(f,t.shape))/SR+ph)
# ---- the canary: a small whistle that slides up into the note
def whistle(f0,d=.55,slide=5,vib=.22,flut=.28,h2=.13,h3=.035,br=.012,att=.007,fl=23):
    t=T(d); semi=-slide*np.exp(-t/.011)+vib*np.sin(2*np.pi*6.1*t)*np.clip((t-.10)/.12,0,1); f=f0*2**(semi/12)
    a=np.clip(t/att,0,1)*np.exp(-t/(d*.42))*(1+flut*np.sin(2*np.pi*fl*t+1)*np.clip((t-.13)/.10,0,1)); x=osc(f,t)+h2*osc(2*f,t,.4)+h3*osc(3*f,t)
    return a*(x+br*bp(noise(d),f0*.8,f0*1.4)*8)
for i,f in enumerate(F): put(f'bird{i+1}',rev(whistle(2*f),.17),.62)
# the other birds: rounder, an octave lower
for i,f in enumerate(F): put(f'reed{i+1}',rev(whistle(f,.62,2.2,.16,.10,.22,.10,.010,.018,15),.18),.6)
# ---- gold bars: plucked string
def pluck(f,d=2.0,bright=.62,dec=.9965):
    from scipy.signal import lfilter
    n=SR/f-.5; N=int(n); fr=n-N; e=lp(R.uniform(-1,1,N),900+7500*bright); e-=e.mean(); y=np.zeros(int(d*SR)+N+2); y[:N]=e
    # one pole string loop, block by block
    prev=0.
    b=y
    for k in range(N,len(b)-1):
        b[k]=dec*((1-fr)*.5*(b[k-N]+b[k-N-1] if k-N-1>=0 else b[k-N])+fr*.5*((b[k-N-1] if k-N-1>=0 else 0)+(b[k-N-2] if k-N-2>=0 else 0)))
    y=y[:int(d*SR)]; t=T(d); return y*np.clip(t/.0015,0,1)*np.exp(-t/1.1)+.10*np.sin(2*np.pi*f*t)*np.exp(-t/.5)
for i,f in enumerate(F): put(f'bar{i+1}',rev(pluck(f),.14),.62)
# ---- mum: a warm little ocarina
def oc(f,d=.95):
    t=T(d); v=f*2**(.13*np.sin(2*np.pi*5.2*t)*np.clip((t-.2)/.25,0,1)/12); a=np.clip(t/.045,0,1)*np.clip((d-t)/.38,0,1)**1.3; return a*(osc(v,t)+.16*osc(2*v,t)+.10*osc(3*v,t)+.01*bp(noise(d),f,f*3)*6)
for i,f in enumerate(F): put(f'mum{i+1}',rev(oc(f),.16),.55)
# ---- the machine: a flawless glassy keyboard, and version 1.0, a toy
def fm(f,d,ratio,idx,dec,idec):
    t=T(d); return np.sin(2*np.pi*f*t+idx*np.exp(-t/idec)*np.sin(2*np.pi*f*ratio*t))*np.exp(-t/dec)*np.clip(t/.002,0,1)
def glass(f): 
    d=1.1; x=fm(2*f,d,3.5,1.1,.34,.10)+.55*fm(2*f*1.004,d,1,.8,.42,.2)+.30*fm(3*f,d,2,.6,.30,.1)+.35*fm(f,d,1,.5,.4,.3); return x
for i,f in enumerate(F): put(f'perfect{i+1}',rev(glass(f),.22),.56)
def toy(f):
    d=.42; t=T(d); f=f*2*2**(R.uniform(-.10,.10)/12); w=np.sign(np.sin(2*np.pi*f*t))*.5+np.sin(2*np.pi*f*t)*.7+.25*np.sin(4*np.pi*f*t); w=lp(w,5200); a=np.clip(t/.003,0,1)*np.exp(-t/.15); y=np.round(w*a*10)/10; return lp(y,6500)
for i,f in enumerate(F): put(f'toy{i+1}',rev(toy(f),.12,tail=.4),.42)
# ---- accompaniment
def kal(f):
    d=1.3; t=T(d); return np.exp(-t/.34)*np.sin(2*np.pi*f*t)+.28*np.exp(-t/.07)*np.sin(2*np.pi*f*5.42*t)+.12*np.exp(-t/.16)*np.sin(2*np.pi*f*2*t)+.25*np.exp(-t/.006)*bp(noise(d),1500,6000)
for i,f in enumerate(F): put(f'kal{i+1}',rev(kal(f),.16),.6)
def mar(f):
    d=.8; t=T(d); return np.exp(-t/.17)*np.sin(2*np.pi*f*t)+.22*np.exp(-t/.05)*np.sin(2*np.pi*f*3.93*t)+.12*np.exp(-t/.02)*np.sin(2*np.pi*f*9.2*t)
for i,f in enumerate(F): put(f'mar{i+1}',rev(mar(f),.14,tail=.4),.6)
for i,f in enumerate(F):
    d=.5; t=T(d); g=f/2; put(f'low{i+1}',np.exp(-t/.17)*np.clip(t/.004,0,1)*(np.sin(2*np.pi*g*t)+.35*np.sin(4*np.pi*g*t)+.1*np.sin(6*np.pi*g*t)),.55)
KEEP,R=R,np.random.default_rng(11)   # its own dice, so that the sounds below stay as they are
# the class: nine small birds sing one note together. Each a hair early or late, a hair high or low, and none of them flutters, so it stays a tune
def flock(f,d=.62):
    y=np.zeros(int((d+.06)*SR))
    for k,(o,v) in enumerate(((2,1),(2,.9),(2,.8),(2,.7),(2,.6),(1,.9),(1,.75),(1,.6),(4,.16))):
        t=T(d); f0=f*o*2**(R.uniform(-7,7)/1200); s=int(R.uniform(0,.026)*SR) if k else 0; semi=-R.uniform(1.2,2.6)*np.exp(-t/.016)+R.uniform(.05,.12)*np.sin(2*np.pi*R.uniform(5.2,6.6)*t+k)*np.clip((t-.12)/.15,0,1)
        a=np.clip(t/R.uniform(.012,.024),0,1)*np.exp(-np.clip(t-.10,0,9)/(d*.34))*np.clip((d-t)/.12,0,1); x=osc(f0*2**(semi/12),t,k)+.16*osc(2*f0*2**(semi/12),t,k+1)+.05*osc(3*f0*2**(semi/12),t,k+2); y[s:s+len(x)]+=v*a*x
    return y
for i,f in enumerate(F): put(f'flock{i+1}',rev(flock(f),.17,IR,.6),.6)
# yes, that was it: three quick plucks upwards
t=T(.6); put('yes',rev(sum(fade(np.r_[np.zeros(int(.062*k*SR)),kal(F[i]*2)*v][:int(.6*SR)],.35) for k,(i,v) in enumerate(((0,.8),(2,.9),(4,1.)))),.16,tail=.35),.42)
# the beak opens and nothing comes out
t=T(.075); put('mute',bp(noise(.075),1700,4400)*np.sin(np.pi*np.clip(t/.05,0,1))**1.4*np.exp(-t/.03),.07)
R=KEEP
# ---- small things
t=T(.20); put('flap',bp(noise(.20),260,2600)*np.sin(np.pi*np.clip(t/.13,0,1))**1.5*np.exp(-t/.09),.34)
t=T(.13); put('hop',np.sin(2*np.pi*np.cumsum(300+700*np.clip(t/.05,0,1))/SR)*np.exp(-t/.03),.22)
def metal(fs,d,dec): 
    t=T(d); return sum(np.sin(2*np.pi*f*t+k)*np.exp(-t/(dec/(1+.25*k))) for k,f in enumerate(fs))
put('clang',rev(metal([1568,2349,3520,4699,6272],.7,.16)+.3*pad(bp(noise(.02),1500,8000),.7),.25),.42)
put('clink',rev(metal([2637,3951,5920,7902],.5,.13),.2),.36)
put('latch',rev(metal([880,1319,2217],.35,.05)+.5*pad(bp(noise(.03),700,4000)*np.exp(-T(.03)/.008),.35),.15,tail=.3),.40)
def paper(d,k):
    t=T(d); e=np.zeros_like(t)
    for _ in range(k): c=R.uniform(0,d*.75); e+=R.uniform(.3,1)*np.exp(-((t-c)/.016)**2)
    return bp(noise(d),1100,8000)*e*np.exp(-t/(d*.8))
for i in range(4): put(f'paper{i+1}',paper(.30,7),.26)
t=T(.42); put('plop',rev(np.sin(2*np.pi*np.cumsum(330+520*np.exp(-t/.035)*0+600*np.clip(t/.09,0,1))/SR)*np.exp(-t/.05)+.25*bp(noise(.42),600,3000)*np.exp(-t/.03),.2,tail=.3),.38)
t=T(.18); put('stamp',lp(noise(.18),900,2)*np.exp(-t/.02)*3+np.sin(2*np.pi*170*t)*np.exp(-t/.03)*.8,.5)
t=T(.07); put('tab',bp(noise(.07),1400,6500)*np.exp(-t/.006)+.5*np.sin(2*np.pi*1900*t)*np.exp(-t/.006),.34)
put('ding',rev(kal(F[2]*2)[:int(.7*SR)]+np.r_[np.zeros(int(.09*SR)),kal(F[4]*2)][:int(.7*SR)],.15),.42)
t=T(.62); put('buzz',np.sign(np.sin(2*np.pi*196*t))*lp((np.sin(2*np.pi*9*t)>-.2).astype(float),60)*np.exp(-((t-.3)/.26)**4),.13); BANK['buzz']=lp(BANK['buzz'],1500)
t=T(.16); put('no',(np.sin(2*np.pi*233*t)+.4*np.sin(2*np.pi*466*t))*np.exp(-t/.045)*np.clip(t/.004,0,1),.34)
t=T(.05); put('tick',np.sin(2*np.pi*2400*t)*np.exp(-t/.004)+.4*bp(noise(.05),2000,8000)*np.exp(-t/.003),.22)
put('seed',np.concatenate([metal([3100*R.uniform(.9,1.1),4700],.055,.012)*a for a in (1,.7,.8,.45,.3)]),.22)
# laughing birds: many quick falling chirps
def laugh(n,d=1.25,base=1.0):
    y=np.zeros(int((d+.4)*SR))
    for _ in range(n):
        s=R.uniform(0,.22); f=R.uniform(900,1900)*base; v=R.uniform(.4,1)
        for k in range(R.integers(4,7)):
            t=T(.085); c=np.sin(2*np.pi*np.cumsum(f*(1-.045*k)*(1.18-.9*t/.085*.35))/SR)*np.sin(np.pi*t/.085)**.8; i=int((s+k*R.uniform(.118,.138))*SR); 
            if i+len(c)<len(y): y[i:i+len(c)]+=v*c*(.93**k)
    return y
put('laugh',rev(laugh(9),.18,tail=.4),.46); put('laugh1',rev(laugh(1,.9,1.15),.12,tail=.3),.40)
def cricket():
    y=np.zeros(int(.9*SR))
    for b in (.05,.48):
        for k in range(3):
            t=T(.032); c=np.sin(2*np.pi*4300*t)*np.sin(np.pi*t/.032); i=int((b+k*.052)*SR); y[i:i+len(c)]+=c
    return y
put('cricket',cricket(),.16)
# talking: one short electronic blip per syllable
t=T(.060); put('zzt',lp(np.sign(np.sin(2*np.pi*240*t))*(.6+.4*np.sign(np.sin(2*np.pi*61*t))),2600)*np.sin(np.pi*t/.06)**.6,.20)
t=T(.055); put('beep',np.sin(2*np.pi*1480*t)*np.sin(np.pi*t/.055)**.5,.16)
t=T(.075); put('peep',np.sin(2*np.pi*np.cumsum(1050+500*np.sin(np.pi*t/.075))/SR)*np.sin(np.pi*t/.075)**.8,.20)
t=T(.11); put('muh',lp(np.sin(2*np.pi*np.cumsum(430-60*t/.11)/SR)+.3*np.sin(4*np.pi*np.cumsum(430-60*t/.11)/SR),2500)*np.sin(np.pi*t/.11)**.7,.20)
# transition, lift, party
t=T(.55); put('swish',bp(noise(.55),700,5200)*np.sin(np.pi*np.clip(t/.5,0,1))**2,.20)
put('lift',rev(metal([294,587,1175],.4,.06)+.6*pad(bp(noise(.05),300,2500)*np.exp(-T(.05)/.015),.4),.2,tail=.3),.42)
t=T(.20); put('kick',np.sin(2*np.pi*np.cumsum(52+130*np.exp(-t/.022))/SR)*np.exp(-t/.07),.55)
t=T(.06); put('hat',hp(noise(.06),7000,2)*np.exp(-t/.012),.16)
t=T(.18); put('clap',bp(noise(.18),900,5200)*(np.exp(-t/.035)+.8*np.exp(-np.abs(t-.012)/.004)),.30)
t=T(.9); put('spark',rev(sum(np.r_[np.zeros(int(.05*k*SR)),kal(F[i]*4)*.8**k][:int(.9*SR)] for k,i in enumerate((0,2,3,4))),.2),.34)
t=T(.5); put('cough',(bp(noise(.5),900,3200)*np.exp(-((t-.05)/.03)**2)+.8*np.sin(2*np.pi*620*t)*np.exp(-((t-.05)/.035)**2)*.4),.22)
# ---- new things for the plane, the party and the way home. Their own dice again
R=np.random.default_rng(12)
# the bell in the cabin: bing, bong
def bell(f,d=.95):
    t=T(d); return sum(v*np.sin(2*np.pi*f*r*t+k)*np.exp(-t/c) for k,(r,v,c) in enumerate(((1,1,.30),(2,.30,.17),(2.76,.16,.09),(4.1,.07,.05))))*np.clip(t/.002,0,1)
t=T(1.35); put('chime',rev(pad(bell(F[4]*2),1.35)+.95*pad(np.r_[np.zeros(int(.36*SR)),bell(F[2]*2)],1.35),.16,tail=.25),.40)
# somebody talks through a small loudspeaker: one zzt for every syllable
t=T(.058); put('pa',bp(np.sign(np.sin(2*np.pi*np.cumsum(820+420*np.sin(np.pi*t/.058))/SR))*.6+np.sin(2*np.pi*np.cumsum(1250+300*np.sin(np.pi*t/.058))/SR)+.30*noise(.058),900,3400)*(.75+.25*np.sign(np.sin(2*np.pi*140*t)))*np.sin(np.pi*t/.058)**.6,.17)
# a swallow, and what comes after it
t=T(.26); put('gulp',np.sin(2*np.pi*np.cumsum(420+560*np.clip(t/.07,0,1))/SR)*np.exp(-(t/.052)**2)+.7*np.r_[np.zeros(int(.115*SR)),np.sin(2*np.pi*np.cumsum(560+700*np.clip(t/.05,0,1))/SR)*np.exp(-(t/.036)**2)][:len(t)],.36)
t=T(.13); put('hic',rev(np.sin(2*np.pi*np.cumsum(760+1500*np.clip(t/.055,0,1)**1.6)/SR)*np.sin(np.pi*np.clip(t/.075,0,1))**.7,.14,tail=.25),.34)
# a whole party of birds cheers: many quick whistles upwards
def cheer(n,d=.95):
    y=np.zeros(int((d+.3)*SR))
    for k in range(n):
        q=R.uniform(.26,.42); t=T(q); f=R.uniform(780,1250); c=np.sin(2*np.pi*np.cumsum(f*(1+.85*np.clip(t/q,0,1)**.7)*(1+.012*np.sin(2*np.pi*R.uniform(16,24)*t)))/SR)*np.sin(np.pi*np.clip(t/q,0,1))**.6; i=int(R.uniform(0,.34)*SR); y[i:i+len(c)]+=R.uniform(.4,1)*c
        if k%2: j=i+int(R.uniform(.24,.34)*SR); e=c[:int(len(c)*.7)]; y[j:j+len(e)]+=.6*e
    return y
put('woo',rev(cheer(13),.18,tail=.35),.46)
# disco: the open hat between the beats, and a muted guitar that only says chk
t=T(.17); put('open',bp(noise(.17),5200,12500)*np.exp(-t/.055),.15)
def chuck(i):
    d=.15; y=np.zeros(int(d*SR))
    for k,(j,v) in enumerate(((0,1.),(2,.9),(4,.75))):
        n=i+j; f=F[n%5]*2**(n//5); q=int(.006*k*SR); p=pluck(f,d,.95,.985)[:len(y)-q]; y[q:]+=v*p
    t=T(d); return hp(y,420)*np.exp(-t/.040)+.10*bp(noise(d),1800,6500)*np.exp(-t/.007)
for i in range(5): put(f'chk{i+1}',chuck(i),.46)
if __name__=='__main__':
    from scipy.io import wavfile
    for n,x in BANK.items(): wavfile.write(f'{OUT}/{n}.wav',SR,(np.clip(x,-1,1)*32767).astype(np.int16))
    print(len(BANK),'sounds written')
