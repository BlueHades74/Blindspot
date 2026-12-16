using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerScript : NetworkBehaviour
{
    public static event Action<string> AnnounceTimePrintString;
    public static event Action AnnounceGameStart;
    public static event Action AnnounceGameStop;

    [SerializeField] private float timeLimitInSeconds;
    [SerializeField] private int countdownLengthInSeconds;
    [SerializeField] private float timeUntilReveal;

    private NetworkVariable<bool> started = new NetworkVariable<bool>();

    private float currentTime;
    private float originalTimeDotTime;
    private int countdown;
    private float timeLeft;

    private void OnEnable()
    {
        started.OnValueChanged += StartUpdated;
        PlayerDataHandler.AnnouncePlayersSpawned += StartCountdown;
    }

    private void OnDisable()
    {
        started.OnValueChanged -= StartUpdated;
        PlayerDataHandler.AnnouncePlayersSpawned -= StartCountdown;
    }

    private void Update()
    {
        if (!started.Value) return;
        Debug.Log("In 3");
        currentTime = Time.time - originalTimeDotTime;

        timeLeft = Mathf.Clamp(timeLimitInSeconds - currentTime, 0, timeLimitInSeconds);

        if (currentTime >= timeUntilReveal) AnnounceTimePrintString?.Invoke(FormatTime(timeLeft));

        if (timeLeft > 0) return;
        if (!IsServer) return;
        started.Value = false;
    }

    private void StartUpdated(bool prevState, bool currentState)
    {
        if (currentState)
        {
            originalTimeDotTime = Time.time;
            AnnounceGameStart?.Invoke();
        }
        else
        {
            AnnounceGameStop?.Invoke();
        }
    }

    private void StartCountdown()
    {
        if (!IsServer) return;
        Debug.Log("In 2");
        countdown = countdownLengthInSeconds;
        if (countdown > 0)
        {
            StartCoroutine(Countdown());
        }
    }

    private IEnumerator Countdown()
    {
        AnnounceTimePrintString(countdown.ToString());

        yield return new WaitForSeconds(1);

        countdown--;

        if (countdown > 0)
        {
            StartCoroutine(Countdown());
        }
        else
        {
            AnnounceTimePrintString?.Invoke(string.Empty);
            started.Value = true;
        }
    }

    private void UpdateTime(float time)
    {
        if (time < timeUntilReveal) return;

        AnnounceTimePrintString(FormatTime(timeLimitInSeconds - time));
    }

    private string FormatTime(float time)
    {
        int leftSide = Mathf.FloorToInt(time / 60);
        int rightSide = Mathf.FloorToInt(time % 60);

        return (leftSide.ToString("D2") + ":" + rightSide.ToString("D2"));
    }

    [Rpc(SendTo.Everyone)]
    private void AnnounceStringRpc(string textToAnnounce)
    {
        AnnounceTimePrintString?.Invoke(textToAnnounce);
    }
}
