using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.Cinemachine;

public class PlayerState : NetworkBehaviour
{
    public static System.Action DiedAsUninfected;
    public static System.Action<ulong> playerResponsible;

    public NetworkVariable<bool> IsZombie = new NetworkVariable<bool>(false);

    [SerializeField] private float maxHealth = 100;
    private float currentHealth;

    [Header("Player Prefab Objects")]
    [SerializeField] private GameObject visuals;
    [SerializeField] private Material zombieMat;
    [SerializeField] private GameObject gun;
    [SerializeField] private GameObject flashlight;
    [SerializeField] private GameObject sword;
    [SerializeField] private GameObject zombieVisionLight;
    [SerializeField] private CinemachineCamera cam;

    [SerializeField] private int deathTime = 0;

    private CharacterController controller;
    private Renderer renderer;
    private PlayerInput playerInput;
    private Animator animator;

    public override void OnNetworkSpawn()
    {
        controller = GetComponent<CharacterController>();
        renderer = transform.GetChild(0).GetChild(0).GetComponent<Renderer>();
        playerInput = GetComponent<PlayerInput>();
        animator = GetComponent<Animator>();

        IsZombie.OnValueChanged += OnTeamChanged;

        if (IsZombie.Value) SwapToInfected();

        if (IsOwner) cam.Priority = 2;
        //if (IsOwner) sword.GetComponent<SwordDamage>().SetOriginator(NetworkManager.Singleton.LocalClientId);

        if (IsServer) currentHealth = maxHealth;
    }

    public override void OnNetworkDespawn()
    {
        IsZombie.OnValueChanged -= OnTeamChanged;
    }

    public void TakeDamage(float damage)
    {
        if (!IsServer) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            if (!IsZombie.Value) DiedAsUninfected?.Invoke();
            HandleDeath();
            gameObject.tag = "Z Player";
        }
    }

    public void TakeDamage(float damage, ulong responsible)
    {
        if (!IsServer) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Debug.Log("Responsible: " + responsible.ToString());
            playerResponsible.Invoke(responsible);
            if (!IsZombie.Value) DiedAsUninfected?.Invoke();
            HandleDeath();
            gameObject.tag = "Z Player";
        }
    }

    private void HandleDeath()
    {
        IsZombie.Value = true;
        
        // I need to disable the player visuals to show the death
        PlayerInvisClientRpc(true);
        // maybe add a blood splatter effect or something
        currentHealth = maxHealth;
        StartCoroutine(DeathTimer());
    }

    // to subscribe to the event it needs two bools
    private void OnTeamChanged(bool oldValue, bool newValue)
    {
        SwapToInfected();
    }

    private void SwapToInfected()
    {
        renderer.material = zombieMat;
        gun.SetActive(false);
        flashlight.SetActive(false);
        sword.SetActive(true);
        if (!IsOwner) return;
        zombieVisionLight.SetActive(true);
        playerInput.SwitchCurrentActionMap("Swing Sword");
        animator.Rebind();

        Debug.Log($"Current action map: {playerInput.currentActionMap}");
    }

    public void AttachIDToSword(ulong clientid)
    {
        sword.GetComponent<SwordDamage>().SetOriginator(clientid);
    }

    [ClientRpc]
    private void RespawnClientRpc(Vector3 spawnPos)
    {
        if (!IsOwner) return;

        controller.enabled = false;
        transform.position = spawnPos;
        controller.enabled = true;
    }

    [ClientRpc]
    private void PlayerInvisClientRpc(bool makeInvis)
    {
        visuals.SetActive(!makeInvis);
    }

    private IEnumerator DeathTimer()
    {
        // I want to use the 3rd person camera for a bit before respawn but idk
        yield return new WaitForSeconds(deathTime);

        RespawnClientRpc(MapSpawnManager.Instance.GetSpawn(IsZombie.Value).position);
        PlayerInvisClientRpc(false);
    }
}
