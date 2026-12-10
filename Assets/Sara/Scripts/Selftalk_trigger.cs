using UnityEngine;

public class SelfTalk_trigger : MonoBehaviour
{
    public GameObject selfTalkUI;
    public GameObject player;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == player)
        {
            StartSelfTalk();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject == player)
        {
            StopSelfTalk();
        }
    }

    void StartSelfTalk()
    {
        if (selfTalkUI != null)
        {
            selfTalkUI.SetActive(true);
        }
    }

    void StopSelfTalk()
    {
        if (selfTalkUI != null)
        {
            selfTalkUI.SetActive(false);
        }
    }
}
