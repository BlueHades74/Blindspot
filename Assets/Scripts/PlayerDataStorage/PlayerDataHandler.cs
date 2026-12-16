using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using static UnityEngine.Audio.GeneratorInstance;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class PlayerDataHandler : NetworkBehaviour
{
    //public static event System.Action<PlayerData> OnPlayerData;
    public static event System.Action<ulong, PlayerData> AnnouncePlayerEntry;
    public static event System.Action<ulong> AnnouncePlayerLeave;
    public static event System.Action AnnouncePlayersSpawned;
    public static event System.Action<int> AnnounceLoadedPlayerCount;

    [SerializeField] private GameObject playerPrefab;

    private Dictionary<ulong, PlayerData> dataStorage = new Dictionary<ulong, PlayerData>();

    private GameObject userInterfaceReader;

    private bool loadedThisScene;

    private string gameRoom = "LevelDesign";

    private void Awake()
    {
        PlayerDataHandler other = null;
        //Verify that this is a singleton
        if (other = FindAnyObjectByType<PlayerDataHandler>())
        {
            if (other != this) Destroy(gameObject);
        }

        //Set Don't Destroy On Load
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        UIReader.AnnounceExistence += GetUI;

        VictoryTracker.AnnounceUninfectedWin += MatchEnded;
        VictoryTracker.AnnounceInfectedWin += MatchEnded;

        CallMoveToGame.MoveToGame += JumpToBrianScene;

        PlayerState.playerResponsible += RaiseKillStats;
    }

    private void OnDisable()
    {
        UIReader.AnnounceExistence -= GetUI;

        VictoryTracker.AnnounceUninfectedWin -= MatchEnded;
        VictoryTracker.AnnounceInfectedWin -= MatchEnded;

        CallMoveToGame.MoveToGame -= JumpToBrianScene;

        PlayerState.playerResponsible -= RaiseKillStats;
    }

    public override void OnNetworkSpawn()
    {
        if (IsClient)
        {
            ImportDictionaryRpc();
            FindClientRequestedUser();
        }
        Debug.Log("DATA IS GOING");

        if (IsServer) NetworkManager.OnClientDisconnectCallback += OnClientDisconnect;
        if (IsServer) NetworkManager.SceneManager.OnLoadEventCompleted += LoadSceneDetails;

        base.OnNetworkSpawn();
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer) NetworkManager.OnClientDisconnectCallback -= OnClientDisconnect;
        if (IsServer) NetworkManager.SceneManager.OnLoadEventCompleted -= LoadSceneDetails;

        dataStorage.Clear();

        base.OnNetworkDespawn();
    }

    private void FindClientRequestedUser()
    {
        //Retrieve Username From Input Field
        string username = userInterfaceReader.GetComponent<UIReader>().ReturnNameField();

        //Send to Rpc
        GeneratePlayerDataRpc(username);
    }

    private void OnClientDisconnect(ulong clientID)
    {
        Debug.Log("Enter");
        //Null check
        if (!dataStorage.ContainsKey(clientID)) return;

        //Do Disconnect Stuff
        Debug.Log("Announce");
        PlayerLeftRpc();

        //Remove from Dictionary
        dataStorage.Remove(clientID);

    }

    private void GetUI(GameObject UI)
    {
        userInterfaceReader = UI;
    }

    public void JumpToBrianScene()
    {
        if (!IsServer) return;

        loadedThisScene = false;
        NetworkManager.SceneManager.LoadScene(gameRoom, LoadSceneMode.Single);
    }

    private void LoadSceneDetails(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (sceneName == gameRoom)
        {

            Debug.Log("IN WORK ROOM");

            Debug.Log(clientsCompleted.Count);

            AnnounceLoadedPlayerCount?.Invoke(clientsCompleted.Count);

            List<ulong> infectedPlayers = new List<ulong>(clientsCompleted);

            for (int i = 0; i < 2; i++)
            {
                int randomIndex = Random.Range(i, infectedPlayers.Count);

                (infectedPlayers[i], infectedPlayers[randomIndex]) =
                    (infectedPlayers[randomIndex], infectedPlayers[i]);
            }

            foreach (ulong clientId in clientsCompleted)
            {
                SpawnMatchPlayer(clientId, infectedPlayers.IndexOf(clientId) < 2);
            }

            AnnouncePlayersSpawned?.Invoke();
        }
        else
        {
            if (loadedThisScene) return;
            QueueUIChangeRpc();
            loadedThisScene = true;
        }
    }

    private void SpawnMatchPlayer(ulong clientId, bool isZombie)
    {
        if (NetworkManager.Singleton.ConnectedClients[clientId].PlayerObject != null) return;

        Transform spawn = MapSpawnManager.Instance.GetSpawn(isZombie);

        GameObject character = Instantiate(playerPrefab, spawn.position, spawn.rotation);
        character.GetComponent<PlayerState>().IsZombie.Value = isZombie;
        character.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId, true);
        character.GetComponent<ControlUsername>().SetName(dataStorage[clientId].ReturnName());
        character.GetComponent<PlayerState>().AttachIDToSword(clientId);

        if (character.GetComponent<PlayerState>().IsZombie.Value)
        {
            character.GetComponent<Movement>().ZombieMoveSpeed();
            character.tag = "Z Player";
        }
        Debug.Log("SPAWN");
    }

    private void MatchEnded()
    {
        if (!IsServer) return;
        StartCoroutine(WaitBeforeSwitchingScenes());
    }

    private System.Collections.IEnumerator WaitBeforeSwitchingScenes()
    {
        yield return new WaitForSeconds(5);

        loadedThisScene = false;
        if (IsServer) NetworkManager.Singleton.SceneManager.LoadScene("NetworklessLobby", LoadSceneMode.Single);
    }

    private void RaiseKillStats(ulong playerToRaise)
    {
        Debug.Log("InTop");
        if (!IsServer) return;
        Debug.Log("Layer1");
        if (!dataStorage.ContainsKey(playerToRaise)) return;
        Debug.Log("Layer2");
        if (!NetworkManager.Singleton.ConnectedClients.ContainsKey(playerToRaise)) return;
        Debug.Log("Layer3");

        bool isZombie = NetworkManager.Singleton.ConnectedClients[playerToRaise].PlayerObject.GetComponent<PlayerState>().IsZombie.Value;

        if (isZombie)
        {
            dataStorage[playerToRaise].RaiseKillsAsInfected();
        }
        else
        {
            dataStorage[playerToRaise].RaiseKillsAsSurvivor();
        }
    }

    //RPCs 
    [Rpc(SendTo.Server)]
    private void GeneratePlayerDataRpc(string username, RpcParams rpcParams = default)
    {
        ulong clientID = rpcParams.Receive.SenderClientId;

        username = username.Trim();

        if (string.IsNullOrEmpty(username) || string.IsNullOrWhiteSpace(username)) username = "Player " + (dataStorage.Count + 1).ToString();

        PlayerData generatedData = new PlayerData(username);
        dataStorage.Add(clientID, generatedData);

        NewPlayerJoinRpc(clientID, generatedData.ReturnName());
    }

    [Rpc(SendTo.Server)]
    private void ImportDictionaryRpc(RpcParams rpcParams = default)
    {
        if (dataStorage.Count == 0) return;
        Debug.LogWarning(rpcParams.Receive.SenderClientId);

        foreach (ulong key in dataStorage.Keys)
        {
            GenerateListRpc(key, dataStorage[key].ReturnName(), dataStorage[key].ReturnGamesWon(), dataStorage[key].ReturnSKills(), dataStorage[key].ReturnIKills(), RpcTarget.Single(rpcParams.Receive.SenderClientId, RpcTargetUse.Temp));
        }
    }

    [Rpc(SendTo.Everyone)]
    private void PlayerLeftRpc(RpcParams rpcParams = default)
    {
        AnnouncePlayerLeave?.Invoke(rpcParams.Receive.SenderClientId);
    }

    [Rpc(SendTo.Everyone)]
    private void NewPlayerJoinRpc(ulong id, string data, RpcParams rpcParams = default)
    {
        var dataCopy = new PlayerData(data);

        AnnouncePlayerEntry?.Invoke(id, dataCopy);
    }

    [Rpc(SendTo.Everyone)]
    private void QueueUIChangeRpc(RpcParams rpcParams = default)
    {
        ConnectionManager.singletonInstance.MoveUIToRoom();
        ImportDictionaryRpc();
    }

    [Rpc(SendTo.SpecifiedInParams)]
    private void GenerateListRpc(ulong id, string name, int stat1, int stat2, int stat3, RpcParams rpcParams = default)
    {
        var dataCopy = new PlayerData(name, stat1, stat2, stat3);

        AnnouncePlayerEntry?.Invoke(id, dataCopy);
    }
}
