using UnityEngine;
using UnityEngine.EventSystems;

// Prototip buton tıklamalarını ScopeAim2D'ye aktarır. System.Action yerine
// enum + component referansı kullanılıyor çünkü delegate'ler Unity tarafından
// serileştirilemiyor ve Play'e girerken (domain reload) sıfırlanıyor.
public class ScopeActionRelay : MonoBehaviour, IPointerClickHandler
{
    public enum Action { ToggleScope, ZoomIn, ZoomOut }

    public ScopeAim2D target;
    public Action action;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (target == null) return;

        switch (action)
        {
            case Action.ToggleScope: target.ToggleScope(); break;
            case Action.ZoomIn: target.ZoomIn(); break;
            case Action.ZoomOut: target.ZoomOut(); break;
        }
    }
}
