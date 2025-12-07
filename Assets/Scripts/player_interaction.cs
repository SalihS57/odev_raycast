using UnityEngine;

public class player_interaction : MonoBehaviour
{
    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private LayerMask interactionLayer;
    [SerializeField] private bool requireKeyPress = true;
    public crosshair crosshair;
    
    void Update()
    {
        if (requireKeyPress && !Input.GetKeyDown(KeyCode.E))
            return;

        RaycastHit hit;
        Debug.DrawLine(transform.position, transform.position + transform.forward * interactionDistance, Color.red);

        if (Physics.Raycast(transform.position, transform.forward, out hit, interactionDistance, interactionLayer))
        {
            // Önce parent'ta ara
            IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
            
            // Bulamazsan child'da ara
            if(interactable == null)
            {
                interactable = hit.collider.GetComponent<IInteractable>();
            }
            
            if(interactable != null)
            {
                interactable.Interact();
            }
        }
    }
}