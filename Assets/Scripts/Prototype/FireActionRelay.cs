using UnityEngine;
using UnityEngine.EventSystems;

// ScopeActionRelay ile aynı sebepten (System.Action serileşmiyor) ayrı,
// küçük bir relay: FireController2D üzerindeki Fire()/Reload()'ı tetikler.
public class FireActionRelay : MonoBehaviour, IPointerClickHandler
{
    public enum Action { Fire, Reload }

    public FireController2D target;
    public Action action = Action.Fire;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (target == null) return;

        if (action == Action.Fire) target.Fire();
        else target.Reload();
    }
}
