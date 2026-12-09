using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class TimerScript : NetworkBehaviour
{
    public static event Action<string> AnnounceTimePrintString;
    public static event Action AnnounceGameStart;
    public static event Action AnnounceGameStop;

    [SerializeField] private float timeLimitInSeconds;
    [SerializeField] private int countdownLengthInSeconds;
    [SerializeField] private float timeUntilReveal;

    private NetworkVariable<bool> started;

    private float currentTime;
    private float originalTimeDotTime;
    private int countdown;
    private float timeLeft;

    private void OnEnable()
    {
        started.OnValueChanged += StartUpdated;
    }

    private void OnDisable()
    {
        started.OnValueChanged -= StartUpdated;
    }

    private void Update()
    {
        if (!started.Value) return;
        currentTime = Time.time - originalTimeDotTime;

        timeLeft = Mathf.Clamp(timeLimitInSeconds - currentTime, 0, timeLimitInSeconds);

        if (currentTime >= timeUntilReveal) AnnounceTimePrintString(FormatTime(timeLeft));

        if (timeLeft > 0) return;
        if (!IsServer) return;
        started.Value = false;
    }

    private void StartUpdated(bool prevState, bool currentState)
    {
        if (currentState)
        {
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
            AnnounceTimePrintString(string.Empty);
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
        return "";
    }

    [Rpc(SendTo.Everyone)]
    private void AnnounceStringRpc(string textToAnnounce)
    {
        AnnounceTimePrintString?.Invoke(textToAnnounce);
    }
}
