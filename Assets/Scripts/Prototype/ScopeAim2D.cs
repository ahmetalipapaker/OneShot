using UnityEngine;

// Prototip — dürbün aç/kapa + dürbündeyken sağa/sola bakma hissini test eder.
// DÜRBÜN butonuna basınca ToggleScope() çağrılır (zoom açılır/kapanır).
// Scoped haldeyken ekranda sürüklemek kamerayı her yöne kaydırır.
[RequireComponent(typeof(Camera))]
public class ScopeAim2D : MonoBehaviour
{
    [Header("Zoom (kademeli — fare tekerleği ile geçiş)")]
    public float normalOrthoSize = 5f;
    public float[] zoomLevels = { 3f, 2f, 1.2f };
    public float zoomSpeed = 8f;
    public float zoomStepCooldown = 0.15f;

    [Header("Pan (dürbün içindeyken her yöne bakma)")]
    public float panSpeed = 0.02f;
    public float panLimitX = 4f;
    public float panLimitY = 3f;

    [Header("Nefes Döngüsü (salınım buna bağlı, rastgele değil)")]
    public float breathPeriod = 3.5f;      // bir nefes alıp-verme süresi (sn)
    public float breathSwayAmount = 0.1f;  // normal nefesteyken dikey salınım

    [Header("Nefes Tutma")]
    public float maxBreathHold = 3f;                      // kaç saniye tutabilirsin
    public float breathRecoverySpeed = 0.6f;              // bırakınca ne kadar hızlı dolar (0-1/sn)
    [Range(0f, 1f)] public float breathHoldSwayMultiplier = 0.12f; // tutarken salınım ne kadar azalır
    public KeyCode breathTestKey = KeyCode.Space; // Editor'de tek fareyle test kolaylığı — mobilde kullanılmaz

    [Header("Tetik Tepmesi (Recoil)")]
    public float recoilRecoverySpeed = 7f;

    public bool IsScoped { get; private set; }
    public bool IsHoldingBreath { get; private set; }
    public float BreathRemaining01 { get; private set; } = 1f;

    Camera cam;
    float targetSize;
    Vector3 startPos;
    Vector3 basePosition;   // pan'ın yönettiği "mantıksal" pozisyon
    Vector3 recoilOffset;   // Kick() ile anlık eklenen, zamanla sönen tepme
    Vector3 swayOffset;     // dürbündeyken nefes döngüsüne bağlı salınım
    Vector3 lastDragScreenPos;
    bool dragging;
    int zoomIndex;
    float zoomStepTimer;
    float breathPhaseSeed;
    bool uiBreathHeld; // BreathHoldRelay'in (ekrandaki buton) bastığı durum

    void Awake()
    {
        cam = GetComponent<Camera>();
        startPos = transform.position;
        basePosition = startPos;
        targetSize = normalOrthoSize;
        cam.orthographicSize = normalOrthoSize;
        breathPhaseSeed = Random.Range(0f, 10f);
    }

    void Update()
    {
        float currentLevel = (zoomLevels != null && zoomLevels.Length > 0)
            ? zoomLevels[Mathf.Clamp(zoomIndex, 0, zoomLevels.Length - 1)]
            : normalOrthoSize;
        targetSize = IsScoped ? currentLevel : normalOrthoSize;
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, Time.deltaTime * zoomSpeed);

        if (IsScoped)
        {
            HandlePan();
            HandleZoomStep();
            UpdateBreathHoldState();
            UpdateBreath();
            UpdateSway();
        }
        else
        {
            dragging = false;
            IsHoldingBreath = false;
            swayOffset = Vector3.zero;
        }

        // Time.unscaledDeltaTime: hit-stop/slow-mo sırasında da gerçek zamanlı
        // toparlansın, donmuş kalmasın.
        recoilOffset = Vector3.Lerp(recoilOffset, Vector3.zero, Time.unscaledDeltaTime * recoilRecoverySpeed);

