using UnityEngine;
using UnityEditor;
using System.IO;

// Çalıştır: OneShot → Create Logo Sprite
// Çıktı: Assets/Resources/LogoOneShot.png
// Beyaz "ONE SHOT" + kırmızı crosshair O'lar, şeffaf arka plan, 1024×256px
public static class CreateLogoSprite
{
    const int W = 1024, H = 256;
    static Color32[] px;

    [MenuItem("OneShot/Create Logo Sprite")]
    static void Create()
    {
        px = new Color32[W * H];
        for (int i = 0; i < px.Length; i++) px[i] = new Color32(0, 0, 0, 0);

        // Renk sabitleri
        Color32 white = new Color32(240, 235, 220, 255);
        Color32 red   = new Color32(200, 30,  0,   255);
        Color32 dim   = new Color32(180, 170, 140, 200); // gölge

        // ─── O N E ───────────────────────────────────────────────────
        int x = 28, y = 40;
        // O (crosshair daire)
        DrawCrosshairO(x, y, 86, 18, red);
        x += 104;

        // N
        DrawRect(x,      y,      18, 176, white);  // sol dikey
        DrawRect(x,      y,      18, 100, dim);    // sol yarı karart (perspektif)
        DrawDiag(x+18,   y,      x+64, y+176, 14, white); // çapraz
        DrawRect(x+64,   y,      18, 176, white);  // sağ dikey
        x += 102;

        // E
        DrawRect(x, y,       18, 176, white); // dikey
        DrawRect(x, y,       92, 18,  white); // üst
        DrawRect(x, y+79,    78, 16,  white); // orta
        DrawRect(x, y+158,   92, 18,  white); // alt
        x += 122;

        // BOŞLUK
        x += 30;

        // S
        DrawS(x, y, 88, 176, white);
        x += 110;

        // H
        DrawRect(x,      y,   18, 176, white); // sol
        DrawRect(x+70,   y,   18, 176, white); // sağ
        DrawRect(x+18,   y+79, 52, 18, white); // orta
        x += 108;

        // O (crosshair daire)
        DrawCrosshairO(x, y, 86, 18, red);
        x += 104;

        // T
        DrawRect(x,      y,      88, 18, white);  // üst yatay
        DrawRect(x+35,   y+18,   18, 158, white); // dikey
        x += 108;

        // Encode ve kaydet
        var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
        tex.SetPixels32(px);
        tex.Apply();

        const string PATH = "Assets/Resources/LogoOneShot.png";
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(PATH)));
        File.WriteAllBytes(PATH, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(PATH);
        var ti = AssetImporter.GetAtPath(PATH) as TextureImporter;
        if (ti != null)
        {
            ti.textureType         = TextureImporterType.Sprite;
            ti.spriteImportMode    = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.alphaSource         = TextureImporterAlphaSource.FromInput;
            ti.isReadable          = true;
            ti.mipmapEnabled       = false;
            ti.maxTextureSize      = 2048;
            ti.textureCompression  = TextureImporterCompression.Uncompressed;
            AssetDatabase.ImportAsset(PATH, ImportAssetOptions.ForceUpdate);
        }
        AssetDatabase.Refresh();
        Debug.Log("[OneShot] Logo sprite oluşturuldu → " + PATH);
    }

    // ── Crosshair dairesi (O harfi) ────────────────────────────────────────
    static void DrawCrosshairO(int ox, int oy, int size, int thick, Color32 col)
    {
        int cx = ox + size / 2, cy = oy + size / 2, r = size / 2;
        // Dış halka
        for (int x = ox; x < ox + size; x++)
        for (int y2 = oy; y2 < oy + size; y2++)
        {
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y2 - cy) * (y2 - cy));
            if (d >= r - thick && d <= r) SP(x, y2, col);
        }
        // Crosshair çizgileri (iç boşluktan merkeze)
        int inner = r - thick - 4;
        int gap   = 10;
        // Üst
        for (int y2 = oy; y2 < cy - gap; y2++) if (y2 >= oy && y2 < oy + size && Mathf.Abs(y2 - cy) <= inner)
            for (int tx = -2; tx <= 2; tx++) SP(cx + tx, y2, col);
        // Alt
        for (int y2 = cy + gap; y2 <= oy + size; y2++) if (y2 < H)
            for (int tx = -2; tx <= 2; tx++) SP(cx + tx, y2, col);
        // Sol
        for (int x = ox; x < cx - gap; x++) if (x >= 0)
            for (int ty = -2; ty <= 2; ty++) SP(x, cy + ty, col);
        // Sağ
        for (int x = cx + gap; x <= ox + size; x++) if (x < W)
            for (int ty = -2; ty <= 2; ty++) SP(x, cy + ty, col);
        // Merkez nokta
        for (int dx = -3; dx <= 3; dx++)
        for (int dy = -3; dy <= 3; dy++)
            if (dx * dx + dy * dy <= 9) SP(cx + dx, cy + dy, col);
    }

    // ── S harfi ─────────────────────────────────────────────────────────────
    static void DrawS(int ox, int oy, int w, int h, Color32 col)
    {
        int t = 18; // çizgi kalınlığı
        DrawRect(ox,       oy,          w,  t, col); // üst
        DrawRect(ox,       oy,          t,  h/2, col); // sol üst
        DrawRect(ox,       oy + h/2-t, w,  t, col); // orta
        DrawRect(ox + w-t, oy + h/2,   t,  h/2, col); // sağ alt
        DrawRect(ox,       oy + h-t,   w,  t, col); // alt
    }

    // ── Çapraz çizgi (N harfi için) ─────────────────────────────────────────
    static void DrawDiag(int x0, int y0, int x1, int y1, int thick, Color32 col)
    {
        int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            int px2 = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
            int py  = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
            for (int dx = -thick/2; dx <= thick/2; dx++)
            for (int dy = -thick/2; dy <= thick/2; dy++)
                SP(px2 + dx, py + dy, col);
        }
    }

    // ── Dikdörtgen doldur ────────────────────────────────────────────────────
    static void DrawRect(int ox, int oy, int w, int h, Color32 col)
    {
        for (int x = ox; x < ox + w; x++)
        for (int y = oy; y < oy + h; y++)
            SP(x, y, col);
    }

    // ── Piksel yaz (sol-üst = 0,0; Unity alt-üst için flip) ────────────────
    static void SP(int x, int y, Color32 col)
    {
        if (x < 0 || y < 0 || x >= W || y >= H) return;
        px[(H - 1 - y) * W + x] = col;
    }
}
