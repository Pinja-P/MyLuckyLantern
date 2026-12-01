using UnityEngine;

public class BeastGrapHand : MonoBehaviour
{   public GameObject targetPlayer;
    public bool carryingPlayer;

    void Start()
    {
        targetPlayer = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!carryingPlayer && collision.gameObject.tag == "Player")
        {
            carryingPlayer = true;
            collision.gameObject.GetComponent<PlayerMovement>().batCarry = true;
            collision.gameObject.GetComponent<PlayerMovement>().batCarrier = gameObject;


            Debug.Log("Player collided with BeastGrapHand");
        }
    }
}
