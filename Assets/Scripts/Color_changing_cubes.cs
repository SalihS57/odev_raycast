using UnityEngine;

public class Color_changing_cubes : MonoBehaviour, IInteractable
{
    public Material[] materials;
    private Renderer cubeRenderer;
    private int currentMaterialIndex = 0;
    
    // Puzzle Manager'a referans
    public static event System.Action OnCubeColorChanged;
    
    void Start()
    {
        cubeRenderer = GetComponent<Renderer>();
        cubeRenderer.material = materials[0];
        currentMaterialIndex = 0;
    }

    public void Interact()
    {
        ChangeColor();
    }

    void ChangeColor()
    {
        currentMaterialIndex = (currentMaterialIndex + 1) % materials.Length;
        cubeRenderer.material = materials[currentMaterialIndex];
        Debug.Log($"Renk degisti - Yeni indeks: {currentMaterialIndex}");
        
        // Renk değiştiğinde event'i tetikle
        OnCubeColorChanged?.Invoke();
    }
    
    // Mevcut materyal indeksini döndür
    public int GetCurrentMaterialIndex()
    {
        return currentMaterialIndex;
    }
}