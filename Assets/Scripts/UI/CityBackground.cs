using UnityEngine;
using UnityEngine.UI;

// Birinci şahıs perspektif: koltukta oturuyoruz, önde masa+tüfek, pencereden gece şehri
public class CityBackground : MonoBehaviour
{
    // Palet
    static readonly Color WALL_D    = new Color(0.05f, 0.03f, 0.02f);
    static readonly Color WALL_L    = new Color(0.07f, 0.05f, 0.03f);
    static readonly Color WIN_FRAME = new Color(0.13f, 0.09f, 0.04f);
    static readonly Color WIN_SILL  = new Color(0.19f, 0.13f, 0.06f);
    static readonly Color NIGHT_SKY = new Color(0.04f, 0.04f, 0.11f);
    static readonly Color BLDG_FAR  = new Color(0.05f, 0.06f, 0.10f);
    static readonly Color BLDG_NEAR = new Color(0.02f, 0.02f, 0.05f);
    static readonly Color WIN_LIT   = new Color(0.92f, 0.74f, 0.28f);
    static readonly Color WIN_DIM   = new Color(0.30f, 0.15f, 0.04f);
    static readonly Color DESK_C    = new Color(0.11f, 0.07f, 0.03f);
    static readonly Color DESK_EDGE = new Color(0.24f, 0.16f, 0.07f);
    static readonly Color DESK_BODY = new Color(0.07f, 0.05f, 0.02f);
    static readonly Color RIFLE_D   = new Color(0.13f, 0.09f, 0.04f);
    static readonly Color RIFLE_L   = new Color(0.27f, 0.18f, 0.09f);
    static readonly Color ARMREST   = new Color(0.10f, 0.07f, 0.03f);

    // Pencere sabitleri (canvas koordinatları: merkez=(0,0), y alttan)
    const float WW  = 1440f;   // pencere genişliği
    const float WH  = 520f;    // pencere yüksekliği
    const float WCY = 670f;    // pencere merkez y (alttan)
    const float WCX = 0f;      // pencere merkez x (canvas merkezinden)
    const float WBY = WCY - WH / 2f;   // pencere alt sınır = 410
    const float WTY = WCY + WH / 2f;   // pencere üst sınır = 930

    static int _uid = 0; // benzersiz isimler için

    void Awake() => Build();

    void Build()
    {
        _uid = 0;

        // ── 1. Arka duvar (tam ekran) ──────────────────────────────────────
        Fill("Wall", WALL_D);

        // ── 2. Gece gökyüzü (pencere alanı) ──────────────────────────────
        C("Sky",       NIGHT_SKY, WCX, WCY, WW, WH);
        // Ufuk parıltısı (kırmızımsı ışık kirliliği)
        C("SkyGlow",   new Color(0.22f, 0.07f, 0.02f, 0.45f), WCX, WBY + 60, WW, 120);
        // Gökyüzü üst kısmı (biraz daha koyu mavi)
        C("SkyTop",    new Color(0.02f, 0.02f, 0.08f, 0.55f), WCX, WTY - 80, WW, 160);
        // Ay (sağ üstte)
        C("Moon",      new Color(0.88f, 0.62f, 0.22f, 0.80f), WCX + 560,  WTY - 95,  70,  70);
        C("MoonHalo",  new Color(0.75f, 0.42f, 0.08f, 0.14f), WCX + 560,  WTY - 95, 170, 170);

        // ── 3. Uzak bina katmanı ──────────────────────────────────────────
        FarBuildings();

        // ── 4. Yakın bina katmanı ─────────────────────────────────────────
        NearBuildings();

        // ── 5. Pencere çerçevesi + çıtalar ───────────────────────────────
        WindowFrame();

        // ── 6. Pencere dışı duvar overlay'leri ───────────────────────────
        // Tavan (üst)
        Panel("WallTop",   WALL_D,  0, 1, 1, 1,  0.5f, 1f,  0, 0, 0, 1080 - WTY + 18);
        // Pencere altı duvar
        Panel("WallBot",   WALL_L,  0, 0, 1, 0,  0.5f, 0f,  0, 0, 0, WBY);
        // Sol duvar
        Panel("WallLeft",  WALL_D,  0, 0, 0, 1,  0f,   0.5f, 0, 0, (1920 - WW) / 2 - 8, 0);
        // Sağ duvar
        Panel("WallRight", WALL_D,  1, 0, 1, 1,  1f,   0.5f, 0, 0, (1920 - WW) / 2 - 8, 0);

        // ── 7. Pencere eşiği (sill) ───────────────────────────────────────
        C("WinSill",     WIN_SILL, WCX, WBY - 20, WW + 50, 32);
        C("WinSillEdge", DESK_EDGE, WCX, WBY - 38, WW + 50, 8);

        // ── 8. Masa ───────────────────────────────────────────────────────
        Desk();

        // ── 9. Tüfek ──────────────────────────────────────────────────────
        Rifle();

        // ── 10. Koltuk kolçakları (1. şahıs hissi) ───────────────────────
        Armrests();

        // ── 11. Atmosfer / vinyetler ──────────────────────────────────────
        Atmosphere();
    }

