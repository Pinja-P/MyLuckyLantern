using NUnit.Framework.Internal.Execution;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class HidingPlaceTree : MonoBehaviour, IInteractable
{
    public bool IsHiding = false;
    public Sprite TreeTrunk_Empty;
    public Sprite TreeTrunk_Used;
    public GameObject Player;

    void Start()
    {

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
        if (IsHiding == false)
        {
            IsHiding = true;
            Player.SetActive(false);
            GetComponent<SpriteRenderer>().sprite = TreeTrunk_Used;
        }
        if (IsHiding == true)
        {
            IsHiding = true;
            Player.SetActive(true);
            GetComponent<SpriteRenderer>().sprite = TreeTrunk_Empty;
        } 
    }
}
