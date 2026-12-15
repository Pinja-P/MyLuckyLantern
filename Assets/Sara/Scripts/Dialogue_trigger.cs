using UnityEngine;

public class Dialogue_trigger : MonoBehaviour
{
    public GameObject dialogueSystem;
    public GameObject player;
    public MapManager mapManager;
    public GameObject LanternUI;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == player)
        {
            LanternUI.SetActive(false);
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
