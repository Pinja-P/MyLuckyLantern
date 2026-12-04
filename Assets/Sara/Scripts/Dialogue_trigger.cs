using UnityEngine;

public class Dialogue_trigger : MonoBehaviour
{
    public GameObject dialogueSystem;
    public GameObject player;
    public GameObject owl;
    public MapManager mapManager;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == player)
        {
            StartDialogue();
            mapManager.ChangeToChaseMap();
        }
    }

    void StartDialogue()
    {
        if (dialogueSystem != null)
        {
            dialogueSystem.SetActive(true);
        }
    }
}
