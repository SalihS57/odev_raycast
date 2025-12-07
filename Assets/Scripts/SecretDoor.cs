using UnityEngine;

public class DoorPuzzleManager : MonoBehaviour
{
    [Header("Küpler")]
    public Color_changing_cubes cube1;
    public Color_changing_cubes cube2;
    public Color_changing_cubes cube3;
    public Color_changing_cubes cube4;
    
    [Header("Doğru Kombinasyon (Materyal İndeksleri)")]
    public int correctIndex1 = 0;
    public int correctIndex2 = 1;
    public int correctIndex3 = 2;
    public int correctIndex4 = 3;
    
    [Header("Kapı")]
    private Renderer doorRenderer;
    private Collider doorCollider;
    void Start()
    {
        doorRenderer = GetComponent<Renderer>();
        doorCollider = GetComponent<Collider>();
    }
    
    void OnEnable()
    {
        Color_changing_cubes.OnCubeColorChanged += CheckCombination;
    }
    
    void OnDisable()
    {
        Color_changing_cubes.OnCubeColorChanged -= CheckCombination;
    }
    
void CheckCombination()
{
    bool isCorrect = cube1.GetCurrentMaterialIndex() == correctIndex1 &&
                    cube2.GetCurrentMaterialIndex() == correctIndex2 &&
                    cube3.GetCurrentMaterialIndex() == correctIndex3 &&
                    cube4.GetCurrentMaterialIndex() == correctIndex4;
    
    if (isCorrect)
    {
        Debug.Log("Doğru kombinasyon! Kapı açılıyor...");
        OpenDoor();
    }
}
    
    void OpenDoor()
    {
        // Renderer'ı kapat
        doorRenderer.enabled = false;
        // Collider'ı kapat
        doorCollider.enabled = false;
    }
}