using UnityEngine;

public class crosshair : MonoBehaviour
{
    // Örnek: crosshair'ı etkin/devre dışı yapmak istersen
    [SerializeField] private GameObject crosshairObject;

    public void SetVisible(bool visible)
    {
        if (crosshairObject != null)
            crosshairObject.SetActive(visible);
    }
}