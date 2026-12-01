using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

public static class IntroSceneSetup
{
    [MenuItem("OneShot/Setup Intro Scene")]
    static void Setup()
    {
        TMP_FontAsset orbitron = LoadGameFont();

        // Mevcut Canvas ve IntroManager'ı temizle
        var canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var c in canvases) Object.DestroyImmediate(c.gameObject);
        var managers = Object.FindObjectsByType<IntroManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var m in managers) Object.DestroyImmediate(m.gameObject);

        // --- CAMERA ---
        Camera cam = Object.FindAnyObjectByType<Camera>();
        if (cam == null)
        {
            cam = new GameObject("Camera").AddComponent<Camera>();
            cam.gameObject.AddComponent<AudioListener>();
        }
        cam.backgroundColor = new Color(0.02f, 0f, 0f); // koyu kırmızı — pure black yerine
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.transform.position = new Vector3(0, 0, -10);

        // --- CANVAS ---
        GameObject canvasGO = new GameObject("Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        canvasGO.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.GetComponent<CanvasScaler>().screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        canvasGO.GetComponent<CanvasScaler>().matchWidthOrHeight = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        // --- DAĞ SİLÜETİ (en arkada — her şeyden önce eklenir ki hiçbir
        // metnin/ikonun üstüne binmesin; duman efektinin yerine) ---
        var mountainGO = new GameObject("MountainBackground");
        mountainGO.transform.SetParent(canvasGO.transform, false);
        var mountainImg = mountainGO.AddComponent<Image>();
        mountainImg.sprite = LoadImageSprite("Assets/Resources/dag.jpg");
        mountainImg.raycastTarget = false;
        // Sabit koyu ton — vinyet efekti sadece drama anından sonra devreye
        // girdiği için dürbün ekranında daha açık görünüyordu, tüm
        // sahnelerde aynı (ve daha koyu) dursun diye burada koyulaştırıyoruz.
        mountainImg.color = new Color(0.4f, 0.4f, 0.4f, 1f);
        var mountainRT = mountainGO.GetComponent<RectTransform>();
        // Tam genişlik + ekranın alt yarısı kadar yükseklik, oran korumadan
        // esnetiliyor (preserveAspect ile dar kutuya sıkışıp küçülüyordu).
        mountainRT.anchorMin = new Vector2(0f, 0f);
        mountainRT.anchorMax = new Vector2(1f, 0.5f);
        mountainRT.offsetMin = Vector2.zero;
        mountainRT.offsetMax = Vector2.zero;

        // --- ORIENTATION PANEL ---
        GameObject orientPanel = new GameObject("OrientationPanel");
        orientPanel.transform.SetParent(canvasGO.transform, false);
        RectTransform orientRT = orientPanel.AddComponent<RectTransform>();
        SetStretch(orientRT);

        // Phone Icon — ekranın üst yarısında ortalı. Yatay duran, gerçekçi
        // (koyu gövde + gri çerçeve) telefon ikonu, kırmızı/ok yok.
        GameObject phoneIconGO = new GameObject("PhoneIcon");
        phoneIconGO.transform.SetParent(orientPanel.transform, false);
        RectTransform phoneIconRT = phoneIconGO.AddComponent<RectTransform>();
        phoneIconRT.anchorMin = new Vector2(0.5f, 0.55f);
        phoneIconRT.anchorMax = new Vector2(0.5f, 0.55f);
        phoneIconRT.pivot     = new Vector2(0.5f, 0.5f);
        phoneIconRT.anchoredPosition = Vector2.zero;
        phoneIconRT.sizeDelta = new Vector2(150f, 110f);

        Image phoneIconImg = phoneIconGO.AddComponent<Image>();
        phoneIconImg.sprite = LoadImageSprite("Assets/Textures/Icons/phone_rotate.png");
        phoneIconImg.preserveAspect = true;

        // Orientation Text (ikonun altında)
        GameObject orientTextGO = new GameObject("OrientationText");
        orientTextGO.transform.SetParent(orientPanel.transform, false);
        TextMeshProUGUI orientText = orientTextGO.AddComponent<TextMeshProUGUI>();
        orientText.text = "";
        orientText.fontSize = 38;
        orientText.alignment = TextAlignmentOptions.Center;
        orientText.color = new Color(0.96f, 0.94f, 0.88f, 1f); // kırık beyaz / hafif krem
        orientText.textWrappingMode = TextWrappingModes.Normal;
        orientText.overflowMode = TextOverflowModes.Overflow;
        orientText.characterSpacing = 4f;
        orientText.wordSpacing = 14f;
        orientText.lineSpacing = 8f;
        if (orbitron != null) orientText.font = orbitron;
        RectTransform orientTextRT = orientTextGO.GetComponent<RectTransform>();
        orientTextRT.anchorMin = new Vector2(0.05f, 0.08f);
        orientTextRT.anchorMax = new Vector2(0.95f, 0.46f);
        orientTextRT.offsetMin = Vector2.zero;
        orientTextRT.offsetMax = Vector2.zero;

        // --- FOG CONTAINER ---
        GameObject fogGO = new GameObject("FogContainer");
        fogGO.transform.SetParent(canvasGO.transform, false);
        // Image ekleyerek RectTransform'u otomatik oluştur, sonra seffaf yap
        Image fogBg = fogGO.AddComponent<Image>();
        fogBg.color = new Color(0, 0, 0, 0);
        fogBg.raycastTarget = false;
        FogEffect fog = fogGO.AddComponent<FogEffect>();
        RectTransform fogRT = fogGO.GetComponent<RectTransform>();
        SetStretch(fogRT);

        // --- GAME TITLE: ONE SHOT ---
        GameObject gameTitleGO = new GameObject("GameTitleText");
        gameTitleGO.transform.SetParent(canvasGO.transform, false);
        TextMeshProUGUI gameTitle = gameTitleGO.AddComponent<TextMeshProUGUI>();
        gameTitle.text = "ONE SHOT";
        gameTitle.fontSize = 120;
        gameTitle.alignment = TextAlignmentOptions.Center;
        gameTitle.color = new Color(0.96f, 0.94f, 0.88f, 1f);
        gameTitle.textWrappingMode = TextWrappingModes.NoWrap;
        gameTitle.overflowMode = TextOverflowModes.Overflow;
        if (orbitron != null) gameTitle.font = orbitron;
        RectTransform gameTitleRT = gameTitleGO.GetComponent<RectTransform>();
        SetStretch(gameTitleRT);

        // --- CODE TEXT ---
        GameObject codeTextGO = new GameObject("CodeText");
        codeTextGO.transform.SetParent(canvasGO.transform, false);
        TextMeshProUGUI codeText = codeTextGO.AddComponent<TextMeshProUGUI>();
        codeText.text = "";
        codeText.fontSize = 80;
        codeText.alignment = TextAlignmentOptions.Center;
        codeText.color = new Color(0.96f, 0.94f, 0.88f, 1f);
        codeText.textWrappingMode = TextWrappingModes.NoWrap;
        codeText.overflowMode = TextOverflowModes.Overflow;
        if (orbitron != null) codeText.font = orbitron;
        RectTransform codeRT = codeTextGO.GetComponent<RectTransform>();
        SetStretch(codeRT);

        // --- DRAMA TEXT (dramatik giriş cümlesi) ---
        GameObject dramaGO = new GameObject("DramaText");
        dramaGO.transform.SetParent(canvasGO.transform, false);
        TextMeshProUGUI dramaText = dramaGO.AddComponent<TextMeshProUGUI>();
        dramaText.text = "";
        dramaText.fontSize = 52;
        dramaText.alignment = TextAlignmentOptions.Center;
        dramaText.color = new Color(0.96f, 0.94f, 0.88f, 1f);
        dramaText.textWrappingMode = TextWrappingModes.Normal;
        dramaText.overflowMode = TextOverflowModes.Overflow;
        dramaText.characterSpacing = 3f;
        dramaText.lineSpacing = 12f;
        if (orbitron != null) dramaText.font = orbitron;
        RectTransform dramaRT = dramaGO.GetComponent<RectTransform>();
        SetStretch(dramaRT);

        // --- VIGNETTE ---
        GameObject vigGO = new GameObject("Vignette");
        vigGO.transform.SetParent(canvasGO.transform, false);
        Image vigImg = vigGO.AddComponent<Image>();
        vigImg.color = new Color(0, 0, 0, 0.7f);
        vigGO.AddComponent<CanvasGroup>().alpha = 0f;
        vigGO.GetComponent<CanvasGroup>().blocksRaycasts = false;
        vigGO.GetComponent<CanvasGroup>().interactable = false;
        RectTransform vigRT = vigGO.GetComponent<RectTransform>();
        SetStretch(vigRT);

        // --- FADE OVERLAY (EN SONDA = EN ÖNDE) ---
        GameObject fadeGO = new GameObject("FadeOverlay");
        fadeGO.transform.SetParent(canvasGO.transform, false);
        Image fadeImg = fadeGO.AddComponent<Image>();
        fadeImg.color = Color.black;
        CanvasGroup fadeCG = fadeGO.AddComponent<CanvasGroup>();
        fadeCG.alpha = 1f;
        fadeCG.blocksRaycasts = false;
        fadeCG.interactable = false;
        RectTransform fadeRT = fadeGO.GetComponent<RectTransform>();
        SetStretch(fadeRT);

        // --- INTRO MANAGER ---
        GameObject imGO = new GameObject("IntroManager");
        IntroManager im = imGO.AddComponent<IntroManager>();
        AudioSource audio = imGO.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.loop = false;

        // Referansları bağla
        im.orientationPanel   = orientPanel;
        im.phoneIcon          = phoneIconRT;
        im.orientationText    = orientText;
        im.fogEffect          = fog;
        im.gameTitleText      = gameTitle;
        im.codeText           = codeText;
        im.fadeOverlay        = fadeCG;
        im.vignetteOverlay    = vigGO.GetComponent<CanvasGroup>();
        im.musicSource        = audio;
        im.dramaText          = dramaText;

        // EventSystem
        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
#endif
        }

        EditorUtility.SetDirty(imGO);
        Debug.Log("[OneShot] Intro Scene kuruldu! Kaydetmeyi unutma: Ctrl+S");
    }

    static TMP_FontAsset LoadGameFont()
    {
        const string sdfPath = "Assets/Fonts/BlackOpsOne SDF.asset";

        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(sdfPath);
        if (existing != null && existing.characterTable != null && existing.characterTable.Count > 50)
            return existing;

        if (existing != null) AssetDatabase.DeleteAsset(sdfPath);

        const string ttfPath = "Assets/Fonts/BlackOpsOne-Regular.ttf";
        // ForceSynchronousImport — worker process import'u bitirmeden FontEngine
        // çalışırsa glyph verisi boş kalıyor (her karakter "eksik" çıkıyordu).
        AssetDatabase.ImportAsset(ttfPath, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        var ttf = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
        if (ttf == null) { Debug.LogWarning("[OneShot] BlackOpsOne-Regular.ttf bulunamadı"); return null; }

        // Font face'i explicit yükle — CreateFontAsset sonrası unload olabilir
        var loadErr = UnityEngine.TextCore.LowLevel.FontEngine.LoadFontFace(ttf, 48);
        if (loadErr != UnityEngine.TextCore.LowLevel.FontEngineError.Success)
        { Debug.LogWarning($"[OneShot] FontEngine.LoadFontFace hata: {loadErr}"); return null; }

        // Dynamic — Static modda oluşturulduktan sonra TryAddCharacters ile
        // karakter eklemek sessizce başarısız olur (hepsi "eksik" çıkar).
        var fa = TMP_FontAsset.CreateFontAsset(
            ttf, 48, 5,
            UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,
            1024, 1024,
            AtlasPopulationMode.Dynamic, true);

        if (fa == null) { Debug.LogWarning("[OneShot] CreateFontAsset başarısız"); return null; }

        // Font face'i tekrar yükle (CreateFontAsset unload etmiş olabilir)
        UnityEngine.TextCore.LowLevel.FontEngine.LoadFontFace(ttf, 48);

        string missingChars;
        fa.TryAddCharacters(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz" +
            "0123456789 !@#$%^&*?.,;:'\"_-+=" +
            "ĞğİıÖöŞşÜüÇç", out missingChars);

        if (!string.IsNullOrEmpty(missingChars))
            Debug.LogWarning($"[OneShot] Eksik karakterler: {missingChars}");
        else
            Debug.Log($"[OneShot] Tüm karakterler atlas'a eklendi ({fa.characterTable.Count} adet)");

        fa.name = "BlackOpsOne SDF";
        AssetDatabase.CreateAsset(fa, sdfPath);

        foreach (var tex in fa.atlasTextures)
            if (tex != null) { tex.name = "Atlas"; AssetDatabase.AddObjectToAsset(tex, sdfPath); }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return fa;
    }

    static void SetStretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // Bir texture dosyasını (PNG/JPG) UI Image'da kullanılabilir bir Sprite
    // olarak içe aktarır.
    static Sprite LoadImageSprite(string path)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti != null && ti.textureType != TextureImporterType.Sprite)
        {
            ti.textureType         = TextureImporterType.Sprite;
            ti.spriteImportMode    = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.alphaSource         = TextureImporterAlphaSource.FromInput;
            ti.mipmapEnabled       = false;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
