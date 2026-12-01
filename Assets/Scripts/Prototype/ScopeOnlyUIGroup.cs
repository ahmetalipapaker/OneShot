using UnityEngine;

// Dürbün açıkken görünmesi gereken UI elemanlarını (zoom +/- gibi) toplu
// yönetir. Bilerek AYRI bir obje: hedef objelerin kendi kendini kapatması
// kendi Update() döngüsünü de durdurup bir daha açılamamasına yol açar.
public class ScopeOnlyUIGroup : MonoBehaviour
{
    public ScopeAim2D scopeAim;
    public GameObject[] targets;

    void Update()
    {
        if (scopeAim == null || targets == null) return;

        bool visible = scopeAim.IsScoped;
        foreach (var go in targets)
        {
            if (go != null && go.activeSelf != visible) go.SetActive(visible);
        }
    }
}
