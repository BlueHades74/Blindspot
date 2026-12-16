using Unity.Netcode;
using UnityEngine;

public class VictoryTracker : NetworkBehaviour
{
    public static event System.Action AnnounceInfectedWin;
    public static event System.Action AnnounceUninfectedWin;

    private NetworkVariable<int> uninfectedPlayerCount = new NetworkVariable<int>();

    private void OnEnable()
    {
        PlayerDataHandler.AnnounceLoadedPlayerCount += SetUninfectedPlayerCount;
        PlayerState.DiedAsUninfected += LowerUninfectedPlayerCount;
        TimerScript.AnnounceGameStop += TimeIsUp;

        PlayerDataHandler.AnnouncePlayerLeave += PlayerLeft;
    }

    private void OnDisable()
    {
        PlayerDataHandler.AnnounceLoadedPlayerCount -= SetUninfectedPlayerCount;
        PlayerState.DiedAsUninfected -= LowerUninfectedPlayerCount;
        TimerScript.AnnounceGameStop -= TimeIsUp;

        PlayerDataHandler.AnnouncePlayerLeave -= PlayerLeft;
    }

    private void SetUninfectedPlayerCount(int count)
    {
        if (!IsServer) return;
        uninfectedPlayerCount.Value = count - 2;
        Debug.Log(uninfectedPlayerCount);

        if (uninfectedPlayerCount.Value > 0) return;
        AnnounceGameEndRpc(uninfectedPlayerCount.Value);
    }

    private void LowerUninfectedPlayerCount()
    {
        if (!IsServer) return;
        uninfectedPlayerCount.Value--;

        if (uninfectedPlayerCount.Value > 0 ) return;
        AnnounceGameEndRpc(uninfectedPlayerCount.Value);
    }

    private void TimeIsUp()
    {
        AnnounceGameEndRpc(uninfectedPlayerCount.Value);
    }

    private void PlayerLeft(ulong clientId)
    {
        if (!IsServer) return;

        if (!NetworkManager.Singleton.ConnectedClients.ContainsKey(clientId))
        {
            ManuallyFixPlayerCount();
            return;
        }

        NetworkObject playerObject = NetworkManager.Singleton.ConnectedClients[clientId].PlayerObject;

        if (playerObject.gameObject.TryGetComponent<PlayerState>(out PlayerState playerState))
        {
            if (!playerState.IsZombie.Value) LowerUninfectedPlayerCount();
        }
        else
        {
            ManuallyFixPlayerCount(playerObject);
        }
    }

    private void ManuallyFixPlayerCount()
    {
        uninfectedPlayerCount.Value = NetworkManager.Singleton.ConnectedClients.Count;

        NetworkObject playerObject = null;

        foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClients.Values)
        {
            playerObject = client.PlayerObject;

            if (playerObject.gameObject.TryGetComponent<PlayerState>(out PlayerState playerState))
            {
                if (playerState.IsZombie.Value) LowerUninfectedPlayerCount();
            }
            else
            {
                Debug.LogError("PlayerStateNotFound");
            }
        }
    }

    private void ManuallyFixPlayerCount(NetworkObject excluded)
    {
        uninfectedPlayerCount.Value = NetworkManager.Singleton.ConnectedClients.Count;

        NetworkObject playerObject = null;

        foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClients.Values)
        {
            playerObject = client.PlayerObject;
            if (playerObject == excluded) continue;

            if (playerObject.gameObject.TryGetComponent<PlayerState>(out PlayerState playerState))
            {
                if (playerState.IsZombie.Value) LowerUninfectedPlayerCount();
            }
            else
            {
                Debug.LogError("PlayerStateNotFound");
            }
        }
    }

    [Rpc(SendTo.Everyone)]
    private void AnnounceGameEndRpc(int uninfectedCount)
    {
        if (uninfectedCount > 0)
        {
            AnnounceUninfectedWin?.Invoke();
            Debug.Log("Survivors win!");
        }
        else
        {
            AnnounceInfectedWin?.Invoke();
            Debug.Log("Infected win!");
        }
    }
}
