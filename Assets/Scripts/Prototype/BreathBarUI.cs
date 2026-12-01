using UnityEngine;
using UnityEngine.UI;

// Nefes tutma göstergesi — ScopeAim2D.BreathRemaining01'i bir dolgu barına yansıtır.
public class BreathBarUI : MonoBehaviour
{
    public ScopeAim2D scopeAim;
    public Image fillImage;
    public Color fullColor = new Color(0.25f, 0.55f, 0.95f);
    public Color emptyColor = new Color(0.9f, 0.2f, 0.2f);

    void Update()
    {
        if (scopeAim == null || fillImage == null) return;

        float t = scopeAim.BreathRemaining01;
        fillImage.fillAmount = t;
        fillImage.color = Color.Lerp(emptyColor, fullColor, t);
    }
}
