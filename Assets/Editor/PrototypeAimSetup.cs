using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;

// Faz 1 — çekirdek mekanik prototipi. Bu sahneyi kaydetmez, sadece Play ile
// hızlı his testi içindir. Menüden tekrar çalıştırıp parametre değiştikçe
// yeniden deneyebilirsin.
public static class PrototypeAimSetup
{
    const string BG_PATH = "Assets/Resources/MainMenuBG.jpg";

    [MenuItem("OneShot/Prototype — Step 1: Dürbün Aç-Kapa")]
    static void SetupStep1_ScopeZoom()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("[Prototype] Önce Play modundan çık (Unity üstündeki Play tuşuna tekrar bas), sonra bu menüyü çalıştır.");
            return;
        }

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGO = new GameObject("Camera");
        var cam = camGO.AddComponent<Camera>();
        camGO.AddComponent<AudioListener>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        camGO.transform.position = new Vector3(0f, 0f, -10f);
        var scopeAim = camGO.AddComponent<ScopeAim2D>();
        var fireController = camGO.AddComponent<FireController2D>();
        fireController.scopeAim = scopeAim;

        var bgTex = AssetDatabase.LoadAssetAtPath<Texture2D>(BG_PATH);
        if (bgTex != null)
        {
            var bgGO = new GameObject("Background");
            var sr = bgGO.AddComponent<SpriteRenderer>();
            sr.sprite = Sprite.Create(bgTex, new Rect(0, 0, bgTex.width, bgTex.height), new Vector2(0.5f, 0.5f), 100f);
            sr.sortingOrder = -10; // hedefler her zaman arka planın önünde kalsın
            bgGO.transform.position = Vector3.zero;
        }

        BuildTarget(new Vector3(-3f, 0.5f, 0f), 0.8f);
        BuildTarget(new Vector3(0f, -1.5f, 0f), 0.8f);
        BuildTarget(new Vector3(3f, 1f, 0f), 0.8f);

        BuildEventSystem();

        var canvasGO = BuildCanvas();
        fireController.scopeOverlay = BuildScopeOverlay(canvasGO, scopeAim);
        fireController.fireFlash = BuildFireFlash(canvasGO);

        BuildButton(canvasGO, "DurbunButton", "DÜRBÜN",
            AnchorBottomRight, new Vector2(-40f, 40f), new Vector2(140f, 140f),
            btnGO => { var r = btnGO.AddComponent<ScopeActionRelay>(); r.target = scopeAim; r.action = ScopeActionRelay.Action.ToggleScope; });

        var zoomInBtn = BuildButton(canvasGO, "ZoomInButton", "+",
            AnchorBottomRight, new Vector2(-40f, 200f), new Vector2(100f, 100f),
            btnGO => { var r = btnGO.AddComponent<ScopeActionRelay>(); r.target = scopeAim; r.action = ScopeActionRelay.Action.ZoomIn; });

        var zoomOutBtn = BuildButton(canvasGO, "ZoomOutButton", "-",
            AnchorBottomRight, new Vector2(-40f, 310f), new Vector2(100f, 100f),
            btnGO => { var r = btnGO.AddComponent<ScopeActionRelay>(); r.target = scopeAim; r.action = ScopeActionRelay.Action.ZoomOut; });

        var fireBtn = BuildButton(canvasGO, "FireButton", "ATEŞ",
            AnchorBottomLeft, new Vector2(40f, 40f), new Vector2(140f, 140f),
            btnGO => { var r = btnGO.AddComponent<FireActionRelay>(); r.target = fireController; r.action = FireActionRelay.Action.Fire; });

        var breathBtn = BuildButton(canvasGO, "BreathButton", "NEFES\nTUT",
            AnchorBottomLeft, new Vector2(40f, 200f), new Vector2(120f, 120f),
            btnGO => { var r = btnGO.AddComponent<BreathHoldRelay>(); r.target = scopeAim; });

        var breathBarGO = BuildBreathBar(canvasGO, scopeAim);
        BuildAmmoCounter(canvasGO, fireController); // her zaman görünür, scoped olmak şart değil

        BuildButton(canvasGO, "ReloadButton", "DOLDUR",
            new Vector2(1f, 1f), new Vector2(-20f, -78f), new Vector2(120f, 48f),
            btnGO => { var r = btnGO.AddComponent<FireActionRelay>(); r.target = fireController; r.action = FireActionRelay.Action.Reload; }); // her zaman görünür

        // Zoom +/-, ATEŞ, NEFES TUT ve bar sadece dürbün açıkken görünsün.
        var groupGO = new GameObject("ScopeOnlyUI");
        var group = groupGO.AddComponent<ScopeOnlyUIGroup>();
        group.scopeAim = scopeAim;
        group.targets = new[] { zoomInBtn, zoomOutBtn, fireBtn, breathBtn, breathBarGO };
        zoomInBtn.SetActive(false);
        zoomOutBtn.SetActive(false);
        fireBtn.SetActive(false);
        breathBtn.SetActive(false);
        breathBarGO.SetActive(false);

        Debug.Log("[Prototype] DÜRBÜN = nişan al/kapat. Scoped haldeyken: sürükle = her yöne bak, +/- = kademeli zoom, ATEŞ = ateş et, NEFES TUT (basılı tut) = salınımı azalt. Bir hedefi ortala ve ateş et, vurunca kısa slow-mo + flaş görmelisin.");
    }

    static void BuildEventSystem()
    {
        var esGO = new GameObject("EventSystem");
        esGO.AddComponent<EventSystem>();
        esGO.AddComponent<StandaloneInputModule>();
    }

    static GameObject BuildCanvas()
    {
        var canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();
        return canvasGO;
    }

    // Dürbüne bakarken ekranı kaplayan dairesel maske + reticle.
    // Butonlar bundan SONRA eklenir ki her zaman üstte, tıklanabilir kalsın.
    static ScopeOverlayUI BuildScopeOverlay(GameObject canvasGO, ScopeAim2D scopeAim)
    {
        var overlayGO = new GameObject("ScopeOverlay");
        overlayGO.transform.SetParent(canvasGO.transform, false);
        overlayGO.AddComponent<Image>(); // Transform'u RectTransform'a yükseltir

        var overlayRT = overlayGO.GetComponent<RectTransform>();
        overlayRT.anchorMin = Vector2.zero;
        overlayRT.anchorMax = Vector2.one;
        overlayRT.offsetMin = Vector2.zero;
        overlayRT.offsetMax = Vector2.zero;

        var overlay = overlayGO.AddComponent<ScopeOverlayUI>();
        overlay.scopeAim = scopeAim;
        return overlay;
    }

    // Tam ekran, başta görünmez beyaz flaş katmanı — ateş edilince parlar.
    static FireFlashUI BuildFireFlash(GameObject canvasGO)
    {
        var flashGO = new GameObject("FireFlash");
        flashGO.transform.SetParent(canvasGO.transform, false);
        var img = flashGO.AddComponent<Image>();
        img.raycastTarget = false;

        var rt = flashGO.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        return flashGO.AddComponent<FireFlashUI>();
    }

    // Ekranın üst ortasında, dürbündeyken görünen nefes dolgu barı.
    static GameObject BuildBreathBar(GameObject canvasGO, ScopeAim2D scopeAim)
    {
        var barBgGO = new GameObject("BreathBar");
        barBgGO.transform.SetParent(canvasGO.transform, false);
        var bgImg = barBgGO.AddComponent<Image>();
        bgImg.color = new Color(0f, 0f, 0f, 0.6f);
        bgImg.raycastTarget = false;

        var barRT = barBgGO.GetComponent<RectTransform>();
        barRT.anchorMin = new Vector2(0.5f, 1f);
        barRT.anchorMax = new Vector2(0.5f, 1f);
        barRT.pivot = new Vector2(0.5f, 1f);
        barRT.anchoredPosition = new Vector2(0f, -30f);
        barRT.sizeDelta = new Vector2(300f, 24f);

        var fillGO = new GameObject("Fill");
        fillGO.transform.SetParent(barBgGO.transform, false);
        var fillImg = fillGO.AddComponent<Image>();
        fillImg.sprite = Sprite.Create(MakeSolidTexture(Color.white, 8), new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f));
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
        fillImg.raycastTarget = false;

        var fillRT = fillGO.GetComponent<RectTransform>();
        fillRT.anchorMin = Vector2.zero;
        fillRT.anchorMax = Vector2.one;
        fillRT.offsetMin = new Vector2(2f, 2f);
        fillRT.offsetMax = new Vector2(-2f, -2f);

        var bar = barBgGO.AddComponent<BreathBarUI>();
        bar.scopeAim = scopeAim;
        bar.fillImage = fillImg;

        return barBgGO;
    }

    // Sağ üstte, her zaman görünen şarjör göstergesi ("kalan / kapasite").
    static void BuildAmmoCounter(GameObject canvasGO, FireController2D fireController)
    {
        var bgGO = new GameObject("AmmoCounter");
        bgGO.transform.SetParent(canvasGO.transform, false);
        var bgImg = bgGO.AddComponent<Image>();
        bgImg.color = new Color(0.1f, 0.1f, 0.1f, 0.85f);
        bgImg.raycastTarget = false;

        var rt = bgGO.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-20f, -20f);
        rt.sizeDelta = new Vector2(120f, 48f);

        var txtGO = new GameObject("Text");
        txtGO.transform.SetParent(bgGO.transform, false);
        var txt = txtGO.AddComponent<Text>();
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 24;

        var txtRT = txtGO.GetComponent<RectTransform>();
        txtRT.anchorMin = Vector2.zero;
        txtRT.anchorMax = Vector2.one;
        txtRT.offsetMin = Vector2.zero;
        txtRT.offsetMax = Vector2.zero;

        var counter = bgGO.AddComponent<AmmoCounterUI>();
        counter.fireController = fireController;
        counter.label = txt;
    }

    static Texture2D MakeSolidTexture(Color color, int pixels)
    {
        var tex = new Texture2D(pixels, pixels, TextureFormat.RGBA32, false);
        var cols = new Color32[pixels * pixels];
        for (int i = 0; i < cols.Length; i++) cols[i] = color;
        tex.SetPixels32(cols);
        tex.Apply();
        return tex;
    }

    static readonly Vector2 AnchorBottomRight = new Vector2(1f, 0f);
    static readonly Vector2 AnchorBottomLeft = new Vector2(0f, 0f);

    // Kare bir buton kurar (görsel + metin); relay bağlamayı çağırana bırakır
    // (her buton farklı bir aksiyonu farklı bir component'e bağlayabiliyor).
    static GameObject BuildButton(GameObject canvasGO, string name, string label,
        Vector2 anchor, Vector2 anchoredPos, Vector2 size, System.Action<GameObject> wireRelay)
    {
        var btnGO = new GameObject(name);
        btnGO.transform.SetParent(canvasGO.transform, false);
        var btnImg = btnGO.AddComponent<Image>();
        btnImg.color = new Color(0.1f, 0.1f, 0.1f, 0.85f);

        var btnRT = btnGO.GetComponent<RectTransform>();
        btnRT.anchorMin = anchor;
        btnRT.anchorMax = anchor;
        btnRT.pivot = anchor;
        btnRT.anchoredPosition = anchoredPos;
        btnRT.sizeDelta = size;

        var btn = btnGO.AddComponent<Button>();
        btn.targetGraphic = btnImg;

        // Button.onClick yerine doğrudan EventSystem olayını dinleyen relay
        // kullanılıyor — ikisini birden bağlamak çift tetiklemeye yol açar.
        wireRelay(btnGO);

        var txtGO = new GameObject("Text");
        txtGO.transform.SetParent(btnGO.transform, false);
        var txt = txtGO.AddComponent<Text>();
        txt.text = label;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 24;

        var txtRT = txtGO.GetComponent<RectTransform>();
        txtRT.anchorMin = Vector2.zero;
        txtRT.anchorMax = Vector2.one;
        txtRT.offsetMin = Vector2.zero;
        txtRT.offsetMax = Vector2.zero;

        return btnGO;
    }

    // Basit, asset gerektirmeyen test hedefi (düz renkli kare + tetikleyici collider).
    static GameObject BuildTarget(Vector3 worldPos, float size)
    {
        var go = new GameObject("Target");
        go.transform.position = worldPos;

        var sr = go.AddComponent<SpriteRenderer>();
        var tex = MakeSolidTexture(Color.white, 8);
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width / size);
        sr.sortingOrder = 0;

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(size, size);

        go.AddComponent<PrototypeTarget>();

        return go;
    }
}
