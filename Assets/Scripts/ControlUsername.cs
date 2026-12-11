using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class ControlUsername : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI txt;

    private NetworkVariable<FixedString64Bytes> username = new NetworkVariable<FixedString64Bytes>("");

    private void OnEnable()
    {
        username.OnValueChanged += UpdateName;
    }

    private void OnDisable()
    {
        username.OnValueChanged -= UpdateName;
    }

    public void SetName(string name)
    {
        if (!IsServer) return;
        if (txt == null) return;
        username.Value = new FixedString64Bytes(name);
        //ForceUpdate();
    }

    private void UpdateName(FixedString64Bytes prev, FixedString64Bytes latest)
    {
        txt.text = latest.ToString();
    }

    private void ForceUpdate()
    {
        txt.text = username.Value.ToString();
    }
}
