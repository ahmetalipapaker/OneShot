using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Buton üzerine gelince shimmer + idle pulse animasyonu
[RequireComponent(typeof(Button))]
public class ButtonHoverAnim : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [HideInInspector] public Image      accentBar;   // sol altın çubuk
    [HideInInspector] public RectTransform shimmerRT; // shimmer nesnesi
    [HideInInspector] public Image      shimmerImg;
    [HideInInspector] public float      idleOffset;  // pulse faz kaydırma

    static readonly Color GOLD     = new Color(0.87f, 0.67f, 0.27f);
    static readonly Color GOLD_DIM = new Color(0.87f, 0.67f, 0.27f, 0.45f);

    bool  hovered;
    float accentW;       // mevcut genişlik
    const float W_IDLE  = 3f;
    const float W_HOVER = 8f;

    void Awake()  { accentW = W_IDLE; }

    void Update()
    {
        // Accent bar genişliği lerp
        float targetW = hovered ? W_HOVER : W_IDLE;
        accentW = Mathf.Lerp(accentW, targetW, Time.deltaTime * 14f);
        if (accentBar)
        {
            var sd = accentBar.rectTransform.sizeDelta;
            accentBar.rectTransform.sizeDelta = new Vector2(accentW, sd.y);
        }

        // Idle pulse rengi (her buton farklı fazda)
        if (!hovered && accentBar)
        {
            float t = 0.55f + 0.45f * Mathf.Sin(Time.time * 1.8f + idleOffset);
            accentBar.color = Color.Lerp(GOLD_DIM, GOLD, t);
        }
        else if (accentBar)
        {
            accentBar.color = GOLD;
        }
    }

    public void OnPointerEnter(PointerEventData _)
    {
        hovered = true;
        if (shimmerRT) StartCoroutine(PlayShimmer());
    }

    public void OnPointerExit(PointerEventData _)
    {
        hovered = false;
    }

    public void OnPointerClick(PointerEventData _)
    {
        StartCoroutine(ClickPop());
    }

    IEnumerator PlayShimmer()
    {
        if (shimmerRT == null) yield break;

        float parentW = ((RectTransform)shimmerRT.parent).rect.width;
        float dur = 0.38f;
        float t   = 0f;

        shimmerRT.gameObject.SetActive(true);
        if (shimmerImg) shimmerImg.color = new Color(1f, 1f, 1f, 0.12f);

        while (t < dur)
        {
            t += Time.deltaTime;
            float prog = t / dur;
            float x = Mathf.Lerp(-parentW * 0.7f, parentW * 0.7f, prog);
            shimmerRT.anchoredPosition = new Vector2(x, 0);
            // Orta geçişte daha parlak
            float alpha = 0.12f * Mathf.Sin(Mathf.PI * prog);
            if (shimmerImg) shimmerImg.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        shimmerRT.gameObject.SetActive(false);
    }

    IEnumerator ClickPop()
    {
        float dur = 0.08f;
        float t   = 0f;
        while (t < dur)  { t += Time.deltaTime; transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.95f, t / dur); yield return null; }
        t = 0f;
        while (t < dur)  { t += Time.deltaTime; transform.localScale = Vector3.one * Mathf.Lerp(0.95f, 1f,  t / dur); yield return null; }
        transform.localScale = Vector3.one;
    }
}
