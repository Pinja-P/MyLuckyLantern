using UnityEngine;
using UnityEngine.Rendering;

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
    public Lyhty playerLyhty;
    public float savedFuel = 100f;
    private void ResetAllFoxes() // resettaa kaikki kettut omiin paikkoihin 
    {
       
        Kettu[] allFoxes = FindObjectsByType<Kettu>(FindObjectsSortMode.None);

        
        foreach (Kettu fox in allFoxes)
        {
            fox.AfterPlayerDeath();
        }
    }
    private void ResetAllFuelPickups()
    {
        FuelPickup[] allPickups = FindObjectsByType<FuelPickup>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (FuelPickup pickup in allPickups)
        {
            pickup.gameObject.SetActive(true);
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

            AudioManager.audioManager.PlaySFX("Death");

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

            AudioManager.audioManager.PlaySFX("Death");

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

            playerMov.moveSpeed = playerMov.StayStill;
            Player.GetComponent<SpriteRenderer>().enabled = false;
            FallingPlayer.SetActive(true);
            playerMov.ShutLightsOff();

            Invoke("LakeDeath", 1.2f);
            
        }
    } 

    // Button for death menu
    public void OnClickTryAgain()
    {
        AudioManager.audioManager.PlaySFX("Button");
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
        ResetAllFuelPickups();
        if (mapManager.GoingHome == false && mapManager.GoingToOwl == true)
        {
            playerMov.moveSpeed = playerMov.walkSpeed;
        }
        else if (mapManager.GoingHome == true && mapManager.GoingToOwl == false)
        {
            playerMov.moveSpeed = playerMov.runSpeed;
        }

        pauseMenu.GameIsPaused = false;

        camDeathCol.SetActive(true);
        rb.bodyType = RigidbodyType2D.Dynamic;

        Player.GetComponent<SpriteRenderer>().enabled = true;
        FallingPlayer.SetActive(false);
        playerMov.TurnLightsOn();

        Lyhty playerLantern = Player.GetComponent<Lyhty>();
        if (playerLantern != null)
        {
            playerLantern.currentFuel = Mathf.Max(savedFuel, 50f);
        }
    }

    public void SaveCheckpointFuel()
    {
        Lyhty playerLantern = Player.GetComponent<Lyhty>();
        if (playerLantern != null)
        {
            savedFuel = playerLantern.currentFuel;
        }
    }

   public void LakeDeath()
    {
        if (Time.time - lastDeathTime > 1f)
        {
            Debug.Log("lake");
            AudioManager.audioManager.PlaySFX("IceLakeFall");

            lastDeathTime = Time.time;

            DeathScreen.SetActive(true); // Makes death screen menu visible

            LanternUI.SetActive(false);

            camDeathCol.SetActive(false);

            CameraScript.StartCamera();  // Makes camera follow player

            transform.position = respawnPoint.position; // Moves player to checkpoint

            PausePlayer();
        }
            
    }



}