        transform.position = basePosition + swayOffset + recoilOffset;
    }

    void UpdateBreath()
    {
        if (IsHoldingBreath)
        {
            BreathRemaining01 -= Time.unscaledDeltaTime / maxBreathHold;
            if (BreathRemaining01 <= 0f)
            {
                BreathRemaining01 = 0f;
                IsHoldingBreath = false; // nefes bitti, zorla bırak
            }
        }
        else if (BreathRemaining01 < 1f)
        {
            BreathRemaining01 = Mathf.Min(1f, BreathRemaining01 + Time.unscaledDeltaTime * breathRecoverySpeed);
        }
    }

    // Rastgele değil: gerçek bir sinüs eğrisiyle nefes alıp-verme simüle
    // ediliyor. Nefes tutulunca bu eğrinin genliği neredeyse sıfırlanır.
    void UpdateSway()
    {
        float phase = (Time.unscaledTime + breathPhaseSeed) / breathPeriod * Mathf.PI * 2f;
        float breathCurve = Mathf.Sin(phase);

        float multiplier = IsHoldingBreath ? breathHoldSwayMultiplier : 1f;

        float y = breathCurve * breathSwayAmount * multiplier;
        float x = Mathf.Sin(phase * 0.5f + 1.3f) * breathSwayAmount * 0.4f * multiplier;
        swayOffset = new Vector3(x, y, 0f);
    }

    // Ekrandaki NEFES TUT butonu basılı tutulduğunda çağrılır/bırakılır.
    public void SetUIBreathHeld(bool held)
    {
        uiBreathHeld = held;
    }

    // Buton (dokunmatik) ve test tuşu (klavye) ikisi de nefes tutabilir —
    // Editor'de tek fareyle hem NEFES TUT'u basılı tutup hem ATEŞ'e
    // tıklayamadığın için: Space'i klavyeyle, ATEŞ'i fareyle kullanabilirsin.
    void UpdateBreathHoldState()
    {
        bool wantsHold = uiBreathHeld || Input.GetKey(breathTestKey);
        IsHoldingBreath = wantsHold && BreathRemaining01 > 0f;
    }

    void HandleZoomStep()
    {
        if (zoomLevels == null || zoomLevels.Length == 0) return;

        zoomStepTimer -= Time.deltaTime;
        if (zoomStepTimer > 0f) return;

        float scroll = Input.mouseScrollDelta.y;
        if (scroll > 0.01f) { ZoomIn(); zoomStepTimer = zoomStepCooldown; }
        else if (scroll < -0.01f) { ZoomOut(); zoomStepTimer = zoomStepCooldown; }
    }

    public void ZoomIn()
    {
        zoomIndex = Mathf.Min(zoomIndex + 1, zoomLevels.Length - 1);
    }

    public void ZoomOut()
    {
        zoomIndex = Mathf.Max(zoomIndex - 1, 0);
    }

    void HandlePan()
    {
        if (Input.GetMouseButtonDown(0))
        {
            dragging = true;
            lastDragScreenPos = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            dragging = false;
        }

        if (!dragging) return;

        Vector3 delta = Input.mousePosition - lastDragScreenPos;
        lastDragScreenPos = Input.mousePosition;

        float newX = basePosition.x - delta.x * panSpeed;
        float newY = basePosition.y - delta.y * panSpeed;
        newX = Mathf.Clamp(newX, startPos.x - panLimitX, startPos.x + panLimitX);
        newY = Mathf.Clamp(newY, startPos.y - panLimitY, startPos.y + panLimitY);
        basePosition = new Vector3(newX, newY, basePosition.z);
    }

    // Ateş edilince çağrılır — yukarı + hafif rastgele yana bir anlık tepme,
    // sonra recoilRecoverySpeed ile yumuşakça toparlanır (gerçek silah tepmesi gibi).
    public void Kick(float amount)
    {
        recoilOffset += new Vector3(Random.Range(-amount, amount) * 0.3f, amount, 0f);
    }

    public void ToggleScope()
    {
        IsScoped = !IsScoped;
        if (IsScoped)
            zoomIndex = 0;
        else
            basePosition = startPos; // dürbün kapanınca kamera merkeze dönsün
    }

    // Reload gibi oyuncu dışı sebeplerle dürbünden zorla çıkarmak için —
    // ToggleScope()'un aksine mevcut duruma bakmadan hep "kapat" uygular.
    public void ForceUnscope()
    {
        if (!IsScoped) return;
        IsScoped = false;
        basePosition = startPos;
    }
}
