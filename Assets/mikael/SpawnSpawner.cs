using UnityEngine;

public class SpawnSpawner : MonoBehaviour
{
    public GameObject Spawner;
    public GameObject Spawner2;
    public GameObject Deletor;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (Spawner != null) Spawner.SetActive(true);
        if (Spawner2 != null) Spawner2.SetActive(true);
        if (Deletor != null) Deletor.SetActive(true);

        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (GameObject obj in allObjects)
        {
            if (obj.name == "Swiper")
            {
                obj.SetActive(false);
            }
            if (obj.name == "Lepakko_Spawn")
            {
                obj.SetActive(false);
            }        
        }
    }
}
