using UnityEngine;

public class Spawner : MonoBehaviour
{
   
    public GameObject BeastPrefab;
    
    public Vector2 spawnOffset = new Vector2(3f, 0f);
    

   
    public Color gizmoColor = Color.green;
    public float gizmoRadius = 0.5f;

    private bool hasSpawned = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasSpawned) return;

        if (other.CompareTag("Player"))
        {
            Spawn();
            hasSpawned = true;
        }
    }

    public void Spawn()
    {
        if (BeastPrefab == null) return;

        
        Vector2 worldSpawnPosition = transform.TransformPoint(spawnOffset);
        Instantiate(BeastPrefab, worldSpawnPosition, Quaternion.identity);
    }

   
    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Vector2 worldSpawnPosition = transform.TransformPoint(spawnOffset);

        Gizmos.DrawWireSphere(worldSpawnPosition, gizmoRadius);
        Gizmos.DrawLine(transform.position, worldSpawnPosition);
    }
}