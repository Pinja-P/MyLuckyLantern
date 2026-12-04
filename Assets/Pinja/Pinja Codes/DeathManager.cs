using UnityEngine;

public class DeathManager : MonoBehaviour
{
    [Header("Scripts")]
    public static DeathManager Death;
    public PlayerMovement playerMov;
    public Lepakko_chase lepakko;
    public BeastChase Beast;
    
    public Kamera CameraScript;
    public MapManager mapManager;

    [Header("Player")]
    public Rigidbody2D rb;
    public GameObject Player;
    public GameObject FallingPlayer;

    [Header("Other")]
    public Transform respawnPoint;
    public PauseMenu pauseMenu;
    float lastDeathTime;
    float StartedToFall;
    public GameObject DeathScreen;
    public GameObject camDeathCol;
    public GameObject LanternUI;

    private void ResetAllFoxes() // resettaa kaikki kettut omiin paikkoihin 
    {
       
        Kettu[] allFoxes = FindObjectsByType<Kettu>(FindObjectsSortMode.None);

        
        foreach (Kettu fox in allFoxes)
        {
            fox.AfterPlayerDeath();
        }
    }

    private void Awake()
    {
        Death = this;
        DeathScreen.SetActive(false);
    }


     private void OnTriggerEnter2D(Collider2D collision)
     {
         if (collision.CompareTag("Death") && !playerMov.batCarry && Time.time - lastDeathTime > 1f)
         {
            if (Beast != null) Beast.AfterPlayerDeath();

            Debug.Log("You Died By Fox");

            ResetAllFoxes();  //resettaa kettut

            DeathScreen.SetActive(true); // Makes death screen menu visible
            LanternUI.SetActive(false);

            camDeathCol.SetActive(false);

            transform.position = respawnPoint.position; // Moves player to checkpoint

            lastDeathTime = Time.time; // just to make collider collide only once

            PausePlayer();
        }

         if (collision.CompareTag("Death") && playerMov.batCarry && Time.time - lastDeathTime > 1f)
         {
            Debug.Log("You Died By Bat");
            

            playerMov.batCarry = false;  // Resets bat stuff
            lepakko.StopChasing();

            DeathScreen.SetActive(true); // Makes death screen menu visible
            LanternUI.SetActive(false);

            camDeathCol.SetActive(false);

            CameraScript.StartCamera();  // Makes camera follow player
            transform.position = respawnPoint.position; // Moves player to checkpoint

            lastDeathTime = Time.time; // just to make collider collide only once

            PausePlayer();
         }

         if (collision.CompareTag("IceHole"))
        {   
            if(Beast != null) Beast.AfterPlayerDeath();

            StartedToFall = Time.time;
            playerMov.moveSpeed = playerMov.StayStill;
            Player.GetComponent<SpriteRenderer>().enabled = false;
            FallingPlayer.SetActive(true);
            playerMov.ShutLightsOff();

            DeathScreen.SetActive(true); // Makes death screen menu visible
            LanternUI.SetActive(false);

            camDeathCol.SetActive(false);

            transform.position = respawnPoint.position; // Moves player to checkpoint

            PausePlayer();
        }
    } 

    // Button for death menu
    public void OnClickTryAgain()
    {
        DeathScreen.SetActive(false); // Makes death screen menu invisble
        LanternUI.SetActive(true);
        RestartPlayer();
    }

    public void PausePlayer()
    {
        playerMov.moveSpeed = playerMov.StayStill;
        pauseMenu.GameIsPaused = true;
    }

    public void RestartPlayer()
    {
        playerMov.moveSpeed = playerMov.walkSpeed;
        pauseMenu.GameIsPaused = false;

        camDeathCol.SetActive(true);

        Player.GetComponent<SpriteRenderer>().enabled = true;
        FallingPlayer.SetActive(false);
        playerMov.TurnLightsOn();

        if (mapManager.GoingHome == true)
        {
            playerMov.moveSpeed = playerMov.runSpeed;
        }
    }


    /*

    if (Time.time - StartedToFall > 1f)
            {
                DeathScreen.SetActive(true); // Makes death screen menu visible
                LanternUI.SetActive(false);

                camDeathCol.SetActive(false);

                transform.position = respawnPoint.position; // Moves player to checkpoint

                PausePlayer();
}


    */



}
