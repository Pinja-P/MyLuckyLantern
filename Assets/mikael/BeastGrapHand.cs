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
    public void GrapPlayer()
    {
       targetPlayer.GetComponent<PlayerMovement>().BeastDeath();


    }
    public void ReleasePlayer()
    {
        targetPlayer.GetComponent<DeathManager>().GenericDeath();


    }
}
