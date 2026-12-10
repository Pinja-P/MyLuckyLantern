using UnityEngine;

public class FuelPickup : MonoBehaviour
{
    public float fuelAmount = 50f;
    public GameObject interactionIcon;
    public GameObject Text;

    public void Collect(Lyhty playerLyhty)
    {
        AudioManager.audioManager.PlaySFX("FuelStick_PickUp");
        playerLyhty.currentFuel = Mathf.Min(playerLyhty.currentFuel + fuelAmount, playerLyhty.fuelCapacity);

        if (interactionIcon != null) interactionIcon.SetActive(false);
        if (Text != null) Text.SetActive(false);

        gameObject.SetActive(false);
        Debug.Log("Fuel picked up");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            if (interactionIcon != null) interactionIcon.SetActive(true);
            if (Text != null) Text.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            if (interactionIcon != null) interactionIcon.SetActive(false);
            if (Text != null) Text.SetActive(false);
        }
    }

    public void AfterPlayerDeath()
    {
        gameObject.SetActive(true);
    }
}
