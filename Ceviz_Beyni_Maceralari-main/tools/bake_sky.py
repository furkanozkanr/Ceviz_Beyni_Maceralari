"""EXR(1k) -> oyunun gamma-uzayına pişirilmiş HDR (RGBE .hdr) + arka plan JPG.
Kullanım: python3 -I bake_sky.py hdr.npy OUTDIR   (hdr.npy: exr_piz.py çıktısı, lineer RGB float32 512x1024)"""
import sys, numpy as np
from PIL import Image
src, out = sys.argv[1], sys.argv[2]
c = np.load(src).astype(np.float32)           # lineer sahne radyansı
H, W, _ = c.shape
EXPO = 1.35; SAT = 1.55; SUN_MAX = 5.0

def grade(c):
    c = c*EXPO
    L = (c@np.array([.2126,.7152,.0722],np.float32))[...,None]
    c = np.maximum(L + (c-L)*SAT, 0)                      # lineerde doygunluk
    g = np.where(c<=1, np.power(np.maximum(c,0),1/2.2), 1+np.log(np.maximum(c,1))*0.4545)   # gamma-uzayı, C1 sürekli HDR omuz
    return g
g = grade(c)
# güneş diskini kıs (çift ışık ve parlama olmasın): tepe değeri SUN_MAX
lum = g@np.array([.2126,.7152,.0722],np.float32)
k = np.minimum(1, SUN_MAX/np.maximum(lum,1e-6))[...,None]
g = g*k

# alt yarı: yansıma yüzeyi yerine "bulut denizi" (uçan adalar dünyası için): üst yarının yansıması + ufuk sisine solma
hz = H//2
up = g[:hz]                                              # 0..hz-1 (zenit..ufuk)
haze = np.median(g[hz-14:hz-2].reshape(-1,3),axis=0)       # ufuk sisi rengi
mir = up[::-1].copy()                                    # ufuktan nadire doğru aynalı
t = np.linspace(0,1,hz,dtype=np.float32)[:,None,None]
fade = np.clip(t*1.6,0,1)**1.2
lift = 1.0
from PIL import Image as _I, ImageFilter as _F
def _blur(a,r):
    # x yönünde sarmalı gauss (panorama dikişi görünmesin)
    pad=int(r*3); ap=np.concatenate([a[:,-pad:],a,a[:,:pad]],axis=1)
    im=[_I.fromarray((np.clip(ap[...,i],0,2)/2*65535).astype(np.uint16)).filter(_F.GaussianBlur(r)) if False else None for i in range(3)]
    return None
import cv2
def blur_wrap(a,sx,sy):
    pad=int(sx*3)+1; ap=np.concatenate([a[:,-pad:],a,a[:,:pad]],axis=1)
    b=cv2.GaussianBlur(ap,(0,0),sigmaX=sx,sigmaY=sy)
    return b[:,pad:-pad]
mir_b = blur_wrap(mir,10,5)
mix = np.clip(t*2.2,0,1)**0.8
mir2 = mir*(1-mix)+mir_b*mix
low = mir2*(1-fade)*lift + haze*(fade)
# ufukta yumuşak geçiş (üst ufuk satırı ile)
g2 = np.concatenate([up, low],axis=0)
# ufuk bandı: iki yarı arasındaki süreksizliği yumuşat
for i in range(-10,10):
    r = hz+i; w = 1-abs(i)/10.0
    g2[r] = g2[r]*(1-.5*w) + haze*(.5*w)
g2 = g2.astype(np.float32)
g_vis = g2.copy()

def rgbe_encode(a):
    m = a.max(axis=2)
    out = np.zeros(a.shape[:2]+(4,),np.uint8)
    ok = m>1e-32
    e = np.zeros_like(m); fr = np.zeros_like(m)
    e[ok] = np.floor(np.log2(m[ok]))+1
    sc = np.zeros_like(m); sc[ok] = 256.0/np.power(2.0,e[ok])
    for i in range(3): out[...,i] = np.clip(np.floor(a[...,i]*sc),0,255).astype(np.uint8)
    out[...,3] = np.where(ok, (e+128), 0).astype(np.uint8)
    return out

