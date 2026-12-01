using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SmokeEffect : MonoBehaviour
{
    [Range(0f, 1f)] public float maxAlpha = 0.50f;
    public float ambientSpawnInterval = 0.04f;
    public float burstSpawnInterval   = 0.018f;

    // 4 farklı duman sprite — çakışan yumuşak loblardan oluşur, piksel yok
    static Sprite[] _variants;
    Coroutine _ambientCo;

    void Awake() => EnsureSprites();

    static void EnsureSprites()
    {
        if (_variants != null && _variants.Length > 0 && _variants[0] != null && _variants[0].texture != null) return;
        _variants = new Sprite[]
        {
            MakeCloudPuff(512, lobeCount: 7, seed: 3),
            MakeCloudPuff(512, lobeCount: 9, seed: 11),
            MakeCloudPuff(512, lobeCount: 6, seed: 23),
            MakeCloudPuff(512, lobeCount: 8, seed: 37),
        };
    }

    // Her sprite birkaç soft-Gaussian lobun max-blend'i → doğal bulut/duman şekli
    static Sprite MakeCloudPuff(int sz, int lobeCount, int seed)
    {
        var rng  = new System.Random(seed);
        float h  = sz * 0.5f;

        // (merkez X, Y, yarıçap, ağırlık)
        var lobes = new (float cx, float cy, float r, float w)[lobeCount];
        lobes[0] = (h, h, sz * 0.30f, 1.0f); // büyük merkez lob

        for (int i = 1; i < lobeCount; i++)
        {
            double ang  = rng.NextDouble() * System.Math.PI * 2;
            double dist = rng.NextDouble() * sz * 0.24f;
            float  cx   = h + (float)(System.Math.Cos(ang) * dist);
            float  cy   = h + (float)(System.Math.Sin(ang) * dist);
            float  r    = sz * (0.12f + (float)rng.NextDouble() * 0.20f);
            float  w    = 0.50f + (float)rng.NextDouble() * 0.50f;
            lobes[i] = (cx, cy, r, w);
        }

        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode   = TextureWrapMode.Clamp;

        for (int x = 0; x < sz; x++)
        for (int y = 0; y < sz; y++)
        {
            float alpha = 0f;
            foreach (var (cx, cy, r, w) in lobes)
            {
                float dx = x - cx, dy = y - cy;
                float d  = Mathf.Sqrt(dx * dx + dy * dy) / r;
                // Gaussian her lob için — kenarlar çok yumuşak
                float a  = Mathf.Exp(-d * d * 2.0f) * w;
                alpha = Mathf.Max(alpha, a); // lobları harmanla
            }
            tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(alpha)));
        }
        tex.Apply();
        tex.hideFlags = HideFlags.DontSave;
        var spr = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f));
        spr.hideFlags = HideFlags.DontSave;
        return spr;
    }

    // ── Public API ────────────────────────────────────────────────────────────

    public void StartAmbient()
    {
        if (_ambientCo != null) StopCoroutine(_ambientCo);
        _ambientCo = StartCoroutine(AmbientLoop());
    }

    public void StopAmbient()
    {
        if (_ambientCo == null) return;
        StopCoroutine(_ambientCo);
        _ambientCo = null;
    }

    public Coroutine StartSmoke(float duration) => StartCoroutine(BurstLoop(duration));

    IEnumerator AmbientLoop()
    {
        while (true)
        {
            SpawnPuff(ambient: true);
            yield return new WaitForSeconds(ambientSpawnInterval);
        }
    }

    IEnumerator BurstLoop(float dur)
    {
        float e = 0f;
        while (e < dur)
        {
            SpawnPuff(false);
            if (Random.value > 0.4f) SpawnPuff(false);
            yield return new WaitForSeconds(burstSpawnInterval);
            e += burstSpawnInterval;
        }
    }

    void SpawnPuff(bool ambient)
    {
        var go = new GameObject("SmokePuff");
        go.transform.SetParent(transform, false);

        var img = go.AddComponent<Image>();
        img.sprite = _variants[Random.Range(0, _variants.Length)];
        img.raycastTarget = false;

        // Eliptik — gerçek duman pufları yuvarlak değil
        float bw = ambient ? Random.Range(100f, 240f) : Random.Range(150f, 400f);
        float bh = bw * Random.Range(0.70f, 1.60f);

        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta        = new Vector2(bw, bh);
        rt.anchoredPosition = new Vector2(
            Random.Range(-900f, 900f),
            Random.Range(-540f, -180f)
        );

        float lum = ambient ? Random.Range(0.03f, 0.12f) : Random.Range(0.05f, 0.19f);
        Color col = new Color(lum * 1.10f, lum * 0.87f, lum * 0.75f);

        float peak     = ambient ? Random.Range(maxAlpha * 0.12f, maxAlpha * 0.36f)
                                 : Random.Range(maxAlpha * 0.28f, maxAlpha * 0.82f);
        float lifetime = Random.Range(5f, ambient ? 10f : 13f);
        float driftX   = Random.Range(-12f, 12f);
        float rise     = Random.Range(12f, ambient ? 40f : 65f);
        float spin     = Random.Range(-1.5f, 1.5f);
        float sinOff   = Random.Range(0f, Mathf.PI * 2f);

        StartCoroutine(Animate(img, rt, col, peak, lifetime,
                               driftX, rise, spin, sinOff, new Vector2(bw, bh)));
    }

    IEnumerator Animate(Image img, RectTransform rt, Color col, float peak,
                         float lifetime, float driftX, float rise, float spin,
                         float sinOff, Vector2 initSz)
    {
        float fadeIn  = lifetime * 0.18f;
        float fadeOut = lifetime * 0.82f;
        float rot = Random.Range(0f, 360f);
        float t = 0f;

        // Fade in — şişer
        while (t < fadeIn)
        {
            if (!rt) yield break;
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, t / fadeIn);
            img.color           = new Color(col.r, col.g, col.b, Mathf.Lerp(0f, peak, p));
            rt.anchoredPosition += new Vector2(
                (driftX + Mathf.Sin(Time.time * 0.7f + sinOff) * 10f) * Time.deltaTime,
                rise * Time.deltaTime
            );
            rot += spin * Time.deltaTime;
            rt.localEulerAngles  = new Vector3(0, 0, rot);
            rt.sizeDelta         = initSz * Mathf.Lerp(0.28f, 1f, p);
            yield return null;
        }

        // Fade out — yavaşlar, yayılır, solar
        t = 0f;
        while (t < fadeOut)
        {
            if (!rt) yield break;
            t += Time.deltaTime;
            float p    = t / fadeOut;
            float slow = 1f - p * 0.7f;
            img.color           = new Color(col.r, col.g, col.b,
                                            Mathf.Lerp(peak, 0f, Mathf.SmoothStep(0f, 1f, p)));
            rt.anchoredPosition += new Vector2(
                (driftX * 0.3f + Mathf.Sin(Time.time * 0.55f + sinOff) * 6f) * Time.deltaTime,
                rise * slow * 0.40f * Time.deltaTime
            );
            rot += spin * 0.18f * Time.deltaTime;
            rt.localEulerAngles  = new Vector3(0, 0, rot);
            rt.sizeDelta = new Vector2(initSz.x * (1f + 0.65f * p),
                                       initSz.y * (1f + 0.32f * p));
            yield return null;
        }

        if (rt) Destroy(rt.gameObject);
    }
}
