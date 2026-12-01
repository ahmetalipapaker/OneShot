using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

public static class MainMenuSceneSetup
{
    // ── Palet ────────────────────────────────────────────────────────────────
    static readonly Color BG_DARK   = new Color(0.04f, 0.02f, 0.01f);
    static readonly Color BTN_BG    = new Color(0.06f, 0.04f, 0.02f, 0.92f);
    static readonly Color ICON_BG   = new Color(0.05f, 0.03f, 0.01f, 0.80f);
    static readonly Color LABEL_BG  = new Color(0.03f, 0.02f, 0.01f, 1.00f);
    static readonly Color CREAM     = new Color(0.78f, 0.72f, 0.56f);        // stencil ikonlar
    static readonly Color GOLD      = new Color(0.87f, 0.67f, 0.27f);
    static readonly Color GREEN     = new Color(0.25f, 0.82f, 0.35f);
    static readonly Color RED       = new Color(0.80f, 0.13f, 0.00f);
    static readonly Color TEXT_W    = new Color(0.93f, 0.91f, 0.87f);
    static readonly Color TRANS     = new Color(0, 0, 0, 0);

    // Buton boyutları (yatay dikdörtgen — ikon sol, label sağ)
    const float BTN_W     = 270f;
    const float BTN_H     = 88f;
    const float ICON_SIDE = 88f;
    const float BTN_GAP   = 12f;

