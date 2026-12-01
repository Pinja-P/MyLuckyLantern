using UnityEngine;

public class Lake : MonoBehaviour
{
    public static Lake LakeScript;

    public bool OnIce = false;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("ON ICE");
            OnIce = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("ON LAND");
            OnIce = false;
        }
    }
}
