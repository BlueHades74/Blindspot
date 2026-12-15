using UnityEngine;

public class WinUIDecider : MonoBehaviour
{
    [SerializeField] private GameObject survivorUI;
    [SerializeField] private GameObject infectedUI;

    private void OnEnable()
    {
        VictoryTracker.AnnounceUninfectedWin += ActivateSurvivorUI;
        VictoryTracker.AnnounceInfectedWin += ActivateInfectedUI;
    }

    private void OnDisable()
    {
        VictoryTracker.AnnounceUninfectedWin -= ActivateSurvivorUI;
        VictoryTracker.AnnounceInfectedWin -= ActivateInfectedUI;
    }

    private void Start()
    {
        survivorUI.SetActive(false);
        infectedUI.SetActive(false);
    }

    private void ActivateSurvivorUI()
    {
        survivorUI.SetActive(true);
    }

    private void ActivateInfectedUI()
    {
        infectedUI.SetActive(true);
    }
}
