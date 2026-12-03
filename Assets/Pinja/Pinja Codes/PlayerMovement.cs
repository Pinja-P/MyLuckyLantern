using TMPro;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Player
    private Rigidbody2D playerRB;

    [Header("Connections")]
    public Kamera CameraScript;
    public Lyhty lyhtyScript;
    public HidingPlaceTree Trunk;

    [Header("Movement")]
    public float moveSpeed;
    public float walkSpeed = 5f;
    private Vector2 moveInput;
    bool OnIce = false;
    public float StayStill = 0f;

    //Sneak
    public float sneakSpeed = 2f;

    [Header("Bat")]
    public bool batCarry = false;
    public GameObject batCarrier;

    [Header("Animation")]
    public Animator animator;
    public Animator lanterAnimator;
    float facingDirection = 1;

    [Header("Lights")]
    public GameObject[] Lights;

    void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
        moveSpeed = walkSpeed;
        Trunk = GameObject.FindGameObjectWithTag("Trunk").GetComponent<HidingPlaceTree>();
    }

    void Update()
    {
        BatCarry(); // Checks if bat has caught player

        Flip(); // Flips the player sprite

        HandleAnimations(); 

    }

    void FixedUpdate()
    {
        if (Trunk != null)
        {
            if (Trunk.IsHiding == false && OnIce == false)
            {
                playerRB.linearVelocity = moveInput * moveSpeed;
            }
            else if (Trunk.IsHiding == true)
            {
                playerRB.linearVelocity = moveInput * StayStill;
            }
            else if (Trunk.IsHiding == false && OnIce == true)
            {
                playerRB.AddForce(moveInput * moveSpeed);
            }
        }
        else
        {
            playerRB.linearVelocity = moveInput * moveSpeed;
        } 
    }

    // Input System (Makes player able to move)
    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }


    public void BatCarry()
    {
        if (batCarry)
        {
            CameraScript.StopCamera();
        }
        if (batCarry)
        {
            if (batCarrier == null)
            {
                batCarry = false;
                return;
            }

            transform.position = batCarrier.transform.position;
            return;
        }
    }

    void HandleAnimations()
    {
        animator.SetBool("isIdle", Mathf.Abs(moveInput.x) < 0.1 && Mathf.Abs(moveInput.y) < 0.1);
        animator.SetBool("isWalking", Mathf.Abs(moveInput.x) > 0.1f || Mathf.Abs(moveInput.y) > 0.1f);

        lanterAnimator.SetBool("LightMed", lyhtyScript.brightnessLevel == 2);
        lanterAnimator.SetBool("LightDim", lyhtyScript.brightnessLevel == 1);
        lanterAnimator.SetBool("LightBri", lyhtyScript.brightnessLevel == 3);

        if (Trunk.IsHiding == true)
        {
            animator.SetBool("isHiding", true);
        }
        else if (Trunk.IsHiding == false)
        {
            animator.SetBool("isHiding", false);
        }
    }

    // Flips Player sprite when moving left or right
    private void Flip()
    {
        if(moveInput.x > 0.1f )
        {
            facingDirection = 1;
        }
        else if (moveInput.x < -0.1f)
        {
            facingDirection = -1;
        }

        transform.localScale = new Vector3(facingDirection, 1, 1);
    }

    // Checks if player is on ice so sliding effect can work
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Lake"))
        {
            OnIce = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Lake"))
        {
            OnIce = false;
        }
    }

    public void ShutLightsOff()
    {
        foreach(GameObject x in Lights)
        {
            x.SetActive(false);
        }
    }
    public void TurnLightsOn()
    {
        foreach (GameObject x in Lights)
        {
            x.SetActive(true);
        }
    }


    /*   // Sneak if putton is held down
       public void Sneak(InputAction.CallbackContext context)
       {
           if (context.performed && !batCarry)
           {
               moveSpeed = sneakSpeed;
               Debug.Log("Sneaking");
           }

           if (context.canceled && !batCarry)
           {
               moveSpeed = walkSpeed;
               Debug.Log("Walking");
           }

       }  */

}