    [MenuItem("OneShot/Setup Main Menu Scene")]
    static void Setup()
    {
        foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(c.gameObject);
        foreach (var m in Object.FindObjectsByType<MainMenuManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(m.gameObject);

        // ── KAMERA ──────────────────────────────────────────────────────────
        Camera cam = Object.FindAnyObjectByType<Camera>();
        if (cam == null) { cam = new GameObject("Camera").AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>(); }
        cam.backgroundColor = BG_DARK; cam.clearFlags = CameraClearFlags.SolidColor;
        cam.transform.position = new Vector3(0, 0, -10);

        // ── CANVAS ──────────────────────────────────────────────────────────
        var canvasGO = new GameObject("Canvas");
        var canvas   = canvasGO.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler   = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode     = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight  = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        // ── ODA ARKA PLANI (AI görsel) ──────────────────────────────────────
        var bgGO = new GameObject("RoomBackground");
        bgGO.transform.SetParent(canvasGO.transform, false);
        var bgImg = bgGO.AddComponent<Image>(); bgImg.raycastTarget = false;

        const string BG_PATH = "Assets/Resources/MainMenuBG.jpg";
        AssetDatabase.Refresh();
        var ti = AssetImporter.GetAtPath(BG_PATH) as TextureImporter;
        if (ti != null)
        {
            ti.textureType        = TextureImporterType.Sprite;
            ti.spriteImportMode   = SpriteImportMode.Single;
            ti.mipmapEnabled      = false;
            ti.maxTextureSize     = 4096;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            AssetDatabase.ImportAsset(BG_PATH, ImportAssetOptions.ForceUpdate);
        }
        else { Debug.LogWarning("[OneShot] MainMenuBG.jpg bulunamadı: " + BG_PATH); }
        var bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BG_PATH);
        if (bgSprite != null)
        {
            bgImg.sprite          = bgSprite;
            bgImg.color           = Color.white;
            bgImg.type            = Image.Type.Simple;
            bgImg.preserveAspect  = false;
        }
        else
        {
            bgImg.color = TRANS;
            bgGO.AddComponent<CityBackground>(); // görsel bulunamazsa fallback
        }
        Stretch(bgGO.GetComponent<RectTransform>());

        // ── FOG (KOR) ────────────────────────────────────────────────────────
        var fogGO = new GameObject("FogContainer");
        fogGO.transform.SetParent(canvasGO.transform, false);
        var fogBg = fogGO.AddComponent<Image>(); fogBg.color = TRANS; fogBg.raycastTarget = false;
        fogGO.AddComponent<FogEffect>();
        Stretch(fogGO.GetComponent<RectTransform>());

        // ── HUD BARI (üst) ───────────────────────────────────────────────────
        var hudGO  = new GameObject("HUDBar");
        hudGO.transform.SetParent(canvasGO.transform, false);
        var hudImg = hudGO.AddComponent<Image>(); hudImg.color = new Color(0.03f,0.02f,0.01f,0.88f);
        hudImg.raycastTarget = false;
        var hudRT  = hudGO.GetComponent<RectTransform>();
        hudRT.anchorMin = new Vector2(0, 1); hudRT.anchorMax = new Vector2(1, 1);
        hudRT.pivot = new Vector2(0.5f, 1f); hudRT.anchoredPosition = Vector2.zero; hudRT.sizeDelta = new Vector2(0, 72);

        // HUD alt çizgisi
        var lineGO = new GameObject("HUDLine"); lineGO.transform.SetParent(hudGO.transform, false);
        var lineImg = lineGO.AddComponent<Image>(); lineImg.color = new Color(0.20f, 0.20f, 0.20f, 0.5f); lineImg.raycastTarget = false;
        var lineRT  = lineGO.GetComponent<RectTransform>();
        lineRT.anchorMin = new Vector2(0,0); lineRT.anchorMax = new Vector2(1,0);
        lineRT.pivot = new Vector2(0.5f,1f); lineRT.anchoredPosition = Vector2.zero; lineRT.sizeDelta = new Vector2(0, 1);

        // Sol: Para yuvası ($ikon + ÖDEME etiketi + miktar)
        var moneyBG = new GameObject("MoneyPanel"); moneyBG.transform.SetParent(hudGO.transform, false);
        var mbImg = moneyBG.AddComponent<Image>(); mbImg.color = new Color(0.03f, 0.10f, 0.03f, 0.85f); mbImg.raycastTarget = false;
        var mbRT = moneyBG.GetComponent<RectTransform>();
        mbRT.anchorMin = mbRT.anchorMax = new Vector2(1, 0.5f);
        mbRT.pivot = new Vector2(1, 0.5f); mbRT.anchoredPosition = new Vector2(-14, 0); mbRT.sizeDelta = new Vector2(170, 52);

        // $ daire
        var dolGO = new GameObject("DollarCircle"); dolGO.transform.SetParent(moneyBG.transform, false);
        var dolImg = dolGO.AddComponent<Image>(); dolImg.color = new Color(0.06f, 0.18f, 0.06f, 1f); dolImg.raycastTarget = false;
        var dolRT = dolGO.GetComponent<RectTransform>();
        dolRT.anchorMin = dolRT.anchorMax = new Vector2(0, 0.5f);
        dolRT.pivot = new Vector2(0, 0.5f); dolRT.anchoredPosition = new Vector2(7, 0); dolRT.sizeDelta = new Vector2(30, 30);
        var dolTMP = MakeTMP("DollarSign", dolGO.transform);
        dolTMP.text = "$"; dolTMP.fontSize = 16; dolTMP.fontStyle = FontStyles.Bold;
        dolTMP.color = GREEN; dolTMP.alignment = TextAlignmentOptions.Center;
        Stretch(dolTMP.GetComponent<RectTransform>());

        // ÖDEME etiketi
        var odeLabel = MakeTMP("OdemeLabel", moneyBG.transform);
        odeLabel.text = "BAKİYE"; odeLabel.fontSize = 9; odeLabel.characterSpacing = 2;
        odeLabel.color = new Color(0.22f, 0.52f, 0.22f); odeLabel.alignment = TextAlignmentOptions.Left;
        var odeLRT = odeLabel.GetComponent<RectTransform>();
        odeLRT.anchorMin = odeLRT.anchorMax = new Vector2(0, 0.5f);
        odeLRT.pivot = new Vector2(0, 0.5f); odeLRT.anchoredPosition = new Vector2(44, 12); odeLRT.sizeDelta = new Vector2(116, 14);

        // Miktar
        var balTMP = MakeTMP("BalanceText", moneyBG.transform);
        balTMP.text = "$1.250"; balTMP.fontSize = 22; balTMP.fontStyle = FontStyles.Bold;
        balTMP.color = GREEN; balTMP.alignment = TextAlignmentOptions.Left; balTMP.characterSpacing = 1;
        var balRT = balTMP.GetComponent<RectTransform>();
        balRT.anchorMin = balRT.anchorMax = new Vector2(0, 0.5f);
        balRT.pivot = new Vector2(0, 0.5f); balRT.anchoredPosition = new Vector2(44, -9); balRT.sizeDelta = new Vector2(116, 26);

        // Merkez: 6 kırmızı mermi (gerçekçi — 3 parçalı: kovan + kafa + uç)
        var dotImages = new Image[6];
        for (int i = 0; i < 6; i++)
        {
            float bx = -45f + i * 18f;
            Color dimRed = new Color(0.55f, 0.10f, 0.00f);

            // 1. Kovan gövdesi (tracked for color)
            var dGO  = new GameObject($"Bullet{i}"); dGO.transform.SetParent(hudGO.transform, false);
            var dImg = dGO.AddComponent<Image>(); dImg.color = RED; dImg.raycastTarget = false;
            var dRT  = dGO.GetComponent<RectTransform>();
            dRT.anchorMin = dRT.anchorMax = new Vector2(0.5f, 0.5f);
            dRT.pivot = new Vector2(0.5f, 0.5f);
            dRT.anchoredPosition = new Vector2(bx, -6); dRT.sizeDelta = new Vector2(9, 26);
            dotImages[i] = dImg;

            // 2. Primer (kovan tabanı — biraz daha geniş)
            var primerGO = new GameObject($"BulletPrimer{i}"); primerGO.transform.SetParent(hudGO.transform, false);
            var primerImg = primerGO.AddComponent<Image>(); primerImg.color = dimRed; primerImg.raycastTarget = false;
            var primerRT = primerGO.GetComponent<RectTransform>();
            primerRT.anchorMin = primerRT.anchorMax = new Vector2(0.5f, 0.5f);
            primerRT.pivot = new Vector2(0.5f, 0.5f);
            primerRT.anchoredPosition = new Vector2(bx, -20); primerRT.sizeDelta = new Vector2(11, 4);

            // 3. Mermi kafası (kövandan ince)
            var headGO  = new GameObject($"BulletHead{i}"); headGO.transform.SetParent(hudGO.transform, false);
            var headImg = headGO.AddComponent<Image>(); headImg.color = RED; headImg.raycastTarget = false;
            var headRT  = headGO.GetComponent<RectTransform>();
            headRT.anchorMin = headRT.anchorMax = new Vector2(0.5f, 0.5f);
            headRT.pivot = new Vector2(0.5f, 0.5f);
            headRT.anchoredPosition = new Vector2(bx, 11); headRT.sizeDelta = new Vector2(6, 10);

            // 4. Keskin uç (45° döndürülmüş kare — sivri görünüm)
            var tipGO  = new GameObject($"BulletTip{i}"); tipGO.transform.SetParent(hudGO.transform, false);
            var tipImg = tipGO.AddComponent<Image>(); tipImg.color = RED; tipImg.raycastTarget = false;
            var tipRT  = tipGO.GetComponent<RectTransform>();
            tipRT.anchorMin = tipRT.anchorMax = new Vector2(0.5f, 0.5f);
            tipRT.pivot = new Vector2(0.5f, 0.5f);
            tipRT.anchoredPosition = new Vector2(bx, 19); tipRT.sizeDelta = new Vector2(6, 6);
            tipGO.transform.localEulerAngles = new Vector3(0, 0, 45);
        }
        var timerTMP = MakeTMP("TimerText", hudGO.transform);
        timerTMP.text = "+1 CAN: 00:00"; timerTMP.fontSize = 10; timerTMP.fontStyle = FontStyles.Bold;
        timerTMP.color = new Color(0.55f, 0.15f, 0.15f); timerTMP.alignment = TextAlignmentOptions.Center;
        var tmrRT = timerTMP.GetComponent<RectTransform>();
        tmrRT.anchorMin = tmrRT.anchorMax = new Vector2(0.5f, 0.5f);
        tmrRT.pivot = new Vector2(0.5f, 0.5f); tmrRT.anchoredPosition = new Vector2(0, -26); tmrRT.sizeDelta = new Vector2(160, 14);
        timerTMP.gameObject.SetActive(false);

        // ── LOGO ─────────────────────────────────────────────────────────────
        // PNG sprite: Assets/Resources/LogoOneShot.png — şeffaf arka planla kaydet
        // Şu an TMP text kullanıyor; çalışan PNG yüklenince otomatik sprite'a geçer
        const string LOGO_PATH = "Assets/Resources/LogoOneShot.png";
        Sprite logoSprite = null;
        var logoTI = AssetImporter.GetAtPath(LOGO_PATH) as TextureImporter;
        if (logoTI != null)
        {
            logoTI.textureType         = TextureImporterType.Sprite;
            logoTI.spriteImportMode    = SpriteImportMode.Single;
            logoTI.alphaIsTransparency = true;
            logoTI.alphaSource         = TextureImporterAlphaSource.FromInput;
            logoTI.isReadable          = true;
            logoTI.mipmapEnabled       = false;
            AssetDatabase.ImportAsset(LOGO_PATH, ImportAssetOptions.ForceUpdate);
            var candidate = AssetDatabase.LoadAssetAtPath<Sprite>(LOGO_PATH);
            if (candidate != null && candidate.texture != null)
            {
                var pix = candidate.texture.GetPixels32();
                foreach (var px in pix) { if (px.a > 20) { logoSprite = candidate; break; } }
            }
        }
        var logoGO = new GameObject("Logo"); logoGO.transform.SetParent(canvasGO.transform, false);
        var logoRT = logoGO.AddComponent<RectTransform>();
        logoRT.anchorMin = new Vector2(0, 1); logoRT.anchorMax = new Vector2(0, 1);
        logoRT.pivot = new Vector2(0, 1);
        if (logoSprite != null)
        {
            var logoImg = logoGO.AddComponent<Image>();
            logoImg.sprite = logoSprite; logoImg.color = Color.white;
            logoImg.raycastTarget = false; logoImg.preserveAspect = true;
            logoRT.anchoredPosition = new Vector2(12, -9); logoRT.sizeDelta = new Vector2(210, 54);
        }
        else
        {
            var logoTMP = logoGO.AddComponent<TextMeshProUGUI>();
            logoTMP.text = "<color=#FFFFFF>ONE</color> <color=#CC2200>SHOT</color>";
            logoTMP.fontSize = 40; logoTMP.fontStyle = FontStyles.Bold;
            logoTMP.alignment = TextAlignmentOptions.Left;
            logoTMP.characterSpacing = 8; logoTMP.raycastTarget = false;
            logoTMP.textWrappingMode = TextWrappingModes.NoWrap;
            logoTMP.overflowMode = TextOverflowModes.Overflow;
            logoRT.anchoredPosition = new Vector2(12, -9); logoRT.sizeDelta = new Vector2(310, 54);
        }

        // ── 6 İKON BUTONU ───────────────────────────────────────────────────
        string[] btnNames = { "HİKAYE", "KONTRAT", "SİLAH\nGELİŞTİRME", "POLİGON", "MARKET", "AYARLAR" };
        var buttons = new Button[6];

        // Toplam genişlik merkeze hizala
        float totalW = btnNames.Length * BTN_W + (btnNames.Length - 1) * BTN_GAP;
        float startX = -totalW / 2f + BTN_W / 2f;

        var btnContainer = new GameObject("ButtonContainer");
        btnContainer.transform.SetParent(canvasGO.transform, false);
        var bcRT = btnContainer.AddComponent<RectTransform>();
        bcRT.anchorMin = bcRT.anchorMax = new Vector2(0.5f, 0.5f);
        bcRT.pivot = new Vector2(0.5f, 0.5f); bcRT.anchoredPosition = Vector2.zero; bcRT.sizeDelta = new Vector2(totalW, BTN_H);

        for (int i = 0; i < btnNames.Length; i++)
        {
            string safeName = btnNames[i].Replace("\n", "_");
            var btnGO = new GameObject(safeName + "_Btn");
            btnGO.transform.SetParent(btnContainer.transform, false);

            var btnRT = btnGO.AddComponent<RectTransform>();
            btnRT.anchorMin = btnRT.anchorMax = new Vector2(0.5f, 0f);
            btnRT.pivot = new Vector2(0.5f, 0f);
            btnRT.anchoredPosition = new Vector2(startX + i * (BTN_W + BTN_GAP), 0);
            btnRT.sizeDelta = new Vector2(BTN_W, BTN_H);

            // Buton arkaplanı
            var bgI = btnGO.AddComponent<Image>(); bgI.color = BTN_BG;

            // İkon alanı (sol kısım — kare)
            var iconAreaGO = new GameObject("IconArea"); iconAreaGO.transform.SetParent(btnGO.transform, false);
            var iconAreaImg = iconAreaGO.AddComponent<Image>(); iconAreaImg.color = ICON_BG; iconAreaImg.raycastTarget = false;
            var iaRT = iconAreaGO.GetComponent<RectTransform>();
            iaRT.anchorMin = new Vector2(0, 0); iaRT.anchorMax = new Vector2(0, 1);
            iaRT.pivot = new Vector2(0, 0.5f); iaRT.anchoredPosition = Vector2.zero; iaRT.sizeDelta = new Vector2(ICON_SIDE, 0);

            // İkonu çiz
            DrawIcon(iconAreaGO.transform, i, CREAM);

            // Dikey ayırıcı
            var divGO = new GameObject("Divider"); divGO.transform.SetParent(btnGO.transform, false);
            var divImg = divGO.AddComponent<Image>(); divImg.color = new Color(0.3f, 0.3f, 0.3f, 0.4f); divImg.raycastTarget = false;
            var divRT = divGO.GetComponent<RectTransform>();
            divRT.anchorMin = new Vector2(0, 0.1f); divRT.anchorMax = new Vector2(0, 0.9f);
            divRT.pivot = new Vector2(0, 0.5f); divRT.anchoredPosition = new Vector2(ICON_SIDE, 0); divRT.sizeDelta = new Vector2(1, 0);

            // Etiket alanı (sağ kısım)
            var lblGO = new GameObject("LabelBar"); lblGO.transform.SetParent(btnGO.transform, false);
            var lblImg = lblGO.AddComponent<Image>(); lblImg.color = LABEL_BG; lblImg.raycastTarget = false;
            var lbRT = lblGO.GetComponent<RectTransform>();
            lbRT.anchorMin = Vector2.zero; lbRT.anchorMax = Vector2.one;
            lbRT.offsetMin = new Vector2(ICON_SIDE + 1, 0); lbRT.offsetMax = Vector2.zero;

            // Etiket metni
            var lblTMP = MakeTMP(safeName + "_Lbl", lblGO.transform);
            lblTMP.text = btnNames[i]; lblTMP.fontSize = 14; lblTMP.fontStyle = FontStyles.Bold;
            lblTMP.color = TEXT_W; lblTMP.alignment = TextAlignmentOptions.Left;
            lblTMP.characterSpacing = 3;
            lblTMP.textWrappingMode = TextWrappingModes.NoWrap;
            lblTMP.overflowMode = TextOverflowModes.Overflow;
            var lblRT2 = lblTMP.GetComponent<RectTransform>();
            lblRT2.anchorMin = Vector2.zero; lblRT2.anchorMax = Vector2.one;
            lblRT2.offsetMin = new Vector2(14, 0); lblRT2.offsetMax = new Vector2(-6, 0);

            // Hover shimmer
            var shimGO = new GameObject("Shimmer"); shimGO.transform.SetParent(iconAreaGO.transform, false);
            var shimImg = shimGO.AddComponent<Image>(); shimImg.color = new Color(1,1,1,0); shimImg.raycastTarget = false;
            var shimRT = shimGO.GetComponent<RectTransform>();
            shimRT.anchorMin = new Vector2(0.5f, 0); shimRT.anchorMax = new Vector2(0.5f, 1);
            shimRT.pivot = new Vector2(0.5f, 0.5f); shimRT.sizeDelta = new Vector2(50, 0);
            shimRT.localEulerAngles = new Vector3(0, 0, 22f);
            shimGO.SetActive(false);

            // Button bileşeni
            var btn = btnGO.AddComponent<Button>();
            var cb  = btn.colors;
            cb.normalColor      = BTN_BG;
            cb.highlightedColor = new Color(0.11f, 0.07f, 0.03f);
            cb.pressedColor     = new Color(0.04f, 0.02f, 0.01f);
            cb.fadeDuration     = 0.08f;
            btn.colors = cb; btn.targetGraphic = bgI;
            buttons[i] = btn;

            var anim = btnGO.AddComponent<ButtonHoverAnim>();
            anim.accentBar  = null;
            anim.shimmerRT  = shimRT;
            anim.shimmerImg = shimImg;
            anim.idleOffset = i * 1.05f;
        }

        // ── FADE OVERLAY (en sonda = en önde) ───────────────────────────────
        var fadeGO = new GameObject("FadeOverlay");
        fadeGO.transform.SetParent(canvasGO.transform, false);
        fadeGO.AddComponent<Image>().color = Color.black;
        var fadeCG = fadeGO.AddComponent<CanvasGroup>();
        fadeCG.alpha = 1f; fadeCG.blocksRaycasts = false; fadeCG.interactable = false;
        Stretch(fadeGO.GetComponent<RectTransform>());

        // ── MANAGERS ────────────────────────────────────────────────────────
        if (Object.FindAnyObjectByType<LivesManager>() == null)
        {
            var mGO = new GameObject("Managers");
            mGO.AddComponent<LivesManager>();
            mGO.AddComponent<CurrencyManager>();
        }

        // ── MAIN MENU MANAGER ────────────────────────────────────────────────
        var mmGO = new GameObject("MainMenuManager");
        var mm   = mmGO.AddComponent<MainMenuManager>();
        mm.lifeDots      = dotImages;
        mm.timerText     = timerTMP;
        mm.balanceText   = balTMP;
        mm.hikayeButton  = buttons[0];
        mm.kontratButton = buttons[1];
        mm.silahButton   = buttons[2];
        mm.poligonButton = buttons[3];
        mm.marketButton  = buttons[4];
        mm.ayarlarButton = buttons[5];
        mm.fogEffect     = Object.FindAnyObjectByType<FogEffect>();
        mm.fadeOverlay   = fadeCG;

        // ── EVENT SYSTEM ────────────────────────────────────────────────────
        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var esGO = new GameObject("EventSystem");
            esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            esGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
#endif
        }

