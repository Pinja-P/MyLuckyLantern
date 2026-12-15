using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
    private IInteractable interactableInRange = null; // Closest Interactable
    public GameObject[] Icons;
    public MapManager mapManager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (GameObject icon in Icons)
        {
            icon.SetActive(false);
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            interactableInRange?.Interact();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // check if collided object is interactable
        if (collision.TryGetComponent(out IInteractable interactable))
        {
            if (mapManager.GoingHome == false)
            {
                interactableInRange = interactable;
                IconOn();
            }
            
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable == interactableInRange)
        {
            interactableInRange = null;
            IconOff();
        }
    }

    void IconOn()
    {
        foreach(GameObject icon in Icons)
        {
            icon.SetActive(true);
        }
    }
    void IconOff()
    {
        foreach (GameObject icon in Icons)
        {
            icon.SetActive(false);
        }
    }
}
