"""鸟、苍鹭、大雁的模型。改数字，再运行：python models.py （需要 numpy 和 scikit-image）
Sculpts the birds as signed distance fields, turns them into meshes and writes ../Data/meshes.bytes
Format (little endian): u32 magic 'SSM1', u32 count, then per mesh:
  u8 nameLen, name, f32 scale, u32 nv, u32 ni, i16 pos[3nv] (value*scale/32767), i8 nor[3nv], u8 rgba[4nv] (a = glow), pad to 4, u16/u32 idx (u32 if nv>65535), pad to 4"""
import numpy as np, struct, sys
from skimage.measure import marching_cubes
def L(*a): return np.array(a,float)
def ln(v): return np.sqrt((v*v).sum(-1))
def rot(p,ax,deg):
    a=np.radians(deg); c,s=np.cos(a),np.sin(a); x,y,z=p[...,0],p[...,1],p[...,2]
    if ax=='z': return np.stack([c*x+s*y,-s*x+c*y,z],-1)
    if ax=='x': return np.stack([x,c*y+s*z,-s*y+c*z],-1)
    return np.stack([c*x-s*z,y,s*x+c*z],-1)
def ell(p,c,r,rz=0,ry=0,rx=0):
    q=p-L(*c)
    if ry: q=rot(q,'y',ry)
    if rz: q=rot(q,'z',rz)
    if rx: q=rot(q,'x',rx)
    r=L(*r); k0=ln(q/r); k1=ln(q/(r*r)); return k0*(k0-1)/np.maximum(k1,1e-9)
def sph(p,c,r): return ln(p-L(*c))-r
def cap(p,a,b,r0,r1=None):
    r1=r0 if r1 is None else r1; a=L(*a); b=L(*b); ba=b-a; t=np.clip(((p-a)*ba).sum(-1)/(ba*ba).sum(),0,1)
    return ln(p-(a+t[...,None]*ba))-(r0+(r1-r0)*t)
def chain(p,pts,rs,k=.03):
    d=None
    for i in range(len(pts)-1):
        e=cap(p,pts[i],pts[i+1],rs[i],rs[i+1]); d=e if d is None else smin(d,e,k)
    return d
def smin(a,b,k): 
    h=np.clip(.5+.5*(b-a)/k,0,1); return b*(1-h)+a*h-k*h*(1-h)
