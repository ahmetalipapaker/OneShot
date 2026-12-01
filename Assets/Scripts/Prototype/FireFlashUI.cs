using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// Ateş edilince (vursa da vurmasa da) ekranda kısa bir beyaz flaş —
// ateşin kendisinin bir geri bildirimi olsun diye.
[RequireComponent(typeof(Image))]
public class FireFlashUI : MonoBehaviour
{
    public float flashAlpha = 0.25f;
    public float flashDuration = 0.08f;

    Image img;

    void Awake()
    {
        img = GetComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0f);
        img.raycastTarget = false;
    }

    public void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(DoFlash());
    }

    IEnumerator DoFlash()
    {
        img.color = new Color(1f, 1f, 1f, flashAlpha);
        yield return new WaitForSecondsRealtime(flashDuration);
        img.color = new Color(1f, 1f, 1f, 0f);
    }
}
