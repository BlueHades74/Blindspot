using UnityEngine;
using Unity.Netcode;

public class SwordDamage : NetworkBehaviour
{
    [SerializeField] private float damage = 20;

    [SerializeField] private ulong swordOriginator;

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<Movement>().ZombieMoveSpeed();
            other.gameObject.GetComponent<PlayerState>().TakeDamage(damage, swordOriginator);
        }
    }

    public void SetOriginator(ulong id)
    {
        swordOriginator = id;
    }
}
