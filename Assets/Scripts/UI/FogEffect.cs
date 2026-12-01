using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FogEffect : MonoBehaviour
{
    [Range(0f, 1f)] public float maxAlpha = 0.8f;
    public float ambientSpawnInterval = 0.055f;
    public float burstSpawnInterval   = 0.022f;

    private Sprite dotSprite;
    private RectTransform container;
    private Coroutine ambientCoroutine;

    void Awake()
    {
        dotSprite = CreateGlowDot(20);
        container = GetComponent<RectTransform>();
    }

    // Sahne boyunca düşük yoğunlukta sürekli kor
    public void StartAmbient()
    {
        if (ambientCoroutine != null) StopCoroutine(ambientCoroutine);
        ambientCoroutine = StartCoroutine(AmbientLoop());
    }

    public void StopAmbient()
    {
        if (ambientCoroutine == null) return;
        StopCoroutine(ambientCoroutine);
        ambientCoroutine = null;
    }

    // Belirli süre yoğun patlama (text gösteriminde)
    public Coroutine StartFog(float duration) => StartCoroutine(BurstLoop(duration));

    IEnumerator AmbientLoop()
    {
        while (true)
        {
            SpawnEmber(ambient: true);
            yield return new WaitForSeconds(ambientSpawnInterval);
        }
    }

    IEnumerator BurstLoop(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            SpawnEmber(ambient: false);
            yield return new WaitForSeconds(burstSpawnInterval);
            elapsed += burstSpawnInterval;
        }
    }

    void SpawnEmber(bool ambient)
    {
        GameObject go = new GameObject("Ember");
        go.transform.SetParent(transform, false);

        Image img = go.AddComponent<Image>();
        img.sprite = softCircle;
        img.raycastTarget = false;

        float size = ambient
            ? Random.Range(4f, 16f)
            : Random.Range(6f, 26f);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta        = new Vector2(size, size);
        rt.anchoredPosition = new Vector2(
            Random.Range(-520f, 520f),
            Random.Range(-280f, -20f)   // ekranın alt yarısından yükselir
        );

        // Isı skalası: koyu kırmızı → turuncu → neredeyse beyaz
        float heat = Mathf.Pow(Random.value, ambient ? 2.2f : 1.4f);
        Color c;
        if      (heat > 0.88f) c = new Color(1.0f, 0.95f, 0.85f);  // beyaz-kor
        else if (heat > 0.65f) c = new Color(1.0f, 0.60f, 0.04f);  // turuncu
        else if (heat > 0.35f) c = new Color(0.92f, 0.14f, 0.01f); // kırmızı
        else                    c = new Color(0.48f, 0.00f, 0.00f); // koyu kırmızı

        float peakAlpha = ambient
            ? Random.Range(maxAlpha * 0.25f, maxAlpha * 0.55f)
            : Random.Range(maxAlpha * 0.5f,  maxAlpha);

        float lifetime   = Random.Range(0.9f, ambient ? 2.2f : 2.8f);
        float driftX     = Random.Range(-22f, 22f);
        float riseSpeed  = Random.Range(55f, ambient ? 110f : 175f);

        StartCoroutine(AnimateEmber(img, rt, c, peakAlpha, lifetime, driftX, riseSpeed));
    }

    IEnumerator AnimateEmber(Image img, RectTransform rt,
                              Color baseColor, float peak,
                              float lifetime, float driftX, float riseSpeed)
    {
        float fadeIn  = lifetime * 0.15f;
        float fadeOut = lifetime * 0.85f;
        float t = 0f;

        // Fade in + yüksel
        while (t < fadeIn)
        {
            if (rt == null) yield break;
            t += Time.deltaTime;
            img.color = new Color(baseColor.r, baseColor.g, baseColor.b,
                                  Mathf.Lerp(0f, peak, t / fadeIn));
            rt.anchoredPosition += new Vector2(driftX * Time.deltaTime,
                                               riseSpeed * Time.deltaTime);
            yield return null;
        }

        // Fade out + yavaşlayan yükseliş
        t = 0f;
        while (t < fadeOut)
        {
            if (rt == null) yield break;
            t += Time.deltaTime;
            float a = Mathf.Lerp(peak, 0f, t / fadeOut);
            // Nadir parıldama: kıvılcım gibi
            if (Random.value < 0.025f) a = Mathf.Min(1f, a * 2f);
            img.color = new Color(baseColor.r, baseColor.g, baseColor.b, a);
            rt.anchoredPosition += new Vector2(driftX * 0.35f * Time.deltaTime,
                                               riseSpeed * 0.35f * Time.deltaTime);
            yield return null;
        }

        if (rt != null) Destroy(rt.gameObject);
    }

    static Sprite softCircle;

    static Sprite CreateGlowDot(int size)
    {
        if (softCircle != null) return softCircle;

        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode   = TextureWrapMode.Clamp;

        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
        float   radius = size * 0.5f;

        for (int x = 0; x < size; x++)
        for (int y = 0; y < size; y++)
        {
            float dist  = Vector2.Distance(new Vector2(x, y), center);
            float tt    = Mathf.Clamp01(1f - dist / radius);
            tex.SetPixel(x, y, new Color(1f, 1f, 1f, tt * tt)); // quadratic — keskin merkez
        }

        tex.Apply();
        softCircle = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        return softCircle;
    }
}
