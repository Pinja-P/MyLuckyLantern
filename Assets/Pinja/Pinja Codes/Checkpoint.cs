using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public BoxCollider2D trigger;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            DeathManager.Death.respawnPoint = transform;
            DeathManager.Death.SaveCheckpointFuel();
            trigger.enabled = false;
            Debug.Log("New Checkpoint Set");
        }
    }
}
