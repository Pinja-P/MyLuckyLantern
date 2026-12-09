using TMPro;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Player
    private Rigidbody2D playerRB;
    public bool IsHiding = false;

    [Header("Connections")]
    public Kamera CameraScript;
    public Lyhty lyhtyScript;
    public MapManager mapManager;
    

    [Header("Movement")]
    public float moveSpeed;
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    private Vector2 moveInput;
    bool OnIce = false;
    public float StayStill = 0f;
    bool SoundIsPlayin;

    //Sneak
    //public float sneakSpeed = 2f;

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
    }

    void Update()
    {
        BatCarry(); // Checks if bat has caught player

        Flip(); // Flips the player sprite

        HandleAnimations();

        if (mapManager.GoingHome == false && mapManager.GoingToOwl == true)
        {
            moveSpeed = walkSpeed;
        }
        else if (mapManager.GoingHome == true && mapManager.GoingToOwl == false)
        {
            moveSpeed = runSpeed;
        }

    }

    void FixedUpdate()
    {

        if (IsHiding == false && OnIce == false)
        {
            playerRB.linearVelocity = moveInput * moveSpeed;
        }
        else if (IsHiding == true)
        {
            playerRB.linearVelocity = moveInput * StayStill;
        }
        else if (IsHiding == false && OnIce == true)
        {
            playerRB.AddForce(moveInput * moveSpeed);
        }

        if (mapManager.GoingHome == true)
        {
            moveSpeed = runSpeed;
        }
    }

    // Input System (Makes player able to move)
    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        if (context.performed && SoundIsPlayin == false && mapManager.GoingToOwl == true)
        {
            AudioManager.audioManager.PlaySFX("Walk");
            SoundIsPlayin = true;
        }

        if (context.performed && SoundIsPlayin == false && mapManager.GoingHome == true)
        {
            AudioManager.audioManager.PlaySFX("Run");
            SoundIsPlayin = true;
        }

        if (context.canceled && SoundIsPlayin == true)
        {
            AudioManager.audioManager.sfxSource.Stop();
            SoundIsPlayin = false;
        }
        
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
        animator.SetBool("isWalking", Mathf.Abs(moveInput.x) > 0.1f || Mathf.Abs(moveInput.y) > 0.1f && mapManager.GoingToOwl == true);
        animator.SetBool("isRunning",Mathf.Abs(moveInput.x) > 0.1f || Mathf.Abs(moveInput.y) > 0.1f && mapManager.GoingHome == true);

        lanterAnimator.SetBool("LightMed", lyhtyScript.brightnessLevel == 2);
        lanterAnimator.SetBool("LightDim", lyhtyScript.brightnessLevel == 1);
        lanterAnimator.SetBool("LightBri", lyhtyScript.brightnessLevel == 3);

        if (IsHiding == true)
        {
            animator.SetBool("isHiding", true);
        }
        else if (IsHiding == false)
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