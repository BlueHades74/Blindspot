using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class TurnOnOffFlashlight : NetworkBehaviour
{
    [SerializeField] GameObject light;
    private NetworkVariable<bool> lightOn = new NetworkVariable<bool>(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    public override void OnNetworkSpawn()
    {
        lightOn.OnValueChanged += OnFlashlightChanged;

        UpdateFlashlight(lightOn.Value);
    }

    public override void OnNetworkDespawn()
    {
        lightOn.OnValueChanged -= OnFlashlightChanged;
    }

    public void OnToggleFlashlight(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;

        if (context.performed)
        {
            lightOn.Value = !lightOn.Value;
        }
    }

    private void OnFlashlightChanged(bool previousValue, bool newValue)
    {
        UpdateFlashlight(newValue);
    }

    private void UpdateFlashlight(bool isOn)
    {
        light.SetActive(isOn);
    }
}
