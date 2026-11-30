import struct, numpy as np, sys
SRC=sys.argv[1]; OUT=sys.argv[2]
d=open(SRC,'rb').read()
W,H=1024,512; LINES=32; nb=(H+LINES-1)//LINES; p0=807
offs=struct.unpack('<%dQ'%nb,d[p0:p0+8*nb])
NCH=4; SIZE=2   # 4 float channels A,B,G,R (stored as 2 words each)

def get_bits(n,st,buf):
    # st = [c, lc, pos]
    while st[1]<n:
        st[0]=((st[0]<<8)|buf[st[2]])&((1<<64)-1); st[2]+=1; st[1]+=8
    st[1]-=n
    return (st[0]>>st[1])&((1<<n)-1)

def huf_uncompress(comp,nraw):
    im,iM,_,nbits,_=struct.unpack('<5I',comp[:20])
    buf=comp[20:]
    hcode=[0]*(65537)
    st=[0,0,0]
    i=im
    while i<=iM:
        l=get_bits(6,st,buf); hcode[i]=l
        if l>=59:
            if l==63: z=get_bits(8,st,buf)+6
            else: z=l-59+2
            for _ in range(z): hcode[i]=0; i+=1
            i-=1
        i+=1
    pos=st[2]
    # canonical codes
    n=[0]*59
    for v in hcode: n[v]+=1
    c=0
    for i in range(58,0,-1):
        nc=(c+n[i])>>1; n[i]=c; c=nc
    for i in range(65537):
        l=hcode[i]
        if l>0:
            hcode[i]=l|(n[l]<<6); n[l]+=1
    # build decode: dict by (len) -> {code:symbol}
    bylen={}
    for i in range(im,iM+1):
        l=hcode[i]&63
        if l>0: bylen.setdefault(l,{})[hcode[i]>>6]=i
    maxl=max(bylen)
    # fast table for <=14 bits
    DB=14
    tl=np.zeros(1<<DB,np.uint8); ts=np.zeros(1<<DB,np.int32)
    for l,dct in bylen.items():
        if l<=DB:
            for code,sym in dct.items():
                s=l and (DB-l); lo=code<<s
                tl[lo:lo+(1<<s)]=l; ts[lo:lo+(1<<s)]=sym
    tl=tl.tolist(); ts=ts.tolist()
    data=buf[pos:pos+(nbits+7)//8]
    # big-int bit stream
    total=len(data)*8
    bigint=int.from_bytes(data,'big')
    out=[0]*nraw; o=0; bp=0; rlc=iM
    def peek(bp,k):
        # k bits starting at bp (pad zeros)
        sh=total-bp-k
        if sh>=0: return (bigint>>sh)&((1<<k)-1)
        return (bigint<<(-sh))&((1<<k)-1)
    while bp<nbits and o<nraw:
        v=peek(bp,DB); l=tl[v]
        if l:
            sym=ts[v]; bp+=l
        else:
            sym=None
            for L in range(DB+1,maxl+1):
                dct=bylen.get(L)
                if dct is None: continue
                cd=peek(bp,L)
                if cd in dct: sym=dct[cd]; bp+=L; break
            if sym is None: raise Exception('bad code')
        if sym==rlc:
            cs=peek(bp,8); bp+=8
            s=out[o-1]
            for _ in range(cs): out[o]=s; o+=1
        else:
            out[o]=sym; o+=1
    assert o==nraw,(o,nraw)
    return np.array(out,np.uint16)

def wdec14(l,h):
    ls=l.astype(np.int32); ls=np.where(ls>=32768,ls-65536,ls)
    hs=h.astype(np.int32); hs=np.where(hs>=32768,hs-65536,hs)
    ai=ls+(hs&1)+(hs>>1); bi=ai-hs
    return (ai&0xffff).astype(np.int32),(bi&0xffff).astype(np.int32)
def wdec16(l,h):
    m=l.astype(np.int32); dd=h.astype(np.int32)
    bb=(m-(dd>>1))&0xffff; aa=(dd+bb-32768)&0xffff
    return aa,bb

def wav2decode(A,mx):
    ny,nx=A.shape
    w14=mx<(1<<14); dec=wdec14 if w14 else wdec16
    n=min(nx,ny); p=1
    while p<=n: p<<=1
    p>>=1; p2=p; p>>=1
    A=A.astype(np.int32)
    while p>=1:
        ys=slice(0,ny-p2+1,p2); xs=slice(0,nx-p2+1,p2)
        ys1=slice(p,ny-p2+1+p,p2); xs1=slice(p,nx-p2+1,p2)
        xs1=slice(p,nx-p2+1+p,p2)
        px=A[ys,xs].copy(); p01=A[ys,xs1].copy(); p10=A[ys1,xs].copy(); p11=A[ys1,xs1].copy()
        i00,i10=dec(px,p10); i01,i11=dec(p01,p11)
        a,b=dec(i00,i01); c,dd=dec(i10,i11)
        A[ys,xs]=a; A[ys,xs1]=b; A[ys1,xs]=c; A[ys1,xs1]=dd
        x0=p2*(nx//p2)
        if nx&p:
            ysel=np.arange(0,ny-p2+1,p2)
            a_,b_=dec(A[ysel,x0],A[ysel+p,x0]); A[ysel,x0]=a_; A[ysel+p,x0]=b_
        y0=p2*(ny//p2)
        if ny&p:
            xsel=np.arange(0,nx-p2+1,p2)
            a_,b_=dec(A[y0,xsel],A[y0,xsel+p]); A[y0,xsel]=a_; A[y0,xsel+p]=b_
        p2=p; p>>=1
    return A

out=np.zeros((H,W,4),np.float32)
for b,o in enumerate(offs):
    y0,sz=struct.unpack('<ii',d[o:o+8]); blk=d[o+8:o+8+sz]
    lines=min(LINES,H-y0)
    mn,mx_=struct.unpack('<HH',blk[:4]); q=4
    bitmap=bytearray(8192)
    if mn<=mx_:
        ln=mx_-mn+1; bitmap[mn:mn+ln]=blk[q:q+ln]; q+=ln
    lut=[0]; 
    for i in range(1,65536):
        if bitmap[i>>3]&(1<<(i&7)): lut.append(i)
    maxValue=len(lut)-1
    lut=np.array(lut+[0]*(65536-len(lut)),np.uint16)
    L,=struct.unpack('<i',blk[q:q+4]); q+=4
    nvals=NCH*SIZE*W*lines
    tmp=huf_uncompress(blk[q:q+L],nvals)
    planes=[]
    for ci in range(NCH):
        base=ci*SIZE*W*lines
        pl=tmp[base:base+SIZE*W*lines].reshape(lines,W*SIZE)
        words=[]
        for j in range(SIZE):
            sub=wav2decode(pl[:,j::SIZE],maxValue)
            words.append(lut[sub.astype(np.uint16)])
        f=(words[0].astype(np.uint32)|(words[1].astype(np.uint32)<<16)).view(np.float32)
        out[y0:y0+lines,:,ci]=f
    print('block',b,'ok',flush=True) if b%4==0 else None
rgb=out[:,:,[3,2,1]]
np.save(OUT,rgb)
print(rgb.min(),rgb.max(),rgb.mean(axis=(0,1)),'alpha',out[:,:,0].min(),out[:,:,0].max())