    // ─────────────────────────────────────────────────────────────────────────

    void FarBuildings()
    {
        // (x, h, w) — x = WCX'ten offset
        var bs = new (float x, float h, float w)[] {
            (-670,185,68), (-600,255,88), (-505,168,64), (-430,315,78), (-335,208,92),
            (-225,270,68), (-145,188,58), (-78,335,86),  (24,215,72),   (115,290,68),
            (210,175,92),  (320,310,78),  (420,228,68),  (512,275,86),  (608,190,76)
        };
        foreach (var b in bs)
        {
            if (WCX + b.x < -(WW / 2 + b.w) || WCX + b.x > WW / 2 + b.w) continue;
            C($"BF{_uid++}", BLDG_FAR, WCX + b.x, WBY + b.h / 2f, b.w, b.h);
            WindowLights(WCX + b.x, WBY, b.w, b.h, WIN_DIM, 4, 3);
        }
    }

    void NearBuildings()
    {
        var bs = new (float x, float h, float w)[] {
            (-715,335,125), (-562,460,108), (-432,375,152), (-262,515,115),
            (-125,390,96),  (-12, 475,135), (148, 355,115), (288, 520,145),
            (458, 435,106), (592, 375,125), (728, 495,115)
        };
        foreach (var b in bs)
        {
            C($"BN{_uid++}", BLDG_NEAR, WCX + b.x, WBY + b.h / 2f, b.w, b.h);
            WindowLights(WCX + b.x, WBY, b.w, b.h, WIN_LIT, 6, 4);
        }
    }

    void WindowLights(float bx, float baseY, float bw, float bh, Color lit, int cols, int rows)
    {
        float wW = 6f, wH = 4f;
        float gX = (bw - cols * wW) / (cols + 1);
        float gY = (bh - rows * wH) / (rows + 1);
        for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
        {
            if (Random.value > 0.55f) continue;
            float wx = bx - bw / 2f + gX * (c + 1) + wW * c + wW / 2f;
            float wy = baseY + gY * (r + 1) + wH * r + wH / 2f;
            bool dim = Random.value > 0.4f;
            Color col = dim ? new Color(lit.r * 0.35f, lit.g * 0.35f, lit.b * 0.35f, lit.a) : lit;
            C($"WL{_uid++}", col, wx, wy, wW, wH);
        }
    }

    void WindowFrame()
    {
        const float ft = 14f;
        Color f = WIN_FRAME;
        C("WFTop", f, WCX,             WTY + ft / 2f,          WW + ft * 2, ft);
        C("WFBot", f, WCX,             WBY - ft / 2f,          WW + ft * 2, ft);
        C("WFL",   f, WCX - WW / 2f - ft / 2f, WCY,           ft, WH + ft * 2);
        C("WFR",   f, WCX + WW / 2f + ft / 2f, WCY,           ft, WH + ft * 2);
        // Dikey çıtalar (3 panel)
        C("WFV1",  f, WCX - WW / 3f,  WCY,  10, WH);
        C("WFV2",  f, WCX + WW / 3f,  WCY,  10, WH);
        // Yatay çıta (alt panel)
        C("WFH",   f, WCX,  WCY - WH * 0.12f, WW, 10);
    }

    void Desk()
    {
        // Masa yüzeyi: y=220 (alttan), tam genişlik
        C("DeskSurface", DESK_C,    WCX, 222, 2000, 24);
        C("DeskEdge",    DESK_EDGE, WCX, 234, 2000, 5);
        // Masa ön yüzü (y=0-220)
        C("DeskBody",    DESK_BODY, WCX,  95, 2000, 190);
        // Ahşap tahıl çizgileri
        for (int i = 0; i < 4; i++)
            C($"DeskGrain{i}", new Color(0.06f,0.04f,0.015f,0.5f), WCX, 85 + i * 44f, 2000, 2);

        // Masa nesneleri
        // Kağıt yığını (sol)
        C("Papers",  new Color(0.21f,0.18f,0.13f,0.9f), -580, 236, 125, 68);
        for (int i = 0; i < 4; i++)
            C($"PaperL{i}", new Color(0.12f,0.09f,0.07f), -580, 244 + i * 12, 95, 3);
        // Kupa
        C("Cup",    new Color(0.12f,0.08f,0.04f,0.95f), -760, 233, 24, 52);
        C("CupRim", DESK_EDGE,                           -760, 258, 28,  5);
        // Taktik el feneri (sağ)
        C("Torch",  new Color(0.15f,0.10f,0.05f), 680, 232, 105, 22);
        C("TorchH", RIFLE_L,                       715, 232,  16, 22);
        // Masa lambası (sol kenar)
        C("LampPole",  new Color(0.14f,0.09f,0.04f), -860, 320, 7, 200);
        C("LampShade", new Color(0.18f,0.12f,0.05f), -860, 418, 60, 24);
    }

