using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerState : NetworkBehaviour
{
    public NetworkVariable<bool> IsZombie = new NetworkVariable<bool>(false);

    [SerializeField] private int maxHealth = 10;
    private int currentHealth;

    [Header("Player Prefab Objects")]
    [SerializeField] private Material zombieMat;
    [SerializeField] private GameObject gun;
    [SerializeField] private GameObject flashlight;
    [SerializeField] private GameObject sword;

    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int deathTime = 0;

    private CharacterController controller;
    private Renderer renderer;
    private PlayerInput playerInput;

    public override void OnNetworkSpawn()
    {
        controller = GetComponent<CharacterController>();
        renderer = GetComponent<Renderer>();
        playerInput = GetComponent<PlayerInput>();

        IsZombie.OnValueChanged += OnTeamChanged;

        if (IsServer) currentHealth = maxHealth;
    }

    public override void OnNetworkDespawn()
    {
        IsZombie.OnValueChanged -= OnTeamChanged;
    }

    public void TakeDamage(int damage)
    {
        if (!IsServer) return;

        currentHealth -= damage;

        if (currentHealth <= 0) HandleDeath();
    }

    private void HandleDeath()
    {
        IsZombie.Value = true;
        
        // I need to disable the player visuals to show the death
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
        playerInput.SwitchCurrentActionMap("Swing Sword");
    }

    private Vector3 GetSpawnPoint()
    {
        return spawnPoints[Random.Range(0, spawnPoints.Length)].position;
    }

    [ClientRpc]
    private void RespawnClientRpc(Vector3 spawnPos)
    {
        if (!IsOwner) return;

        controller.enabled = false;
        transform.position = spawnPos;
        controller.enabled = true;
    }

    private IEnumerator DeathTimer()
    {
        // I want to use the 3rd person camera for a bit before respawn but idk
        yield return new WaitForSeconds(deathTime);

        RespawnClientRpc(GetSpawnPoint());
    }
}
