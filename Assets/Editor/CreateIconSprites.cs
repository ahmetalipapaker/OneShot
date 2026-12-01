using UnityEngine;
using UnityEditor;
using System.IO;

// Çalıştır: OneShot → Create Icon Sprites
// Çıktı:    Assets/Resources/Icons/btn_*.png  (beyaz stencil, şeffaf arkaplan)
public static class CreateIconSprites
{
    const int W = 256, H = 192;
    static readonly Color32 WH = new Color32(255, 255, 255, 255);
    static readonly Color32 CL = new Color32(0, 0, 0, 0);
    static Texture2D T;

    [MenuItem("OneShot/Create Icon Sprites")]
    static void CreateAll()
    {
        const string DIR = "Assets/Resources/Icons";
        if (!Directory.Exists(DIR)) Directory.CreateDirectory(DIR);

        Build("btn_hikaye",  DrawHikaye);
        Build("btn_kontrat", DrawKontrat);
        Build("btn_silah",   DrawSilah);
        Build("btn_poligon", DrawPoligon);
        Build("btn_market",  DrawMarket);
        Build("btn_ayarlar", DrawAyarlar);

        AssetDatabase.Refresh();
        Debug.Log("[OneShot] 6 ikon PNG oluşturuldu → Assets/Resources/Icons/");
    }