def write_hdr(path, a):
    h,w,_ = a.shape
    rgbe = rgbe_encode(a)
    with open(path,'wb') as f:
        f.write(b"#?RADIANCE\n# Poly Haven sunflowers_puresky (CC0), oyun gamma-uzayina pisirilmis\nFORMAT=32-bit_rle_rgbe\n\n")
        f.write(("-Y %d +X %d\n"%(h,w)).encode())
        for y in range(h):
            f.write(bytes([2,2,w>>8,w&255]))
            for ch in range(4):
                row = rgbe[y,:,ch]; i=0; buf=bytearray()
                while i<w:
                    # koşu (run) ara
                    j=i
                    while j<w and j-i<127 and row[j]==row[i]: j+=1
                    if j-i>=4:
                        buf += bytes([128+(j-i), row[i]]); i=j
                    else:
                        # literal
                        j=i; 
                        while j<w and j-i<128:
                            # sonraki 4'lü koşu başlıyorsa dur
                            if j+3<w and row[j]==row[j+1]==row[j+2]==row[j+3]: break
                            j+=1
                        if j==i: j=i+1
                        buf += bytes([j-i]) + bytes(row[i:j].tolist()); i=j
                f.write(bytes(buf))

def box2(a):  # 2x2 ortalama
    return (a[0::2,0::2]+a[1::2,0::2]+a[0::2,1::2]+a[1::2,1::2])/4
genv = g2.copy()*1.12; genv[hz:] *= 0.5     # ortam ışığı: +%12 pozlama (eski gradyan ortama denk), alt yarı koyu        # ortam ışığında alt yarı (zemin sıçraması) daha koyu: üstten aydınlatma yönlü kalır
g2 = genv
g512 = box2(g2)
import os
os.makedirs(out,exist_ok=True)
write_hdr(os.path.join(out,'sunflowers_puresky_1k.hdr'), g2)
write_hdr(os.path.join(out,'sunflowers_puresky_512.hdr'), g512)

# LDR arka plan: yumuşak omuz (bulutlar beyaza kırpılmasın)
def ldr(a):
    x = np.maximum(a-.78,0)
    s = np.where(a<=.78, a, .78+.19*(x/(x+.6)))
    return np.clip(s,0,1)
L1 = ldr(g_vis)
Image.fromarray((L1*255+.5).astype(np.uint8)).save(os.path.join(out,'sunflowers_puresky_sky_1k.jpg'),quality=84,optimize=True,progressive=True)
L5 = ldr(box2(g_vis))
Image.fromarray((L5*255+.5).astype(np.uint8)).save(os.path.join(out,'sunflowers_puresky_sky_512.jpg'),quality=84,optimize=True,progressive=True)
np.save(os.path.join(out,'_g2.npy'),g2)
# E_up (cos-ağırlıklı ortalama radyans) – eski ortam haritasıyla kıyas için
def irr(a,nrm):
    h,w,_=a.shape
    th=(np.arange(h)+.5)/h*np.pi; ph=(np.arange(w)+.5)/w*2*np.pi
    sin=np.sin(th)[:,None]; d=np.stack([np.sin(th)[:,None]*np.cos(ph)[None], np.cos(th)[:,None]*np.ones_like(ph)[None], np.sin(th)[:,None]*np.sin(ph)[None]],-1)
    cs=np.clip((d*np.array(nrm)).sum(-1),0,None)
    wgt=cs*sin
    return (a*wgt[...,None]).sum((0,1))/ (wgt.sum())
print('E_up new',irr(g2,[0,1,0]).round(3),'E_side',irr(g2,[1,0,0]).round(3),'E_down',irr(g2,[0,-1,0]).round(3))
for p in ['sunflowers_puresky_1k.hdr','sunflowers_puresky_512.hdr','sunflowers_puresky_sky_1k.jpg','sunflowers_puresky_sky_512.jpg']:
    print(p, os.path.getsize(os.path.join(out,p))//1024,'KB')
