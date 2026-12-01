using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    private const string KEY_BALANCE   = "currency_balance";
    private const int    START_BALANCE = 1250;

    public int Balance { get; private set; }

    public event System.Action OnBalanceChanged;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Balance = PlayerPrefs.GetInt(KEY_BALANCE, START_BALANCE);
    }

    public bool Spend(int amount)
    {
        if (amount <= 0 || Balance < amount) return false;
        Balance -= amount;
        Save();
        return true;
    }

    public void Earn(int amount)
    {
        if (amount <= 0) return;
        Balance += amount;
        Save();
    }

    public bool CanAfford(int amount) => Balance >= amount;

    void Save()
    {
        PlayerPrefs.SetInt(KEY_BALANCE, Balance);
        PlayerPrefs.Save();
        OnBalanceChanged?.Invoke();
    }
}
