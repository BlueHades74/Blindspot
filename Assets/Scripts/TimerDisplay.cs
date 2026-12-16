using TMPro;
using UnityEngine;

public class TimerDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI visualText;

    private void OnEnable()
    {
        TimerScript.AnnounceTimePrintString += UpdateText;
    }

    private void OnDisable()
    {
        TimerScript.AnnounceTimePrintString -= UpdateText;
    }

    private void Start()
    {
        visualText = GetComponent<TextMeshProUGUI>();
    }

    private void UpdateText(string newString)
    {
        if (visualText != null) visualText.text = newString;
    }
}
