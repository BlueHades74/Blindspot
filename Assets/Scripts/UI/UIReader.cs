using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIReader : MonoBehaviour
{
    public static event System.Action<GameObject> AnnounceExistence;

    [Header("Username Screen")]
    [SerializeField] private GameObject userScreenParent;

    [Header("InputFields")]
    [SerializeField] private TMP_InputField usernameInputField;
    [SerializeField] private TMP_InputField joinCodeInputField;

    [Header("Buttons")]
    [SerializeField] private Button[] onlyUsernameBtns;
    [SerializeField] private Button[] bothFieldBtns;

    [Header("----------------------------------------------------")]

    [Header("Player List Screen")]

    [Header("GameObjects")]
    [SerializeField] private GameObject playerListParent;
    [SerializeField] private GameObject statlineContainer;
    [SerializeField] private TextMeshProUGUI joinCode;


    [Header("Prefabs")]
    [SerializeField] private GameObject statlinePrefab;

    [Header("----------------------------------------------------")]

    [Header("MainMenu")]
    [SerializeField] private GameObject mainMenuParent;

    private void OnEnable()
    {
        usernameInputField.onValueChanged.AddListener(InputFieldsUpdated);
        joinCodeInputField.onValueChanged.AddListener(InputFieldsUpdated);

        ConnectionManager.AnnounceMessage += AcceptMessage;
        ConnectionManager.AnnounceConnection += SwitchToRoom;
        ConnectionManager.AnnounceDisconnection += SwitchToMainMenu;

        PlayerDataHandler.AnnouncePlayerEntry += AddStatline;
    }

    private void OnDisable()
    {
        usernameInputField.onValueChanged.RemoveListener(InputFieldsUpdated);
        joinCodeInputField.onValueChanged.RemoveListener(InputFieldsUpdated);

        ConnectionManager.AnnounceMessage -= AcceptMessage;
        ConnectionManager.AnnounceConnection -= SwitchToRoom;
        ConnectionManager.AnnounceDisconnection -= SwitchToMainMenu;

        PlayerDataHandler.AnnouncePlayerEntry -= AddStatline;
    }

    private void Start()
    {
        UpdateButtons();
        AnnounceExistence?.Invoke(gameObject);
    }

    private void AcceptMessage(string message)
    {
        GetComponent<SpawnChatMessage>().AnnounceMessage(message);
    }

    private void InputFieldsUpdated(string val)
    {
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        for (int i = 0; i < onlyUsernameBtns.Length; i++)
        {
            onlyUsernameBtns[i].interactable = HasValidInput(usernameInputField);
        }

        for (int i = 0; i < bothFieldBtns.Length; i++)
        {
            bothFieldBtns[i].interactable = (HasValidInput(usernameInputField) && HasValidInput(joinCodeInputField));
        }
    }

    private bool HasValidInput(TMP_InputField inputField)
    {
        if (string.IsNullOrEmpty(inputField.text)) return false;
        if (string.IsNullOrWhiteSpace(inputField.text)) return false;

        return true;
    }

    private void AddStatline(ulong id, PlayerData data)
    {
        GameObject display = Instantiate(statlinePrefab, statlineContainer.transform);
        display.GetComponent<PlayerStatsDisplay>().SetStats(id, data);
    }

    private void SwitchToRoom(string text)
    {
        userScreenParent.SetActive(false);
        playerListParent.SetActive(true);
        
        joinCode.text = text;
    }

    private void SwitchToUsername()
    {
        userScreenParent.SetActive(true);
        playerListParent.SetActive(false);

        for (int i = 0; i < statlineContainer.transform.childCount; i++)
        {
            Destroy(statlineContainer.transform.GetChild(0).gameObject);
        }
    }

    private void SwitchToMainMenu()
    {
        mainMenuParent.SetActive(true);
        playerListParent.SetActive(false);

        for (int i = 0; i < statlineContainer.transform.childCount; i++)
        {
            Destroy(statlineContainer.transform.GetChild(0).gameObject);
        }
    }

    public string ReturnNameField()
    {
        return usernameInputField.text;
    }

    public string ReturnJoinField()
    {
        return joinCodeInputField.text;
    }
}
