using UnityEngine;
using UnityEngine.InputSystem;

public class FuelPickupper : MonoBehaviour
{
    public Lyhty playerLyhty;
    private FuelPickup currentFuel;

    private void Start()
    {
        if (playerLyhty == null)
        {
           
            playerLyhty = GetComponentInParent<Lyhty>();
        }
    }

    public void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Fuel"))
        {
            currentFuel = collision.GetComponent<FuelPickup>();
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Fuel") && collision.GetComponent<FuelPickup>() == currentFuel)
        {
            currentFuel = null;
        }
    }

    // Hook your Player Input event to this child object's OnPickUp method
    public void OnPickUp(InputAction.CallbackContext context)
    {
        if (context.performed && currentFuel != null && playerLyhty != null)
        {
            currentFuel.Collect(playerLyhty);
            currentFuel = null;
        }
    }
}
