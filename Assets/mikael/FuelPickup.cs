using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class FuelPickup : MonoBehaviour
{   
   
    public float fuelAmount = 50f;

    public bool pickupAllowed;
    public Lyhty playerLyhty;
    public GameObject interactionIcon;
    public GameObject Text;
    public void PickUp(InputAction.CallbackContext context)
    {       Debug.Log("Fuel pickup attempted");
        Debug.Log(pickupAllowed);
        if (pickupAllowed && context.performed && playerLyhty != null)
        {
            AudioManager.audioManager.PlaySFX("FuelStick_PickUp");
            playerLyhty.currentFuel = Mathf.Min(playerLyhty.currentFuel + fuelAmount, playerLyhty.fuelCapacity);
            gameObject.SetActive(false);
            Debug.Log("Fuel picked up");
        }
    }


    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            playerLyhty = other.GetComponent<Lyhty>();
            pickupAllowed = true;
            interactionIcon.SetActive(true);
            Text.SetActive(true);
            Debug.Log("Player entered trigger");
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            playerLyhty = null;
            pickupAllowed = false;
            interactionIcon.SetActive(false);
            Text.SetActive(false);
            Debug.Log("Player exited trigger");
        }
    }
    public void AfterPlayerDeath()
    {
        gameObject.SetActive(true);
    }
}
