using NUnit.Framework.Internal.Execution;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using static UnityEditor.Experimental.GraphView.GraphView;

public class HidingPlaceTree : MonoBehaviour, IInteractable
{
    public bool IsHiding = false;
    public Sprite TreeTrunk_Empty;
    public Sprite TreeTrunk_Used;
    public GameObject Player;
    public PlayerMovement PlayerScript;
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
     
       if (IsHiding == false) // INTO HIDING
        {
            player_Pos_Before_Hiding = Player.transform.position;
            IsHiding = true;
            Player.GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<SpriteRenderer>().sprite = TreeTrunk_Used;
            Player.transform.position = transform.position;
            PlayerScript.ShutLightsOff();
            
        }
       else if (IsHiding == true) // OUT OF HIDING
       {
            IsHiding = false;
            Player.SetActive(true);
            Player.GetComponent<SpriteRenderer>().enabled = true;
            GetComponent<SpriteRenderer>().sprite = TreeTrunk_Empty;
            Player.transform.position = player_Pos_Before_Hiding;
            PlayerScript.TurnLightsOn();

        } 
    }
}
