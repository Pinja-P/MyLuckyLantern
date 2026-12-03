using UnityEngine;

public class SpawnSpawner : MonoBehaviour
{
    public GameObject Spawner;
   

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Spawner.SetActive(true);
        }  
    }
}
