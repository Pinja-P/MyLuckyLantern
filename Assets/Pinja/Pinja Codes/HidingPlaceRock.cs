using NUnit.Framework.Internal.Execution;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using static UnityEditor.Experimental.GraphView.GraphView;

public class HidingPlaceRock : MonoBehaviour, IInteractable
{
    public Sprite Rocks_Empty;
    public Sprite Rocks_Used;
    public GameObject Player;
    public PlayerMovement PlayerScript;
    public HidingPlaceTree Trunk;
    Vector3 player_Pos_Before_Hiding;


    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        PlayerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
    }

    public bool CanInteract()
    {
        throw new System.NotImplementedException();
    }

    public void Interact()
    {
        Hide();
    }

    private void Hide()
    {
     
       if (Trunk.IsHiding == false) // INTO HIDING
        {
            player_Pos_Before_Hiding = Player.transform.position; // Saves player position
            Trunk.IsHiding = true;
            Player.GetComponent<SpriteRenderer>().enabled = false; // Hides player sprite
            //GetComponent<SpriteRenderer>().sprite = Rocks_Used; // Changes rocks sprite
            Player.transform.position = transform.position; // Moves player to hide position
            PlayerScript.ShutLightsOff(); // Turns the lantern off
            
        }
       else if (Trunk.IsHiding == true) // OUT OF HIDING
       {
            Trunk.IsHiding = false;

            Player.GetComponent<SpriteRenderer>().enabled = true; // Makes player sprite visible
            //GetComponent<SpriteRenderer>().sprite = Rocks_Empty; // Changes rocks sprite
            Player.transform.position = player_Pos_Before_Hiding; // Puts player back to saved position
            PlayerScript.TurnLightsOn(); // Turns lantern on

        } 
    }
}
