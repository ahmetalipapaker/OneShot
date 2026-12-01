using UnityEngine;
using UnityEngine.UI;

// Şarjör göstergesi — "kalan / kapasite" formatında, her zaman görünür
// (reload sırasında 0'a düştüğünü de görmek gerekiyor).
public class AmmoCounterUI : MonoBehaviour
{
    public FireController2D fireController;
    public Text label;

    void Update()
    {
        if (fireController == null || label == null) return;
        label.text = fireController.CurrentAmmo + " / " + fireController.magazineCapacity;
    }
}
