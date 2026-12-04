using UnityEngine;

public class SpawnSpawner : MonoBehaviour
{
    public GameObject Spawner;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Spawner != null)
            {
                Spawner.SetActive(true);
            }

            
            GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            foreach (GameObject obj in allObjects)
            {
                if (obj.name == "Swiper")
                {
                    obj.SetActive(false);
                }
            }
        }
    }
}