        EditorUtility.SetDirty(mmGO);
        Debug.Log("[OneShot] Ana Menü kuruldu! Ctrl+S ile kaydet.");
    }

    // ── İkon çizici ─────────────────────────────────────────────────────────
    // Assets/Resources/Icons/ klasöründe btn_hikaye.png vb. varsa sprite kullanır
    static readonly string[] ICON_NAMES = { "btn_hikaye","btn_kontrat","btn_silah","btn_poligon","btn_market","btn_ayarlar" };

    static void DrawIcon(Transform parent, int index, Color c)
    {
        string path = $"Assets/Resources/Icons/{ICON_NAMES[index]}.png";
        var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sp == null) // PNG yoksa .jpg dene
            sp = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Resources/Icons/{ICON_NAMES[index]}.jpg");

        if (sp != null)
        {
            var go = new GameObject("Icon"); go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = sp; img.color = Color.white;
            img.raycastTarget = false; img.preserveAspect = true;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 0f);
            rt.sizeDelta = new Vector2(ICON_SIDE - 12f, ICON_SIDE - 12f);
            return;
        }

        // Sprite yoksa prosedürel fallback
        float cx = 0f, cy = 0f;
        switch (index)
        {
            case 0: DrawHikaye(parent, cx, cy, c);  break;
            case 1: DrawKontrat(parent, cx, cy, c); break;
            case 2: DrawSilah(parent, cx, cy, c);   break;
            case 3: DrawPoligon(parent, cx, cy, c); break;
            case 4: DrawMarket(parent, cx, cy, c);  break;
            case 5: DrawAyarlar(parent, cx, cy, c); break;
        }
    }

    // HİKAYE: iki insan figürü
    static void DrawHikaye(Transform p, float cx, float cy, Color c)
    {
        // Sol figür
        IRect(p, "H_HL", c, cx - 22, cy + 12, 16, 16); // baş
        IRect(p, "H_BL", c, cx - 26, cy - 24, 24, 44); // gövde
        IRect(p, "H_LL", c, cx - 26, cy - 52, 10, 22); // sol bacak
        IRect(p, "H_RL", c, cx - 14, cy - 52, 10, 22); // sağ bacak

        // Sağ figür (biraz büyük)
        IRect(p, "H_HR", c, cx + 10, cy + 16, 18, 18); // baş
        IRect(p, "H_BR", c, cx + 4,  cy - 22, 26, 46); // gövde
        IRect(p, "H_LR", c, cx + 4,  cy - 52, 11, 24); // sol bacak
        IRect(p, "H_RR", c, cx + 18, cy - 52, 11, 24); // sağ bacak
    }

    // KONTRAT: kağıt belgesi
    static void DrawKontrat(Transform p, float cx, float cy, Color c)
    {
        IRect(p, "K_Doc", c, cx - 32, cy - 46, 64, 80); // belge gövdesi

        // Üst köşe katlanma
        var corner = IRect(p, "K_Fold", new Color(c.r * 0.5f, c.g * 0.5f, c.b * 0.5f, c.a),
                           cx + 16, cy + 26, 18, 18);

        // Satırlar (metin simulasyonu)
        for (int i = 0; i < 4; i++)
            IRect(p, $"K_L{i}", new Color(c.r * 0.45f, c.g * 0.45f, c.b * 0.45f, c.a),
                  cx - 24, cy + 12 - i * 14, i == 0 ? 36 : 44, 4);
    }

    // SİLAH GELİŞTİRME: keskin nişancı tüfeği
    static void DrawSilah(Transform p, float cx, float cy, Color c)
    {
        IRect(p, "S_Body",   c, cx - 38, cy - 2,  76, 12); // ana gövde
        IRect(p, "S_Barrel", c, cx + 10, cy,      46,  7); // namlu
        IRect(p, "S_Scope",  c, cx - 18, cy + 10, 44, 14); // dürbün
        IRect(p, "S_SL",     c, cx - 40, cy + 10,  6, 10); // sol lens
        IRect(p, "S_SR",     c, cx + 24, cy + 10,  6, 10); // sağ lens
        IRect(p, "S_Stock",  c, cx - 56, cy - 6,  20, 22); // kundak
        IRect(p, "S_Mag",    c, cx - 12, cy - 14, 12, 18); // şarjör
        IRect(p, "S_Supp",   c, cx + 55, cy - 1,  22, 10); // susturucu
        IRect(p, "S_BipL",   c, cx + 22, cy - 18,  3, 22); // çift ayak sol
        IRect(p, "S_BipR",   c, cx + 30, cy - 18,  3, 22); // çift ayak sağ
    }

    // POLİGON: hedef + nişangah
    static void DrawPoligon(Transform p, float cx, float cy, Color c)
    {
        Color dim = new Color(c.r * 0.6f, c.g * 0.6f, c.b * 0.6f, c.a);
        IRect(p, "P_O3", c,   cx - 44, cy - 44, 88, 88); // dış halka
        IRect(p, "P_I3", ICON_BG, cx - 38, cy - 38, 76, 76); // delik
        IRect(p, "P_O2", c,   cx - 28, cy - 28, 56, 56);
        IRect(p, "P_I2", ICON_BG, cx - 22, cy - 22, 44, 44);
        IRect(p, "P_O1", c,   cx - 12, cy - 12, 24, 24);

        // Nişangah çizgileri
        IRect(p, "P_CH", dim, cx - 50, cy - 2, 100,  3); // yatay
        IRect(p, "P_CV", dim, cx - 2, cy - 50,   3, 100); // dikey
    }

    // MARKET: mağaza ön cephesi
    static void DrawMarket(Transform p, float cx, float cy, Color c)
    {
        IRect(p, "M_Bld",   c, cx - 40, cy - 46, 80, 75); // bina gövdesi
        // Çatı tabelası
        IRect(p, "M_Sign", new Color(c.r*0.6f, c.g*0.6f, c.b*0.6f, c.a), cx-44, cy+22, 88, 20);
        // Kapı
        IRect(p, "M_Door", ICON_BG, cx - 10, cy - 46, 20, 36);
        // Vitrin pencereleri
        IRect(p, "M_W1",   ICON_BG, cx - 38, cy - 6,  22, 22);
        IRect(p, "M_W2",   ICON_BG, cx + 16, cy - 6,  22, 22);
        // Tente çizgisi
        IRect(p, "M_Awning", c, cx - 44, cy + 2, 88, 8);
    }

    // AYARLAR: üç kayan çubuk (ekolayzer/ayar stili)
    static void DrawAyarlar(Transform p, float cx, float cy, Color c)
    {
        Color dim = new Color(c.r * 0.5f, c.g * 0.5f, c.b * 0.5f, c.a);

        // 3 yatay çubuk (farklı uzunluklar)
        float[] widths = { 60f, 40f, 70f };
        float[] thumbX = { 16f, -10f, 28f }; // başparmak konumu
        for (int i = 0; i < 3; i++)
        {
            float y = cy + 28 - i * 26f;
            IRect(p, $"A_T{i}", dim, cx - 42, y - 1, 84, 3);           // iz
            IRect(p, $"A_A{i}", c,   cx - 42, y - 1, widths[i], 3);   // aktif kısım
            IRect(p, $"A_K{i}", c,   cx - 42 + thumbX[i], y - 6, 8, 14); // başparmak
        }
    }

    // ─── Yardımcı: ikon alanında Image dikdörtgeni ──────────────────────────
    static RectTransform IRect(Transform parent, string name, Color color, float x, float y, float w, float h)
    {
        var go  = new GameObject(name); go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>(); img.color = color; img.raycastTarget = false;
        var rt  = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot     = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x + w / 2f, y + h / 2f);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    // ─── Genel yardımcılar ──────────────────────────────────────────────────
    static TextMeshProUGUI MakeTMP(string name, Transform parent)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false);
        var t  = go.AddComponent<TextMeshProUGUI>(); t.raycastTarget = false;
        return t;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}
