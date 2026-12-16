using UnityEngine;

public class CallMoveToGame : MonoBehaviour
{
    public static event System.Action MoveToGame;

    public void SendEventCall()
    {
        MoveToGame?.Invoke();
    }
}
