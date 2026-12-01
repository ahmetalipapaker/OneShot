using UnityEngine;

public class LivesManager : MonoBehaviour
{
    public static LivesManager Instance { get; private set; }

    public const int   MaxLives     = 6;
    public const float RegenSeconds = 3600f; // 1 saat

    private const string KEY_LIVES = "lives_count";
    private const string KEY_TICKS = "lives_ticks"; // ilk can kaybedilen an (DateTime.Ticks)

    public int   Lives                { get; private set; }
    public float SecondsUntilNextLife { get; private set; }

    public event System.Action OnLivesChanged;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadAndRecover();
    }

    void Update()
    {
        if (Lives >= MaxLives) { SecondsUntilNextLife = 0f; return; }

        long baseTicks = long.Parse(PlayerPrefs.GetString(KEY_TICKS, "0"));
        if (baseTicks == 0) return;

        var   baseTime = new System.DateTime(baseTicks);
        float elapsed  = (float)(System.DateTime.Now - baseTime).TotalSeconds;
        int   recovered = Mathf.FloorToInt(elapsed / RegenSeconds);

        if (recovered > 0)
        {
            int added = Mathf.Min(MaxLives - Lives, recovered);
            Lives += added;

            if (Lives >= MaxLives)
            {
                PlayerPrefs.DeleteKey(KEY_TICKS);
            }
            else
            {
                var newBase = baseTime.AddSeconds(recovered * RegenSeconds);
                PlayerPrefs.SetString(KEY_TICKS, newBase.Ticks.ToString());
            }
            PlayerPrefs.SetInt(KEY_LIVES, Lives);
            PlayerPrefs.Save();
            OnLivesChanged?.Invoke();
        }

        if (Lives < MaxLives)
        {
            long currentBase = long.Parse(PlayerPrefs.GetString(KEY_TICKS, "0"));
            if (currentBase != 0)
            {
                float sinceBase = (float)(System.DateTime.Now - new System.DateTime(currentBase)).TotalSeconds;
                SecondsUntilNextLife = Mathf.Max(0f, RegenSeconds - (sinceBase % RegenSeconds));
            }
        }
        else SecondsUntilNextLife = 0f;
    }

    void LoadAndRecover()
    {
        Lives = PlayerPrefs.GetInt(KEY_LIVES, MaxLives);
        if (Lives >= MaxLives) return;

        long baseTicks = long.Parse(PlayerPrefs.GetString(KEY_TICKS, "0"));
        if (baseTicks == 0) return;

        float elapsed  = (float)(System.DateTime.Now - new System.DateTime(baseTicks)).TotalSeconds;
        int   recovered = Mathf.Min(MaxLives - Lives, Mathf.FloorToInt(elapsed / RegenSeconds));

        if (recovered > 0)
        {
            Lives += recovered;
            if (Lives >= MaxLives)
                PlayerPrefs.DeleteKey(KEY_TICKS);
            else
            {
                var newBase = new System.DateTime(baseTicks).AddSeconds(recovered * RegenSeconds);
                PlayerPrefs.SetString(KEY_TICKS, newBase.Ticks.ToString());
            }
            PlayerPrefs.SetInt(KEY_LIVES, Lives);
            PlayerPrefs.Save();
        }
    }

    // Görev başarısız → 1 can harca
    public bool SpendLife()
    {
        if (Lives <= 0) return false;

        if (Lives == MaxLives)
            PlayerPrefs.SetString(KEY_TICKS, System.DateTime.Now.Ticks.ToString());

        Lives--;
        PlayerPrefs.SetInt(KEY_LIVES, Lives);
        PlayerPrefs.Save();
        OnLivesChanged?.Invoke();
        return true;
    }

    // Market / reklam ile can ekle
    public void AddLives(int amount = 1)
    {
        bool wasFull = Lives >= MaxLives;
        Lives = Mathf.Min(MaxLives, Lives + amount);
        if (Lives >= MaxLives) PlayerPrefs.DeleteKey(KEY_TICKS);
        PlayerPrefs.SetInt(KEY_LIVES, Lives);
        PlayerPrefs.Save();
        if (!wasFull || amount > 0) OnLivesChanged?.Invoke();
    }

    public bool HasLife() => Lives > 0;
}
