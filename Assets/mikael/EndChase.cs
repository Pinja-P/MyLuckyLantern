using UnityEngine;

public class EndChase : MonoBehaviour
{   
    public Animator animator;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Spawner.currentBeast != null)
            {
                Destroy(Spawner.currentBeast);
                Spawner.currentBeast = null;
                AudioManager.audioManager.musicSource.Stop();
                AudioManager.audioManager.PlayMusic("Ambience");
                AudioManager.audioManager.PlaySFX("Monster_Roar");
            }
            else
            {
                Debug.LogWarning("Spawner instance or currentBeast is null.");
            }
        }
        
    }
}
