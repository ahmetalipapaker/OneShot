using UnityEngine;
using UnityEngine.EventSystems;

// Nefes tutma butonu için — tek tık değil, basılı tutma gerekiyor.
public class BreathHoldRelay : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public ScopeAim2D target;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (target != null) target.SetUIBreathHeld(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (target != null) target.SetUIBreathHeld(false);
    }
}
