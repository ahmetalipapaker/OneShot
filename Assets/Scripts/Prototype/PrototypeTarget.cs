using UnityEngine;
using System.Collections;

// Prototip hedefi — vurulunca renk flaşıyla geri bildirim verir.
[RequireComponent(typeof(SpriteRenderer))]
public class PrototypeTarget : MonoBehaviour
{
    public Color hitColor = Color.red;
    public float flashDuration = 0.15f;

    public float punchScale = 1.7f;
    public float punchDuration = 0.2f;

    SpriteRenderer sr;
    Color baseColor;
    Vector3 baseScale;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
        baseScale = transform.localScale;
    }

    public void TakeHit()
    {
        StopAllCoroutines();
        StartCoroutine(Flash());
        StartCoroutine(Punch());
    }

    IEnumerator Flash()
    {
        sr.color = hitColor;
        yield return new WaitForSecondsRealtime(flashDuration);
        sr.color = baseColor;
    }

    IEnumerator Punch()
    {
        float t = 0f;
        while (t < punchDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = t / punchDuration;
            float s = Mathf.Lerp(punchScale, 1f, p);
            transform.localScale = baseScale * s;
            yield return null;
        }
        transform.localScale = baseScale;
    }
}
