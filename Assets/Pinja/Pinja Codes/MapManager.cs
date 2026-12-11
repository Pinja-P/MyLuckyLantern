using UnityEngine;

public class MapManager : MonoBehaviour
{
    public bool GoingToOwl;
    public bool GoingHome;

    public GameObject NormalForest;
    public GameObject ChaseForest;
    public GameObject NormalBoundaries;
    public GameObject ChaseBoundaries;

    private void Start()
    {
        GoingToOwl = true;
        NormalForest.SetActive(true);
        ChaseForest.SetActive(false);
        NormalBoundaries.SetActive(true);
        ChaseBoundaries.SetActive(false);
    }

    public void ChangeToChaseMap ()
    {
        GoingToOwl = false;
        GoingHome = true;
        NormalForest.SetActive(false);
        ChaseForest.SetActive(true);
        NormalBoundaries.SetActive(false);
        ChaseBoundaries.SetActive(true);
        AudioManager.audioManager.musicSource.Stop();
    }
}
