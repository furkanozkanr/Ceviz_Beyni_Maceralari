"""Poly Haven doku setlerini oyun için hazırlar: 1k (1024) ve 2k (2048) POT jpg. Kullanım: python3 -I prep_textures.py ATT_DIR OUT_ASSETS_TEXTURES"""
import sys, os, numpy as np
from PIL import Image
att, out = sys.argv[1], sys.argv[2]
SETS = {
 'cobblestone_floor_03': {'diff':'b2117e90','nor_gl':'1e21519c','rough':'cd6fe67f'},
 'castle_wall_varriation': {'diff':'3df0fb2d','nor_gl':'d707a836','rough':'90ffd446'},
}
for name,files in SETS.items():
    d=os.path.join(out,name); os.makedirs(d,exist_ok=True)
    for kind,idh in files.items():
        im=Image.open(os.path.join(att,idh+'-image.jpg')).convert('RGB')
        for tag,sz in ((('1k',1024),('2k',2048)) if name.startswith('cobblestone') else (('1k',1024),)):   # dar korkuluk şeridi için 1k yeterli (2k gereksiz bellek/indirme)
            r=im.resize((sz,sz),Image.LANCZOS)
            path=os.path.join(d,'%s_%s_%s.jpg'%(name,kind,tag))
            if kind=='rough':
                a=np.asarray(r,np.float32)[...,0]/255
                if name.startswith('cobblestone'):
                    # kuru kaldırım taşı haritası ~0.99'a yakın (neredeyse tek tonlu): taş yüzü/derz farkını açar,
                    # böylece ıslak temada taş yüzleri parlar, derzler mat kalır
                    a=0.38+0.62*np.clip((a-0.90)/0.10,0,1)
                r=Image.fromarray((a*255+.5).astype(np.uint8),'L')
                from PIL import ImageFilter
                r=r.filter(ImageFilter.GaussianBlur(.7 if tag=='1k' else 1.2))   # jpg gürültüsünü sil: daha küçük dosya, titreme azalır
                r.save(path,quality=80,optimize=True,progressive=True)
            elif kind=='nor_gl':
                r.save(path,quality=86,optimize=True,progressive=True,subsampling=0)   # normal harita: renk altörnekleme yok
            else:
                r.save(path,quality=84,optimize=True,progressive=True)
            print(path, os.path.getsize(path)//1024,'KB')
