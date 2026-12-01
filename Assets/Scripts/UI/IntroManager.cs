using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class IntroManager : MonoBehaviour
{
    [Header("Orientation Screen")]
    public GameObject      orientationPanel;
    public RectTransform   phoneIcon;
    public TextMeshProUGUI orientationText;

    [Header("Code Screen")]
    public TextMeshProUGUI gameTitleText;
    public TextMeshProUGUI codeText;
    public CanvasGroup     fadeOverlay;
    public CanvasGroup     vignetteOverlay;
    public FogEffect       fogEffect;

    [Header("Glitch")]
    [Range(0f, 1f)] public float glitchChance      = 0.3f;
    public float                 glitchCharDuration = 0.06f;

    [Header("Audio")]
    public AudioSource musicSource;
    public float       musicFadeInDuration = 1.5f;

    [Header("Drama")]
    public TextMeshProUGUI dramaText;

    [Header("Duman")]
    public SmokeEffect smokeEffect;

    [Header("Timing")]
    public float fadeDuration = 0.8f;
    public float charDelay    = 0.09f;

    [Header("Scene")]
    public string nextScene = "1_MainMenu";

    // ── Sabitler ─────────────────────────────────────────────────────────────
    const string PREFIX = "CODE_";
    const string TITLE  = "BOOGEYMAN";
    static readonly char[] GLITCH_CHARS = "!@#$%^&*?0123456789XZQW".ToCharArray();

    // ─────────────────────────────────────────────────────────────────────────

    void Start()
    {
        if (dramaText)        { dramaText.alpha = 0f;       dramaText.text = ""; }
        if (gameTitleText)    { gameTitleText.alpha = 0f;  gameTitleText.text = "ONE SHOT"; }
        if (codeText)         { codeText.alpha = 0f;       codeText.text = ""; }
        if (fadeOverlay)      fadeOverlay.alpha = 1f;
        if (vignetteOverlay)  vignetteOverlay.alpha = 0f;
        if (orientationPanel) orientationPanel.SetActive(false);
        if (musicSource)      musicSource.volume = 0f;
        StartCoroutine(PlayIntro());
    }

    // ── Ana intro akışı ───────────────────────────────────────────────────────

    IEnumerator PlayIntro()
    {
        yield return FadeOverlay(1f, 0f, 0.5f);
        yield return ShowOrientationScreen();

        yield return FadeOverlay(0f, 1f, 0.3f);
        if (orientationPanel) orientationPanel.SetActive(false);
        yield return FadeOverlay(1f, 0f, 0.4f);

        if (musicSource && musicSource.isPlaying)
            StartCoroutine(FadeMusic(musicSource.volume, 1f, musicFadeInDuration));
        else if (musicSource && musicSource.clip != null)
        { musicSource.Play(); StartCoroutine(FadeMusic(0f, 1f, musicFadeInDuration)); }

        // ── DRAMA: giriş cümlesi ─────────────────────────────────────────────
        yield return new WaitForSeconds(0.5f);
        if (smokeEffect) smokeEffect.StartAmbient();
        if (smokeEffect) smokeEffect.StartSmoke(5f);
        yield return new WaitForSeconds(0.6f);

        yield return TypeWriterDrama();
        yield return BlinkingCursor(1.8f, dramaText);

        if (smokeEffect) smokeEffect.StopAmbient();
        yield return FadeText(dramaText, 1f, 0f, 0.7f);
        yield return new WaitForSeconds(0.4f);

        // ── ONE SHOT: dumandan doğuş ─────────────────────────────────────────
        if (smokeEffect) smokeEffect.StartAmbient();
        if (smokeEffect) smokeEffect.StartSmoke(4f);
        yield return new WaitForSeconds(0.6f);

        yield return TypeWriterTitle();
        yield return BlinkingCursor(1.8f, gameTitleText);

        // Duman + yazı sönsün
        if (smokeEffect) smokeEffect.StopAmbient();
        yield return FadeText(gameTitleText, 1f, 0f, 0.8f);
        yield return new WaitForSeconds(0.4f);

        // ── CODE_BOOGEYMAN: dumandan doğuş ───────────────────────────────────
        if (smokeEffect) smokeEffect.StartAmbient();
        yield return new WaitForSeconds(0.4f);
        if (smokeEffect) smokeEffect.StartSmoke(4f);
        yield return new WaitForSeconds(0.3f);
        yield return TypeWriterCode();
        yield return BlinkingCursor(2f, codeText);

        // Kapat
        if (smokeEffect) smokeEffect.StopAmbient();
        yield return FadeOverlay(0f, 1f, fadeDuration);
        SceneManager.LoadScene(nextScene);
    }

    // Yazıya kırmızı→sarı vertex degrade uygular
    void ApplyFireGradient(TextMeshProUGUI tmp)
    {
        if (tmp == null) return;
        tmp.enableVertexGradient = true;
        tmp.colorGradient = new VertexGradient(
            new Color(1.00f, 0.90f, 0.40f),  // sol üst — sıcak sarı
            new Color(1.00f, 0.90f, 0.40f),  // sağ üst
            new Color(0.95f, 0.12f, 0.00f),  // sol alt — derin kırmızı
            new Color(0.95f, 0.12f, 0.00f)   // sağ alt
        );
    }

    // Yazıyı aşağıdan yukarı süzer (ateşten çıkış hissi)
    IEnumerator SlideTextUp(TextMeshProUGUI tmp, float slideH, float dur)
    {
        if (tmp == null) yield break;
        var rt = tmp.GetComponent<RectTransform>();
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float offset = Mathf.Lerp(-slideH, 0f, Mathf.SmoothStep(0f, 1f, t / dur));
            rt.offsetMin = new Vector2(rt.offsetMin.x, offset);
            rt.offsetMax = new Vector2(rt.offsetMax.x, offset);
            yield return null;
        }
        rt.offsetMin = new Vector2(rt.offsetMin.x, 0f);
        rt.offsetMax = new Vector2(rt.offsetMax.x, 0f);
    }

    // ── Oryantasyon ekranı ────────────────────────────────────────────────────

    IEnumerator ShowOrientationScreen()
    {
        if (orientationPanel) orientationPanel.SetActive(true);
        if (orientationText)  orientationText.text = "";

        if (musicSource && musicSource.clip != null)
        { musicSource.Play(); StartCoroutine(FadeMusic(0f, 0.4f, 1.0f)); }

        yield return new WaitForSeconds(0.3f);
        yield return TypeWriterOrientation("LÜTFEN TELEFONUNUZU\nYATAY KONUMA\nALIN");
        yield return BlinkingCursor(1.5f, orientationText);
        yield return new WaitForSeconds(1.5f);
    }

    IEnumerator TypeWriterDrama()
    {
        if (dramaText == null) yield break;
        dramaText.alpha = 1f;
        const string LINE1 = "HÜKÜM VERİLDİYSE, KAÇMAK BİR KURTULUŞ DEĞİL.";
        string typed = "";
        foreach (char c in LINE1)
        {
            if (c != ' ' && Random.value < glitchChance * 0.7f)
            {
                dramaText.text = typed + $"<color=#FF4400>{GLITCH_CHARS[Random.Range(0, GLITCH_CHARS.Length)]}</color>";
                yield return new WaitForSeconds(glitchCharDuration);
            }
            typed += c;
            dramaText.text = typed;
            yield return new WaitForSeconds(charDelay * 0.8f);
        }
    }

    IEnumerator TypeWriterOrientation(string text)
    {
        if (orientationText == null) yield break;
        orientationText.color = new Color(0.96f, 0.94f, 0.88f, 1f); // kırık beyaz / hafif krem
        orientationText.text = "";
        string typed = "";
        foreach (char c in text)
        {
            if (c == '\n') { typed += c; orientationText.text = typed; yield return new WaitForSeconds(0.15f); continue; }
            if (c != ' ' && Random.value < glitchChance * 0.5f)
            {
                orientationText.text = typed + $"<color=#FF4400>{GLITCH_CHARS[Random.Range(0, GLITCH_CHARS.Length)]}</color>";
                yield return new WaitForSeconds(glitchCharDuration);
            }
            typed += c;
            orientationText.text = typed;
            yield return new WaitForSeconds(0.055f);
        }
    }

    // ── Typewriter efektleri ──────────────────────────────────────────────────

    IEnumerator TypeWriterTitle()
    {
        if (gameTitleText == null) yield break;
        gameTitleText.alpha = 1f;

        const string P1 = "ONE ";
        const string P2 = "SHOT";
        string p1 = "", p2 = "";

        void Refresh() =>
            gameTitleText.text = p1 + (p2.Length > 0 ? $"<color=#CC0000>{p2}</color>" : "");

        // ONE — beyaz
        foreach (char c in P1)
        {
            if (c != ' ' && Random.value < glitchChance)
            {
                gameTitleText.text = p1 + $"<color=#FF4400>{GLITCH_CHARS[Random.Range(0, GLITCH_CHARS.Length)]}</color>";
                yield return new WaitForSeconds(glitchCharDuration);
            }
            p1 += c; Refresh();
            yield return new WaitForSeconds(charDelay * 1.1f);
        }

        // SHOT — kırmızı
        foreach (char c in P2)
        {
            if (Random.value < glitchChance)
            {
                gameTitleText.text = p1 + $"<color=#CC0000>{p2 + GLITCH_CHARS[Random.Range(0, GLITCH_CHARS.Length)]}</color>";
                yield return new WaitForSeconds(glitchCharDuration);
            }
            p2 += c; Refresh();
            yield return new WaitForSeconds(charDelay * 1.1f);
        }
    }

    IEnumerator TypeWriterCode()
    {
        if (codeText == null) yield break;
        codeText.alpha = 1f;
        string prefix = "";
        foreach (char c in PREFIX)
        {
            prefix += c;
            codeText.text = BuildCode(prefix, "");
            yield return new WaitForSeconds(charDelay * 0.7f);
        }
        string title = "";
        foreach (char c in TITLE)
        {
            if (Random.value < glitchChance)
            {
                codeText.text = BuildCode(prefix, title + $"<color=#FF4400>{GLITCH_CHARS[Random.Range(0, GLITCH_CHARS.Length)]}</color>");
                yield return new WaitForSeconds(glitchCharDuration);
            }
            title += c;
            codeText.text = BuildCode(prefix, title);
            yield return new WaitForSeconds(charDelay);
        }
    }

    string BuildCode(string p, string t) =>
        $"<size=60>{p}</size><size=96>{t}</size>";

    IEnumerator BlinkingCursor(float dur, TextMeshProUGUI tmp)
    {
        if (tmp == null) yield break;
        string baseText = tmp.text;
        int fs = Mathf.RoundToInt(tmp.fontSize);
        float elapsed = 0f, timer = 0f; bool vis = true;
        while (elapsed < dur)
        {
            elapsed += Time.deltaTime; timer += Time.deltaTime;
            if (timer >= 0.4f)
            {
                vis = !vis;
                tmp.text = baseText + $"<size={fs}><color=#FF4400>{(vis ? "|" : " ")}</color></size>";
                timer = 0f;
            }
            yield return null;
        }
        tmp.text = baseText;
    }

    // ── Fade yardımcılar ──────────────────────────────────────────────────────

    IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float dur)
    {
        if (cg == null) yield break;
        float t = 0f;
        while (t < dur) { t += Time.deltaTime; cg.alpha = Mathf.Lerp(from, to, t / dur); yield return null; }
        cg.alpha = to;
    }

    IEnumerator FadeText(TextMeshProUGUI tmp, float from, float to, float dur)
    {
        if (tmp == null) yield break;
        float t = 0f;
        while (t < dur) { t += Time.deltaTime; tmp.alpha = Mathf.Lerp(from, to, t / dur); yield return null; }
        tmp.alpha = to;
    }

    IEnumerator FadeOverlay(float from, float to, float dur)
    {
        if (fadeOverlay == null) yield break;
        float t = 0f;
        while (t < dur) { t += Time.deltaTime; fadeOverlay.alpha = Mathf.Lerp(from, to, t / dur); yield return null; }
        fadeOverlay.alpha = to;
    }

    IEnumerator FadeMusic(float from, float to, float dur)
    {
        if (musicSource == null) yield break;
        float t = 0f;
        while (t < dur) { t += Time.deltaTime; musicSource.volume = Mathf.Lerp(from, to, t / dur); yield return null; }
        musicSource.volume = to;
    }
}
