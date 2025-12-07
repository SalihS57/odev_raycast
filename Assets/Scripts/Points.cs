using UnityEngine;

public class Points : MonoBehaviour, IInteractable

{
    private Renderer mRenderer;
    private bool IsActive = true;
    private float cd = 5f;
    public void Awake()
    {
        mRenderer = GetComponent<Renderer>();
    }
    void Update() {

        if(cd  <= Time.time && mRenderer.enabled == false)
                {
                    mRenderer.enabled = true;
                    Debug.Log("gosterildi" + cd );
                    IsActive = true;
                    return;
                }
    }
        public void Interact()
        {
            Toggle();
        }

        public void Toggle()
        {
                if(IsActive  == true)
                {
                    mRenderer.enabled = false;
                    Debug.Log("gizlendi");
                    UI_Points.instance.AddPoints(5);
                    IsActive = false;
                    cd = 5f + Time.time;
                    return;
                }                
        }
}