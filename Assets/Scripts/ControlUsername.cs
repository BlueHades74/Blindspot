using TMPro;
using UnityEngine;

public class ControlUsername : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txt;

    public void SetName(string name)
    {
        if (txt == null) return;
        txt.text = name;
    }
}