    void Rifle()
    {
        float cy = 268f; // masa yüzeyinden biraz yukarıda
        // Tüfek: uzun, yatay, ekran ortasında
        C("RBody",    RIFLE_D,  -55, cy,       660, 17);   // ana gövde
        C("RBarrel",  RIFLE_L,  300, cy + 3,   360,  9);   // namlu
        C("RScope",   RIFLE_D,  -55, cy + 17,  188, 24);   // dürbün
        C("RScopeL",  RIFLE_L, -148, cy + 29,   10, 16);   // lens sol
        C("RScopeR",  RIFLE_L,  138, cy + 29,   10, 16);   // lens sağ
        C("RStock",   RIFLE_D, -398, cy - 2,    90, 40);   // kundak
        C("RMag",     RIFLE_D,  -82, cy - 12,   23, 30);   // şarjör
        C("RSupp",    RIFLE_D,  620, cy + 3,    95, 18);   // susturucu
        C("RBipL",    RIFLE_D,  162, cy - 8,     5, 32);   // çift ayak sol
        C("RBipR",    RIFLE_D,  195, cy - 8,     5, 32);   // çift ayak sağ
        C("RPicket",  RIFLE_D,  -50, cy - 8,    22, 12);   // ray/picatinny
        // Tüfek gölgesi
        C("RShadow", new Color(0, 0, 0, 0.38f), -40, cy - 12, 680, 14);
    }

    void Armrests()
    {
        // Sol kolçak — alt sol köşe
        Panel("ArmL",    ARMREST,                        0,0,0,0, 0f,0f,  0,   0, 195, 150);
        Panel("ArmLTop", DESK_EDGE,                      0,0,0,0, 0f,0f,  0, 143, 195,   8);
        Panel("ArmLIn",  new Color(0.07f,0.05f,0.02f),  0,0,0,0, 0f,0f, 188,  0,  12, 150);
        // Sağ kolçak — alt sağ köşe
        Panel("ArmR",    ARMREST,                        1,0,1,0, 1f,0f,  0,   0, 195, 150);
        Panel("ArmRTop", DESK_EDGE,                      1,0,1,0, 1f,0f,  0, 143, 195,   8);
        Panel("ArmRIn",  new Color(0.07f,0.05f,0.02f),  1,0,1,0, 1f,0f,-187,  0,  12, 150);
    }

    void Atmosphere()
    {
        // Sıcak lamba parıltısı (sol)
        Panel("LampGlow", new Color(0.65f, 0.42f, 0.08f, 0.20f), 0,0,0,0, 0f,0f, 0, 160, 380, 360);
        // Pencereden gelen soğuk mavi ışık yansıması (masaya)
        C("CoolReflect", new Color(0.05f, 0.07f, 0.18f, 0.18f), WCX, 235, WW * 0.7f, 180);
        // Vinyetler
        Panel("VigTop",   new Color(0,0,0,0.92f), 0,1,1,1, 0.5f,1f,  0, 0, 0, 140);
        Panel("VigLeft",  new Color(0,0,0,0.58f), 0,0,0,1, 0f,0.5f,  0, 0, 200, 0);
        Panel("VigRight", new Color(0,0,0,0.48f), 1,0,1,1, 1f,0.5f,  0, 0, 170, 0);
        Panel("VigBot",   new Color(0,0,0,0.32f), 0,0,1,0, 0.5f,0f,  0, 0, 0,  95);
    }

    // ─── Yardımcılar ──────────────────────────────────────────────────────────

    // Bottom-center anchor, pivot center — (cx,cy) alttan merkez
    RectTransform C(string n, Color col, float cx, float cy, float w, float h)
    {
        var go  = Make(n, col);
        var rt  = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(cx, cy);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    // Anchor+pivot ile kenar hizalı panel
    RectTransform Panel(string n, Color col,
        float anX0, float anY0, float anX1, float anY1,
        float pvX, float pvY, float ax, float ay, float sw, float sh)
    {
        var go  = Make(n, col);
        var rt  = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(anX0, anY0);
        rt.anchorMax = new Vector2(anX1, anY1);
        rt.pivot = new Vector2(pvX, pvY);
        rt.anchoredPosition = new Vector2(ax, ay);
        rt.sizeDelta = new Vector2(sw, sh);
        return rt;
    }

    // Tam ekran doldur
    void Fill(string n, Color col)
    {
        var go = Make(n, col);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    GameObject Make(string n, Color col)
    {
        var go  = new GameObject(n);
        go.transform.SetParent(transform, false);
        var img = go.AddComponent<Image>();
        img.color = col; img.raycastTarget = false;
        return go;
    }
}