def smax(a,b,k): return -smin(-a,-b,k)
def hexc(h): h=h.lstrip('#'); return np.array([int(h[i:i+2],16)/255 for i in (0,2,4)])
def mix(a,b,t): t=np.clip(t,0,1)[...,None]; return a*(1-t)+b*t
def ss(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def mesh(f,lo,hi,n,colf,name):
    lo,hi=L(*lo),L(*hi); h=(hi-lo).max()/n; dims=np.ceil((hi-lo)/h).astype(int)+1
    g=np.stack(np.meshgrid(*[lo[i]+h*np.arange(dims[i]) for i in range(3)],indexing='ij'),-1)
    d=f(g.reshape(-1,3)).reshape(dims); v,t,_,_=marching_cubes(d,0,spacing=(h,)*3); v=v+lo
    e=h*.35; nn=np.stack([f(v+L(*(e*(np.arange(3)==i))))-f(v-L(*(e*(np.arange(3)==i)))) for i in range(3)],-1); nn/=np.maximum(ln(nn)[:,None],1e-9)
    # orient triangles outward
    a,b,c=v[t[:,0]],v[t[:,1]],v[t[:,2]]; fn=np.cross(b-a,c-a); flip=(fn*(nn[t[:,0]])).sum(-1)<0; t[flip]=t[flip][:,[0,2,1]]
    col=colf(v,nn); 
    if col.shape[1]==3: col=np.c_[col,np.zeros(len(v))]
    print(f"{name:12s} v={len(v)} t={len(t)}"); return dict(name=name,v=v,n=nn,c=np.clip(col,0,1),t=t.astype(np.uint32))
def merge(ms,name):
    v=[];n=[];c=[];t=[];o=0
    for m in ms: v.append(m['v']);n.append(m['n']);c.append(m['c']);t.append(m['t']+o);o+=len(m['v'])
    print(f"{name:12s} merged v={o} t={sum(len(x) for x in t)}"); return dict(name=name,v=np.concatenate(v),n=np.concatenate(n),c=np.concatenate(c),t=np.concatenate(t))
def moved(m,off=(0,0,0),rz=0,rx=0,ry=0,mir=False,s=1):
    v=m['v'].copy()*s;n=m['n'].copy();t=m['t'].copy()
    if mir: v[:,2]*=-1;n[:,2]*=-1;t=t[:,[0,2,1]]
    for ax,a in (('x',rx),('y',ry),('z',rz)):
        if a: v=rot(v,ax,-a);n=rot(n,ax,-a)
    return dict(name=m['name'],v=v+L(*off),n=n,c=m['c'],t=t)
def write(ms,path):
    b=bytearray(struct.pack('<4sI',b'SSM1',len(ms)))
    for m in ms:
        nm=m['name'].encode(); s=float(np.abs(m['v']).max()); nv=len(m['v'])
        b+=struct.pack('<B',len(nm))+nm+struct.pack('<fII',s,nv,m['t'].size)
        while len(b)%4: b+=b'\0'
        b+=np.round(m['v']/s*32767).astype('<i2').tobytes(); 
        while len(b)%4: b+=b'\0'
        b+=np.round(m['n']*127).astype('i1').tobytes()
        while len(b)%4: b+=b'\0'
        b+=np.round(m['c']*255).astype('u1').tobytes()
        b+=m['t'].astype('<u4' if nv>65535 else '<u2').tobytes()
        while len(b)%4: b+=b'\0'
    open(path,'wb').write(b); print(path,len(b)//1024,'KB')
# ---------------------------------------------------------------- canary, facing +x, origin at the middle of the body
Y,YT,YB,CH=hexc('#ffb01c'),hexc('#ff9a0c'),hexc('#ffe0a0'),hexc('#ff7f3a')
def c_body(p):
    d=ell(p,(0,0,0),(.43,.365,.35),rz=26); d=smin(d,sph(p,(.15,.12,0),.325),.14); d=smin(d,sph(p,(.10,-.10,0),.30),.10)
    d=smin(d,cap(p,(-.26,-.10,0),(-.50,-.20,0),.17,.075),.13)
    q=p.copy(); q[...,2]=np.abs(q[...,2])
    d=smin(d,sph(q,(.03,-.31,.135),.085),.07); return d
def c_tail(p):
    q=p.copy(); q[...,2]=np.abs(q[...,2]); t=np.clip(-q[...,0]/.70,0,1); w=.055+.030*np.sin(t*np.pi*.8); lat=np.abs(q[...,2]-(.018+.075*t)); end=np.maximum(-q[...,0]-.70,q[...,0]-.10); th=np.abs(q[...,1]+.03*t*t)
    r=np.sqrt(np.maximum(end+.06,0)**2+np.maximum(lat-w+.05,0)**2)-.05; r=np.where((end+.06<0)&(lat-w+.05<0),np.maximum(end,lat-w),r); return smax(r,th-(.030-.012*t),.02)*.9
def c_tail_col(v,n):
    x,y,z=v.T; c=mix(Y[None],hexc('#d9820c')[None],ss(-.05,-.6,x)); return mix(c,hexc('#fff0c8')[None],ss(.105,.135,np.abs(z))*ss(-.2,-.4,x))
def c_body_col(v,n):
    x,y,z=v.T; c=mix(YB[None],Y[None],ss(-.34,.02,y+.25*x*0+.12*np.abs(z)*0)); c=mix(c,YT[None],ss(.12,.42,y-.25*x)*.8)
    return c
def c_head(p):
    q=p.copy(); q[...,2]=np.abs(q[...,2])
    d=ell(p,(.055,.155,0),(.268,.255,.262)); d=smin(d,sph(q,(.12,.09,.10),.158),.09); d=smin(d,sph(p,(-.03,-.02,0),.205),.12)
    for a,b,r in (((-.02,.38,0),(-.13,.50,.012),.040),((.03,.39,.02),(-.02,.515,.045),.032),((-.07,.36,-.02),(-.20,.445,-.05),.032)): d=smin(d,cap(p,a,b,r,.008),.035)
    return d
def c_head_col(v,n):
    x,y,z=v.T; c=mix(Y[None],YT[None],ss(.2,.42,y-.2*x)); c=mix(c,YB[None],ss(.12,-.08,y)*.55)
    ch=np.exp(-(((x-.185)/.062)**2+((y-.085)/.052)**2+((np.abs(z)-.185)/.07)**2)); return mix(c,CH[None],ch*.95)
def c_wing(p):   # shoulder at the origin, reaching back (-x), outer face +z
    d=None
    for i,(bx,by,r,ln_) in enumerate(((-.50,-.10,.082,1),(-.46,-.185,.075,1),(-.37,-.245,.070,1))):
        a,b=L(0,-.03,.0),L(bx,by,.012*i); ba=b-a; t=np.clip(((p-a)*ba).sum(-1)/(ba*ba).sum(),0,1); e=p-(a+t[...,None]*ba)
        w=.115*(1-t)+r*t; w=w*(1-.55*ss(.80,1.0,t)); th=np.abs(e[...,2]); lat=np.sqrt(np.maximum((e*e).sum(-1)-th**2,0)); f=np.maximum(lat-w,th-.020)-.014
        d=f if d is None else smin(d,f,.022)
    return smin(d,ell(p,(-.06,-.05,.01),(.15,.135,.052)),.05)
def c_wing_col(v,n):
    x,y,z=v.T; c=mix(YT[None],Y[None],ss(-.05,-.25,x)); tip=ss(-.30,-.52,x+.35*(y+.1)); c=mix(c,hexc('#d98a10')[None],tip*.55)
    b=np.exp(-((x+.23+.35*(y+.08))/.028)**2); return mix(c,hexc('#fff3cf')[None],b*.85)
def beak(sg):
    def f(p):
        t=np.clip(p[...,0]/.150,0,1); r=.056*(1-t)**.85+.004; cy=-.022*t*t if sg>0 else .006*t; q=np.sqrt((p[...,1]-cy)**2/(.82 if sg>0 else .5)+p[...,2]**2)
        d=np.maximum(q-r,np.maximum(p[...,0]-.150,-p[...,0]-.03)); return smax(d,-sg*(p[...,1]-cy*.6)-.002,.008)*.8
    return f
bk=lambda v,n: mix(hexc('#ff8a3c')[None],hexc('#e8622a')[None],ss(.0,.14,v[:,0]))
def eye(name,r=.062):
    def col(v,n):
        c=np.tile(np.r_[hexc('#1a1512'),0.],(len(v),1)); hl=ss(.945,.965,(n*L(.42,.62,.66)/ln(L(.42,.62,.66))).sum(-1)); s2=ss(.975,.99,(n*L(-.15,-.55,.82)/ln(L(-.15,-.55,.82))).sum(-1))
        c[:,:3]=mix(c[:,:3],L(1,1,1)[None],np.maximum(hl,s2*.45)); c[:,3]=np.maximum(hl,s2*.3); return c
    return mesh(lambda p: ell(p,(0,0,0),(r,r*1.12,r*.72)),(-.085,)*3,(.085,)*3,30,col,name)
def legs(p,sp=.13):
    q=p.copy(); q[...,2]=np.abs(q[...,2]); d=cap(q,(.03,-.34,sp),(.05,-.485,sp),.017)
    for a in((.155,-.505,sp-.03),(.150,-.505,sp+.035),(-.035,-.505,sp)): d=smin(d,cap(q,(.05,-.492,sp),a,.016,.011),.012)
    return d
lc=lambda v,n: np.tile(hexc('#f08a4a'),(len(v),1))
out=[]
hi=lambda f,lo,h,n,c,nm: out.append(mesh(f,lo,h,n,c,nm))
hi(c_body,(-.66,-.48,-.42),(.56,.52,.42),48,c_body_col,'b0'); hi(c_tail,(-.78,-.09,-.24),(.16,.07,.24),84,c_tail_col,'b1'); T_=moved(out.pop(),(-.36,-.135,0),rz=20); out.append(merge([out.pop(),T_],'body')); hi(c_head,(-.30,-.28,-.34),(.40,.58,.34),50,c_head_col,'head')
hi(c_wing,(-.66,-.40,-.10),(.20,.20,.16),56,c_wing_col,'wingL'); w=out[-1]; r=moved(w,mir=True); r['name']='wingR'; out.append(r)
hi(beak(1),(-.05,-.08,-.08),(.17,.08,.08),40,bk,'beakU'); hi(beak(-1),(-.05,-.08,-.08),(.17,.08,.08),40,bk,'beakL'); out.append(eye('eye'))
hi(legs,(-.10,-.55,-.24),(.22,-.28,.24),46,lc,'legs')
# small version for the crowd: grey-white, tinted per bird
def cr(p):
    d=c_body(p); d=smin(d,cap(p,(-.36,-.13,0),(-.98,-.36,0),.05,.085),.05); d=np.minimum(d,c_head(p-L(.19,.27,0))); q=p.copy(); q[...,2]=np.abs(q[...,2]); d=smin(d,ell(q,(-.12,-.02,.29),(.30,.17,.08),rz=16),.04); return d
def cr_col(v,n):
    x,y,z=v.T; base=mix(L(.98,.97,.94)[None],L(.80,.80,.80)[None],ss(-.1,.35,y-.3*x)); wing=ss(.27,.31,np.abs(z)+.02)*ss(.2,.0,x)*ss(.16,.08,y); return np.c_[mix(base,L(.62,.62,.64)[None],wing*.8),np.zeros(len(v))]
cb=mesh(cr,(-1.12,-.48,-.44),(.56,.92,.44),19,cr_col,'c0')
hd=(.19,.27,0); bb=mesh(lambda p: np.minimum(beak(1)(p),beak(-1)(p)),(-.05,-.08,-.08),(.17,.08,.08),12,lambda v,n: np.tile(np.r_[hexc('#f0a060'),0],(len(v),1)),'c1')
ee=mesh(lambda p: sph(p,(0,0,0),.058),(-.075,)*3,(.075,)*3,7,lambda v,n: np.tile(np.r_[hexc('#15120f'),0],(len(v),1)),'c2')
lg=mesh(legs,(-.10,-.55,-.24),(.22,-.28,.24),13,lambda v,n: np.tile(np.r_[hexc('#d08a58'),0],(len(v),1)),'c3')
out.append(merge([cb,moved(bb,L(*hd)+L(.29,.13,0)),moved(ee,L(*hd)+L(.215,.20,.165)),moved(ee,L(*hd)+L(.215,.20,-.165)),lg],'crowd'))
# ---------------------------------------------------------------- professor: a heron
G1,G2,G3=hexc('#8fa3ad'),hexc('#dfe6e6'),hexc('#3c4a56')
def her(p):
    d=ell(p,(-.05,1.05,0),(.52,.30,.25),rz=28); d=smin(d,cap(p,(-.40,.90,0),(-.80,.62,0),.15,.05),.12)
    d=smin(d,chain(p,((.28,1.26,0),(.40,1.46,0),(.30,1.68,0),(.22,1.88,0),(.30,2.08,0)),(.17,.105,.078,.070,.072),.05),.10); return d
def her_col(v,n):
    x,y,z=v.T; c=mix(G1[None],G2[None],ss(-.05,.35,x+.25*(1.2-y)*0-.1)); c=mix(c,G2[None],ss(1.35,1.6,y)); st=ss(.35,.15,np.abs(z)*8)*ss(.30,.36,x)*ss(1.25,1.35,y)*(np.sin(y*46)>.1); c=mix(c,G3[None],st*.8); c=mix(c,G3[None],ss(-.35,-.6,x)*.8); return c
def hhead(p):
    d=ell(p,(.03,.02,0),(.165,.112,.10)); d=smin(d,cap(p,(-.08,.06,0),(-.40,.115,0),.035,.006),.05); return d
def hh_col(v,n):
    x,y,z=v.T; c=np.tile(G2,(len(v),1)); s=np.exp(-((y-.055-.02*np.abs(x))/.032)**2)*ss(.12,.02,x); return mix(c,G3[None],np.maximum(s,ss(-.12,-.2,x)))
hb=lambda p: smax(np.sqrt(p[...,1]**2+p[...,2]**2)-(.046*(1-np.clip(p[...,0]/.52,0,1))+.005),np.maximum(p[...,0]-.52,-p[...,0]-.04),.01)*.9
def hlegs(p):
    q=p.copy(); q[...,2]=np.abs(q[...,2]); d=cap(q,(-.06,.90,.09),(-.02,.45,.10),.028,.020); d=smin(d,cap(q,(-.02,.45,.10),(-.08,.03,.10),.022,.018),.02)
    for a in((.12,.02,.06),(.10,.02,.17),(-.2,.02,.10)): d=smin(d,cap(q,(-.08,.03,.10),a,.018,.011),.015)
    return d
hi(her,(-.95,.48,-.32),(.62,2.22,.32),70,her_col,'heron')
out.append(merge([mesh(hhead,(-.46,-.16,-.14),(.24,.20,.14),46,hh_col,'h0'),moved(mesh(hb,(-.06,-.07,-.07),(.56,.07,.07),46,lambda v,n: np.tile(hexc('#e0a040'),(len(v),1)),'h1'),(.17,.0,0)),moved(eye('h2',.032),(.085,.035,.085)),moved(eye('h3',.032),(.085,.035,-.085),mir=True)],'heronHead'))
out[-1]['v'][:]=out[-1]['v']; hi(hlegs,(-.26,-.02,-.22),(.18,.98,.22),60,lambda v,n: np.tile(hexc('#c9a24a'),(len(v),1)),'heronLegs')
# ---------------------------------------------------------------- wild goose, flying, facing +x
B1,B2,B3=hexc('#6d5a49'),hexc('#cdbfa8'),hexc('#2d2723')
def gos(p):
    d=ell(p,(0,0,0),(.55,.21,.22)); d=smin(d,cap(p,(-.40,.0,0),(-.78,.03,0),.13,.05),.1); d=smin(d,chain(p,((.42,.03,0),(.72,.13,0),(1.02,.20,0)),(.13,.075,.066),.05),.08); d=smin(d,ell(p,(1.10,.225,0),(.125,.092,.080)),.05); return smin(d,cap(p,(1.18,.21,0),(1.33,.185,0),.045,.022),.03)
def gos_col(v,n):
    x,y,z=v.T; c=mix(B2[None],B1[None],ss(-.08,.10,y)); c=mix(c,B3[None],ss(.55,.75,x)); c=mix(c,L(.95,.94,.9)[None],np.exp(-((x-1.03)/.045)**2)*ss(.24,.16,y)); c=mix(c,hexc('#e08a3a')[None],ss(1.19,1.21,x)); c=mix(c,B3[None],ss(-.55,-.7,x)); 
    e=np.exp(-(((x-1.13)/.018)**2+((y-.25)/.018)**2)); return mix(c,L(.03,.03,.03)[None],np.clip(e*1.6,0,1))
def gwing(p):   # root at the origin, reaching out to +z
    t=np.clip(p[...,2]/1.25,0,1); w=.20*(1-t**2.2)+.05; cx=-.10*t-.18*t*t; e=np.abs(p[...,0]-cx+.04); th=np.abs(p[...,1]-.03*np.sin(t*3)); return np.maximum(np.maximum(e-w,th-.022*(1-.6*t)),np.maximum(-p[...,2]-.02,p[...,2]-1.25))*.8-.006
hi(gos,(-.88,-.26,-.28),(1.40,.36,.28),84,gos_col,'goose'); hi(gwing,(-.62,-.08,-.06),(.24,.10,1.32),70,lambda v,n: mix(B1[None],B3[None],ss(.5,1.1,v[:,2]-.6*v[:,0])),'gwingL'); g=moved(out[-1],mir=True); g['name']='gwingR'; out.append(g)
import os
write(out,sys.argv[1] if len(sys.argv)>1 else os.path.join(os.path.dirname(os.path.abspath(__file__)),'../Data/meshes.bytes'))
