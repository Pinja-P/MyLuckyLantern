using UnityEngine;

public class SelfTalk_trigger : MonoBehaviour
{
    public GameObject selfTalkUI;
    public GameObject player;
    public MouseTalk mouseTalk;

    [System.Obsolete]
    void Start()
    {
        if (mouseTalk == null)
        {
            mouseTalk = FindObjectOfType<MouseTalk>();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (IsPlayer(other))
        {
            StartSelfTalk();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (IsPlayer(other))
        {
            StopSelfTalk();
        }
    }

    bool IsPlayer(Collider2D other)
    {
        return other != null &&
            ((player != null && other.gameObject == player) ||
             other.CompareTag("Player"));
    }

    void StartSelfTalk()
    {
        if (mouseTalk != null)
        {
            mouseTalk.ShowSelfTalkFromTrigger();
        }
        else if (selfTalkUI != null)
        {
            selfTalkUI.SetActive(true);
        }
    }

    void StopSelfTalk()
    {
        if (mouseTalk != null)
        {
            mouseTalk.HideSelfTalk();
        }
        else if (selfTalkUI != null)
        {
            selfTalkUI.SetActive(false);
        }
    }
}
