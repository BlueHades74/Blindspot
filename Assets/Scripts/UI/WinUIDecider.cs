using UnityEngine;

public class WinUIDecider : MonoBehaviour
{
    [SerializeField] private GameObject survivorUI;
    [SerializeField] private GameObject infectedUI;
    [SerializeField] private GameObject gameplayUI;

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

        gameplayUI.SetActive(true);
    }

    private void ActivateSurvivorUI()
    {
        survivorUI.SetActive(true);

        gameplayUI.SetActive(false);
    }

    private void ActivateInfectedUI()
    {
        infectedUI.SetActive(true);

        gameplayUI.SetActive(false);
    }
}
