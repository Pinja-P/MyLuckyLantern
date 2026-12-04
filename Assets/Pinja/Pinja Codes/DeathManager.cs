using UnityEngine;

public class DeathManager : MonoBehaviour
{
    [Header("Scripts")]
    public static DeathManager Death;
    public PlayerMovement playerMov;
    public Lepakko_chase lepakko;
    public BeastChase Beast;
    public Kamera CameraScript;

    [Header("Player")]
    public Rigidbody2D rb;
    public GameObject Player;
    public GameObject FallingPlayer;

    [Header("Other")]
    public Transform respawnPoint;
    public PauseMenu pauseMenu;
    float lastDeathTime;
    public GameObject DeathScreen;

    

    private void Awake()
    {
        Death = this;
        DeathScreen.SetActive(false);
    }


     private void OnTriggerEnter2D(Collider2D collision)
     {
         if (collision.CompareTag("Death") && !playerMov.batCarry && Time.time - lastDeathTime > 1)
         {
            if (Beast != null) Beast.AfterPlayerDeath();

            Debug.Log("You Died By Fox");

            DeathScreen.SetActive(true); // Makes death screen menu visible

            transform.position = respawnPoint.position; // Moves player to checkpoint

            lastDeathTime = Time.time;

            PausePlayer();
         }

         if (collision.CompareTag("Death") && playerMov.batCarry && Time.time - lastDeathTime > 1)
         {
            Debug.Log("You Died By Bat");
            

            playerMov.batCarry = false;  // Resets bat stuff
            lepakko.StopChasing();

            DeathScreen.SetActive(true); // Makes death screen menu visible

            CameraScript.StartCamera();  // Makes camera follow player
            transform.position = respawnPoint.position; // Moves player to checkpoint

            lastDeathTime = Time.time;

            PausePlayer();
         }

         if (collision.CompareTag("IceHole"))
        {   
            if(Beast != null) Beast.AfterPlayerDeath();

            playerMov.moveSpeed = playerMov.StayStill;
            Player.GetComponent<SpriteRenderer>().enabled = false;
            FallingPlayer.SetActive(true);
            playerMov.ShutLightsOff();
        }
    } 



    // Button for death menu
    public void OnClickTryAgain()
    {
        DeathScreen.SetActive(false); // Makes death screen menu invisble
        RestartPlayer();
    }

    public void PausePlayer()
    {
        Time.timeScale = 0f;
        pauseMenu.GameIsPaused = true;
    }

    public void RestartPlayer()
    {
        Time.timeScale = 1f;
        pauseMenu.GameIsPaused = false;
    }

}
