using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// Prototip — dürbüne baktığında ekranı kaplayan dairesel dürbün maskesi + reticle.
// Görsel asset gerekmeden, texture kod ile üretiliyor.
//
// İki ayrı katman: dış vinyet (siyah maske) hiç dönmez — köşeler her zaman
// siyah kalır. Reticle (çapraz + nokta) ayrı, dönen bir child'da — tilt
// sırasında sadece bu katman yana yatar, dairenin içinde kaldığı için
// köşelerde boşluk bırakmaz.
[RequireComponent(typeof(Image))]
public class ScopeOverlayUI : MonoBehaviour
{
    [Header("Bağlantı")]
    public ScopeAim2D scopeAim;

    [Header("Görünüm")]
    public int textureSize = 512;
    [Range(0.1f, 0.5f)] public float circleRadius = 0.32f;
    [Range(0f, 0.05f)] public float edgeSoftness = 0.01f;
    public float crosshairThickness = 0.004f;
    public float crosshairGapRatio = 0.08f;
    public float centerDotRadius = 0.006f;

    Image vignetteImg;
    Image reticleImg;
    RectTransform reticleRT;

    void Awake()
    {
        vignetteImg = GetComponent<Image>();
        vignetteImg.sprite = BuildVignetteSprite();
        vignetteImg.raycastTarget = false;
        vignetteImg.enabled = false;

        reticleRT = BuildReticleLayer();
        reticleImg = reticleRT.GetComponent<Image>();
        reticleImg.enabled = false;
    }

    void Update()
    {
        // GameObject'i değil, Image'ların enabled durumunu değiştiriyoruz —
        // GameObject'i kapatırsak bu Update() de bir daha çalışmaz ve
        // dürbün bir daha asla açılamaz (kendi kendini kilitler).
        if (scopeAim == null) return;
        vignetteImg.enabled = scopeAim.IsScoped;
        reticleImg.enabled = scopeAim.IsScoped;
    }

    // Ateşten sonra mermi değişirken dürbünden çıkmadan — sadece reticle
    // (çapraz + nokta) kısa süreliğine yana yatar, vinyet (köşelerdeki
    // siyah maske) hiç oynamadığı için köşelerde arka plan görünmez.
    public void PlayFireCycle(float duration, float maxAngle)
    {
        StartCoroutine(FireCycleRoutine(duration, maxAngle));
    }

    IEnumerator FireCycleRoutine(float duration, float maxAngle)
    {
        float angle = Random.value < 0.5f ? -maxAngle : maxAngle;
        float riseTime = duration * 0.25f;
        float fallTime = Mathf.Max(0.01f, duration - riseTime);

        float t = 0f;
        while (t < riseTime)
        {
            t += Time.unscaledDeltaTime;
            reticleRT.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, angle, t / riseTime));
            yield return null;
        }

        t = 0f;
        while (t < fallTime)
        {
            t += Time.unscaledDeltaTime;
            reticleRT.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(angle, 0f, t / fallTime));
            yield return null;
        }

        reticleRT.localRotation = Quaternion.identity;
    }

    // Reticle'ı taşıyan, bu GameObject'in child'ı olan ayrı bir RectTransform —
    // sadece bu döner, vinyet sabit kalır.
    RectTransform BuildReticleLayer()
    {
        var go = new GameObject("Reticle");
        go.transform.SetParent(transform, false);
        var img = go.AddComponent<Image>();
        img.sprite = BuildReticleSprite();
        img.raycastTarget = false;

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    (int width, int height, Vector2 center, float radiusPx, float softPx) TextureLayout()
    {
        int height = textureSize;
        float aspect = Screen.height > 0 ? Screen.width / (float)Screen.height : 16f / 9f;
        int width = Mathf.Max(1, Mathf.RoundToInt(height * aspect));
        Vector2 center = new Vector2(width / 2f, height / 2f);
        float radiusPx = circleRadius * height;
        float softPx = Mathf.Max(1f, edgeSoftness * height);
        return (width, height, center, radiusPx, softPx);
    }

    // Dairenin DIŞI opak siyah, İÇİ tamamen şeffaf — hiç dönmez, köşeler
    // her zaman kapalı kalır.
    Sprite BuildVignetteSprite()
    {
        var (width, height, center, radiusPx, softPx) = TextureLayout();

        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        var pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);

                float alpha;
                if (dist < radiusPx - softPx) alpha = 0f;
                else if (dist > radiusPx) alpha = 1f;
                else alpha = Mathf.InverseLerp(radiusPx - softPx, radiusPx, dist);

                pixels[y * width + x] = new Color(0f, 0f, 0f, alpha);
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f));
    }

    // Sadece çapraz + merkez nokta — her yerde şeffaf, sadece reticle
    // çizgileri görünür. İçeriği her zaman radiusPx içinde kaldığı için
    // bu katman döndürülünce köşelerde boşluk oluşmaz.
    Sprite BuildReticleSprite()
    {
        var (width, height, center, radiusPx, _) = TextureLayout();
        float thickPx = Mathf.Max(1f, crosshairThickness * height);
        float gapPx = crosshairGapRatio * height;
        float dotPx = Mathf.Max(1f, centerDotRadius * height);

        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        var pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);

                bool onCrosshair =
                    dist < radiusPx &&
                    ((Mathf.Abs(x - center.x) < thickPx && Mathf.Abs(y - center.y) > gapPx) ||
                     (Mathf.Abs(y - center.y) < thickPx && Mathf.Abs(x - center.x) > gapPx));

                bool onDot = dist < dotPx;

                float alpha = 0f;
                if (onCrosshair) alpha = 0.85f;
                if (onDot) alpha = 1f;

                pixels[y * width + x] = new Color(0f, 0f, 0f, alpha);
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f));
    }
}
