using UnityEngine;

public class CallResetNetwork : MonoBehaviour
{
    public static event System.Action DestroyConnection;

    public void SendEventCall()
    {
        DestroyConnection?.Invoke();
    }
}
