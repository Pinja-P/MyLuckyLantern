using UnityEngine;

public class EndChase : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Spawner.instance != null && Spawner.instance.currentBeast != null)
            {
                Destroy(Spawner.instance.currentBeast);
                Spawner.instance.currentBeast = null;
            }
            else
            {
                Debug.LogWarning("Spawner instance or currentBeast is null.");

            }
        }
    }
}