using UnityEngine;
using System.Collections;

// Prototip — ateş etme + hedefe vurma hissini test eder.
// Sadece dürbündeyken ateş edilebilir, crosshair = ekran merkezi.
public class FireController2D : MonoBehaviour
{
    [Header("Bağlantı")]
    public ScopeAim2D scopeAim;
    public FireFlashUI fireFlash;
    public ScopeOverlayUI scopeOverlay;

    [Header("Ateş Tepmesi (her atışta)")]
    public float recoilKick = 1f;

    [Header("Mermi Değişimi (her atıştan sonra, dürbünden çıkmadan)")]
    public float cycleDuration = 1.5f;
    public float cycleTiltAngle = 18f;

    [Header("Vuruş Hissi")]
    public float hitStopDuration = 0.08f;
    [Range(0.05f, 1f)] public float hitSlowMoScale = 0.12f;
    public float hitSlowMoDuration = 0.5f;

    [Header("Şarjör (Market'te kapasite büyüyecek)")]
    public int magazineCapacity = 2;
    public float reloadDuration = 2f;  // dürbünden çıktıktan sonra dolana kadar

    public int CurrentAmmo { get; private set; }

    Camera cam;
    bool slowMoActive;
    bool reloading;

    void Awake()
    {
        cam = GetComponent<Camera>();
        CurrentAmmo = magazineCapacity;
    }

    public void Fire()
    {
        if (scopeAim == null || !scopeAim.IsScoped) return;
        if (CurrentAmmo <= 0 || reloading) return; // şarjör boş, ateş edilemez

        CurrentAmmo--;

        if (fireFlash != null) fireFlash.Flash();
        if (scopeAim != null) scopeAim.Kick(recoilKick);

        float distanceFromCamera = Mathf.Abs(cam.transform.position.z);
        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, distanceFromCamera);
        Vector3 worldPoint = cam.ScreenToWorldPoint(screenCenter);

        var hit = Physics2D.OverlapPoint(worldPoint);
        var target = hit != null ? hit.GetComponent<PrototypeTarget>() : null;

        Debug.Log("[Prototype] Ateş edildi — vurdu mu: " + (target != null) + " — kalan mermi: " + CurrentAmmo);

        if (target != null)
        {
            target.TakeHit();
            if (!slowMoActive) StartCoroutine(HitSlowMo());
        }

        StartCoroutine(FireCycleRoutine());
    }

    // Her atıştan sonra çalışır — dürbün açık kalır, şekli (daire + reticle)
    // cycleDuration kadar yana yatıp düzelir; ateş kilidi tam bu süreyle
    // senkronizedir. Bu atış şarjörü bitirdiyse, tilt bitince tam reload'a
    // (dürbünden çıkış) geçilir.
    IEnumerator FireCycleRoutine()
    {
        reloading = true;
        if (scopeOverlay != null) scopeOverlay.PlayFireCycle(cycleDuration, cycleTiltAngle);
        yield return new WaitForSecondsRealtime(cycleDuration);

        if (CurrentAmmo <= 0)
            yield return StartCoroutine(ReloadRoutine());
        else
            reloading = false;
    }

    // Oyuncu istediği an da çağırabilir (tam boşalmasını beklemeden) —
    // bu durumda beklemeden hemen dürbünden çıkar.
    public void Reload()
    {
        if (reloading || CurrentAmmo >= magazineCapacity) return;
        StartCoroutine(ReloadRoutine());
    }

    // Dürbünden çıkar, reloadDuration kadar sonra şarjörü doldurur ve
    // otomatik tekrar dürbüne girer.
    IEnumerator ReloadRoutine()
    {
        reloading = true;
        if (scopeAim != null) scopeAim.ForceUnscope();

        yield return new WaitForSecondsRealtime(reloadDuration);
        CurrentAmmo = magazineCapacity;
        reloading = false;
        Debug.Log("[Prototype] Şarjör dolduruldu: " + CurrentAmmo);

        if (scopeAim != null) scopeAim.ToggleScope(); // tekrar dürbüne gir
    }

    IEnumerator HitSlowMo()
    {
        slowMoActive = true;

        // Hit-stop: slow-mo'dan önce çok kısa bir tam donma — gerçek bir
        // "çarpma" anı hissi verir, slow-mo'nun kendisi daha yumuşak kalır.
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(hitStopDuration);

        Time.timeScale = hitSlowMoScale;
        yield return new WaitForSecondsRealtime(hitSlowMoDuration);

        Time.timeScale = 1f;
        slowMoActive = false;
    }
}
