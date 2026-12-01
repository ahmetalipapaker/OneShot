using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("HUD — Canlar")]
    public Image[]          lifeDots;       // 6 mermi Image
    public TextMeshProUGUI  timerText;      // "+1 CAN: 52:14"

    [Header("HUD — Para")]
    public TextMeshProUGUI  balanceText;    // "$1.250"

    [Header("Butonlar")]
    public Button hikayeButton;
    public Button kontratButton;
    public Button silahButton;
    public Button poligonButton;
    public Button marketButton;
    public Button ayarlarButton;

    [Header("Efektler & Geçiş")]
    public FogEffect  fogEffect;
    public CanvasGroup fadeOverlay;
    public float fadeDuration = 0.5f;

    // ─── Sahne adları ────────────────────────────────────────────────────────
    const string HIKAYE_SCENE   = "2_HikayeSecim";
    const string SILAH_SCENE    = "2_SilahGelistirme";
    const string MARKET_SCENE   = "2_Market";
    const string AYARLAR_SCENE  = "2_Ayarlar";
    const string GAMEPLAY_SCENE = "2_Poligon"; // Kontrat ve Poligon aynı atış sahnesini kullanır

    // ─── Renk sabitleri ──────────────────────────────────────────────────────
    static readonly Color DOT_ACTIVE = new Color(0.80f, 0.13f, 0.00f, 1f); // kırmızı
    static readonly Color DOT_EMPTY  = new Color(0.18f, 0.04f, 0.04f, 1f); // koyu kırmızı

    // ─────────────────────────────────────────────────────────────────────────

    void Start()
    {
        if (fadeOverlay) fadeOverlay.alpha = 1f;
        if (fogEffect)   fogEffect.StartAmbient();

        WireButton(hikayeButton,  HIKAYE_SCENE);
        WireButton(silahButton,   SILAH_SCENE);
        WireButton(marketButton,  MARKET_SCENE);
        WireButton(ayarlarButton, AYARLAR_SCENE);
        WireContractButton(kontratButton);
        WirePoligonButton(poligonButton);

        if (LivesManager.Instance)    LivesManager.Instance.OnLivesChanged       += RefreshHUD;
        if (CurrencyManager.Instance) CurrencyManager.Instance.OnBalanceChanged  += RefreshHUD;

        RefreshHUD();
        StartCoroutine(FadeIn());
    }

    void OnDestroy()
    {
        if (LivesManager.Instance)    LivesManager.Instance.OnLivesChanged       -= RefreshHUD;
        if (CurrencyManager.Instance) CurrencyManager.Instance.OnBalanceChanged  -= RefreshHUD;
    }

    void Update() => RefreshTimer();

    // ─── HUD ─────────────────────────────────────────────────────────────────

    void RefreshHUD()
    {
        RefreshDots();
        RefreshBalance();
    }

    void RefreshDots()
    {
        if (LivesManager.Instance == null || lifeDots == null) return;
        int lives = LivesManager.Instance.Lives;
        for (int i = 0; i < lifeDots.Length; i++)
            if (lifeDots[i]) lifeDots[i].color = i < lives ? DOT_ACTIVE : DOT_EMPTY;
    }

    void RefreshBalance()
    {
        if (balanceText == null || CurrencyManager.Instance == null) return;
        balanceText.text = "$" + CurrencyManager.Instance.Balance.ToString("N0");
    }

    void RefreshTimer()
    {
        if (timerText == null || LivesManager.Instance == null) return;

        if (LivesManager.Instance.Lives < LivesManager.MaxLives)
        {
            float secs = LivesManager.Instance.SecondsUntilNextLife;
            int   m    = Mathf.FloorToInt(secs / 60);
            int   s    = Mathf.FloorToInt(secs % 60);
            timerText.text       = $"+1 CAN: {m:00}:{s:00}";
            timerText.gameObject.SetActive(true);
        }
        else
        {
            timerText.gameObject.SetActive(false);
        }
    }

    // ─── Navigasyon ──────────────────────────────────────────────────────────

    // Hikaye / Silah Geliştirme / Market / Ayarlar: can harcamadan serbest giriş
    void WireButton(Button btn, string scene)
    {
        if (btn == null) return;
        btn.onClick.AddListener(() => StartCoroutine(FadeAndLoad(scene)));
    }

    // Kontrat: bir can harcayarak gerçek göreve girer, isabette ödül kazandırır
    void WireContractButton(Button btn)
    {
        if (btn == null) return;
        btn.onClick.AddListener(() =>
        {
            if (LivesManager.Instance != null && !LivesManager.Instance.SpendLife())
            {
                Debug.Log("[OneShot] Can yok! Market'e git.");
                StartCoroutine(FadeAndLoad(MARKET_SCENE));
                return;
            }
            GameSession.IsContractMode = true;
            StartCoroutine(FadeAndLoad(GAMEPLAY_SCENE));
        });
    }

    // Poligon: serbest antrenman, can harcanmaz, ödül kazandırmaz
    void WirePoligonButton(Button btn)
    {
        if (btn == null) return;
        btn.onClick.AddListener(() =>
        {
            GameSession.IsContractMode = false;
            StartCoroutine(FadeAndLoad(GAMEPLAY_SCENE));
        });
    }

    IEnumerator FadeAndLoad(string scene)
    {
        if (fogEffect) fogEffect.StopAmbient();
        yield return StartCoroutine(FadeOut());
        SceneManager.LoadScene(scene);
    }

    // ─── Fade ────────────────────────────────────────────────────────────────

    IEnumerator FadeIn()
    {
        yield return null;
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            if (fadeOverlay) fadeOverlay.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            yield return null;
        }
        if (fadeOverlay) fadeOverlay.alpha = 0f;
    }

    IEnumerator FadeOut()
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            if (fadeOverlay) fadeOverlay.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }
        if (fadeOverlay) fadeOverlay.alpha = 1f;
    }
}
