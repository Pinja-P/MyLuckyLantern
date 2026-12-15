using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject BeastPrefab;
    public Vector2 spawnOffset = new Vector2(3f, 0f);
    public Color gizmoColor = Color.green;
    public float gizmoRadius = 0.5f;
    public static GameObject currentBeast;
    internal static Spawner instance;

    private void Awake()
    {
        instance = this;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Spawn();
            AudioManager.audioManager.PlayMusic("Beast");
            AudioManager.audioManager.PlaySFX("Monster_Roar");
        }
    }

    public void Spawn()
    {
        if (BeastPrefab == null || currentBeast != null) return;
        Vector2 worldSpawnPosition = transform.TransformPoint(spawnOffset);
        
        currentBeast = Instantiate(BeastPrefab, worldSpawnPosition, Quaternion.identity);
        
        if (DeathManager.Death != null)
        {
            DeathManager.Death.Beast = currentBeast.GetComponent<BeastChase>();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Vector2 worldSpawnPosition = transform.TransformPoint(spawnOffset);
        Gizmos.DrawWireSphere(worldSpawnPosition, gizmoRadius);
        Gizmos.DrawLine(transform.position, worldSpawnPosition);
    }
}