    static void Build(string name, System.Action draw)
    {
        T = new Texture2D(W, H, TextureFormat.RGBA32, false);
        var p = new Color32[W * H]; for (int i = 0; i < p.Length; i++) p[i] = CL;
        T.SetPixels32(p);
        draw();
        T.Apply();
        string path = $"Assets/Resources/Icons/{name}.png";
        File.WriteAllBytes(path, T.EncodeToPNG());
        Object.DestroyImmediate(T);
        AssetDatabase.ImportAsset(path);
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti != null)
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.alphaSource = TextureImporterAlphaSource.FromInput;
            ti.filterMode = FilterMode.Bilinear;
            ti.mipmapEnabled = false;
            ti.maxTextureSize = 512;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
    }

    // ── HİKAYE: iki insan silueti ─────────────────────────────────────────
    static void DrawHikaye()
    {
        DrawPerson(78,  26, 0.82f);  // sol, küçük
        DrawPerson(166, 20, 1.00f);  // sağ, büyük
    }

    static void DrawPerson(int cx, int sy, float s)
    {
        int hs = R(14 * s);  // kafa yarıçapı
        int bw = R(20 * s);  // gövde genişliği
        int bh = R(46 * s);  // gövde yüksekliği
        int aw = R(10 * s);  // kol genişliği
        int ah = R(30 * s);  // kol yüksekliği
        int lw = R(10 * s);  // bacak genişliği
        int lh = R(38 * s);  // bacak yüksekliği
        FC(cx, sy + hs, hs);
        FR(cx - bw/2, sy + hs*2 + 2, bw, bh);
        FR(cx - bw/2 - aw, sy + hs*2 + 4, aw, ah);
        FR(cx + bw/2,       sy + hs*2 + 4, aw, ah);
        FR(cx - bw/2,       sy + hs*2 + bh + 2, lw, lh);
        FR(cx + bw/2 - lw,  sy + hs*2 + bh + 2, lw, lh);
    }

    // ── KONTRAT: köşeli belge ──────────────────────────────────────────────
    static void DrawKontrat()
    {
        int bx = 56, by = 12, bw = 100, bh = 148, fold = 26;
        // Belge gövdesi (köşe kesiği)
        for (int x = bx; x < bx+bw; x++)
        for (int y = by; y < by+bh; y++)
        {
            float dx = x - (bx+bw-fold), dy = y - by;
            bool inFold = x > bx+bw-fold && y < by+fold && dx+dy < fold;
            if (!inFold) SP(x, y, WH);
        }
        // Katlanma üçgeni kenarlığı
        Line(bx+bw-fold, by+fold, bx+bw, by, 2);
        Line(bx+bw-fold, by+fold, bx+bw-fold, by, 2);
        Line(bx+bw-fold, by+fold, bx+bw, by+fold, 2);
        // İç boşluk
        CR(bx+8, by+8, bw-fold-10, bh-16);
        // Metin satırları
        for (int i = 0; i < 6; i++) FR(bx+12, by+18+i*20, i==0?36:70, 6);
        // İmza
        FR(bx+12, by+128, 62, 5);
        // İmza altı çizgi
        FR(bx+12, by+136, 72, 3);
    }

    // ── SİLAH: keskin nişancı tüfeği (yan profil) ─────────────────────────
    static void DrawSilah()
    {
        int cy = H/2;
        // Ana gövde
        FR(26, cy-8, 152, 15);
        // Namlu
        FR(168, cy-5, 58, 10);
        // Susturucu
        FR(224, cy-8, 20, 17);
        // Kundak
        FR(13, cy-13, 20, 30);
        FR(6, cy+5, 16, 14);
        // Dürbün
        FR(66, cy+7, 70, 19);
        FC(72, cy+16, 9);
        FC(130, cy+16, 9);
        // Tetik muhafazası
        FR(106, cy+7, 12, 14);
        // Şarjör
        FR(100, cy-24, 16, 24);
        // Çift ayak
        FR(148, cy-22, 7, 22);
        FR(160, cy-22, 7, 22);
        // Namlu ucu girinti
        FR(218, cy-2, 8, 4);
    }

    // ── POLİGON: hedef ve nişangah ────────────────────────────────────────
    static void DrawPoligon()
    {
        int cx = W/2, cy = H/2;
        Ring(cx, cy, 76, 8);
        Ring(cx, cy, 52, 7);
        Ring(cx, cy, 28, 6);
        FC(cx, cy, 10);
        // Nişangah çizgileri (merkeze boşluk bırakarak)
        int gap = 18;
        FR(cx-3, cy-76+8, 6, 76-gap-8);       // üst
        FR(cx-3, cy+gap,  6, 76-gap-8);        // alt
        FR(cx-76+8, cy-3, 76-gap-8, 6);        // sol
        FR(cx+gap,  cy-3, 76-gap-8, 6);        // sağ
    }

    // ── MARKET: alışveriş çantası ──────────────────────────────────────────
    static void DrawMarket()
    {
        int cx = W/2;
        // Çanta gövdesi (outline)
        int bx = cx-52, by = 48, bw = 104, bh = 108;
        // Çanta dış
        for (int x = bx; x < bx+bw; x++)
        for (int y = by; y < by+bh; y++) SP(x, y, WH);
        // Çanta iç (boşluk)
        CR(bx+9, by+9, bw-18, bh-18);
        // Alt dip çizgisi
        FR(bx, by, bw, 9);
        // Yan duvarlar
        FR(bx, by, 9, bh);
        FR(bx+bw-9, by, 9, bh);
        // Üst şerit
        FR(bx, by+bh-12, bw, 12);
        // Saplar (yay)
        for (int i = 0; i < 3; i++) FR(cx-30+i*4, by-20-i*4, 4, 20+i*4);
        for (int i = 0; i < 3; i++) FR(cx+26-i*4, by-20-i*4, 4, 20+i*4);
        FR(cx-30, by-22, 56, 5);
        // Yıldız / rozet
        FC(cx, by+52, 16);
        CR(cx-10, by+42, 20, 20);
        FC(cx, by+52, 7);
    }

    // ── AYARLAR: dişli çark ────────────────────────────────────────────────
    static void DrawAyarlar()
    {
        int cx = W/2, cy = H/2;
        // Dış dişli halka
        Ring(cx, cy, 66, 11);
        // 8 diş
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            int tx = Mathf.RoundToInt(cx + Mathf.Cos(a) * 66);
            int ty = Mathf.RoundToInt(cy + Mathf.Sin(a) * 66);
            FC(tx, ty, 13);
        }
        // Merkez iç boşluk temizle
        for (int x = cx-65; x <= cx+65; x++)
        for (int y = cy-65; y <= cy+65; y++)
        {
            float d = Mathf.Sqrt((x-cx)*(x-cx)+(y-cy)*(y-cy));
            if (d < 55f) { int ix = x, iy = y; if (ix>=0&&iy>=0&&ix<W&&iy<H) T.SetPixel(ix, iy, CL); }
        }
        // Merkez iç halka
        Ring(cx, cy, 26, 8);
        // Merkez delik
        for (int x = cx-17; x <= cx+17; x++)
        for (int y = cy-17; y <= cy+17; y++)
        {
            float d = Mathf.Sqrt((x-cx)*(x-cx)+(y-cy)*(y-cy));
            if (d <= 17f && x>=0&&y>=0&&x<W&&y<H) T.SetPixel(x, y, CL);
        }
    }

    // ─── Pixel yardımcıları (ekran koordinatı: sol-üst = 0,0) ──────────────
    static int R(float v) => Mathf.RoundToInt(v);
    static void SP(int sx, int sy, Color32 c) { int tx=sx, ty=H-1-sy; if(tx>=0&&ty>=0&&tx<W&&ty<H) T.SetPixel(tx,ty,c); }
    static void FR(int sx, int sy, int w, int h) { for(int x=sx;x<sx+w;x++) for(int y=sy;y<sy+h;y++) SP(x,y,WH); }
    static void CR(int sx, int sy, int w, int h) { for(int x=sx;x<sx+w;x++) for(int y=sy;y<sy+h;y++) SP(x,y,CL); }
    static void FC(int sx, int sy, int r) { for(int x=sx-r;x<=sx+r;x++) for(int y=sy-r;y<=sy+r;y++) if((x-sx)*(x-sx)+(y-sy)*(y-sy)<=r*r) SP(x,y,WH); }
    static void Ring(int sx, int sy, int r, int t)
    {
        int rO=r, rI=r-t;
        for(int x=sx-rO;x<=sx+rO;x++) for(int y=sy-rO;y<=sy+rO;y++)
        { float d=Mathf.Sqrt((x-sx)*(x-sx)+(y-sy)*(y-sy)); if(d>=rI&&d<=rO) SP(x,y,WH); }
    }
    static void Line(int x0,int y0,int x1,int y1,int t)
    {
        int dx=Mathf.Abs(x1-x0),dy=Mathf.Abs(y1-y0),sx=x0<x1?1:-1,sy2=y0<y1?1:-1,err=dx-dy;
        while(true){ for(int ox=-t;ox<=t;ox++) for(int oy=-t;oy<=t;oy++) SP(x0+ox,y0+oy,WH);
            if(x0==x1&&y0==y1)break; int e2=2*err; if(e2>-dy){err-=dy;x0+=sx;} if(e2<dx){err+=dx;y0+=sy2;} }
    }
}
