using UnityEngine;

public class MapManager : MonoBehaviour
{
    public bool GoingHome;

    public GameObject NormalForest;
    public GameObject ChaseForest;
    public GameObject NormalBoundaries;
    public GameObject ChaseBoundaries;

    private void Start()
    {
        GoingHome = false;
        NormalForest.SetActive(true);
        ChaseForest.SetActive(false);
        NormalBoundaries.SetActive(true);
        ChaseBoundaries.SetActive(false);
    }

    public void ChangeToChaseMap ()
    {
        GoingHome = true;
        NormalForest.SetActive(false);
        ChaseForest.SetActive(true);
        NormalBoundaries.SetActive(false);
        ChaseBoundaries.SetActive(true);
        AudioManager.audioManager.musicSource.Stop();
    }
}
