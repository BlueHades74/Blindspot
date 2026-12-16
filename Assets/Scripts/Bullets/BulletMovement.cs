using Unity.Netcode;
using UnityEngine;

public class BulletMovement : NetworkBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float damage = 20;

    private ulong bulletOriginator;

    // maybe use this for spawning particle effects on hits or something
    public static event System.Action OnBulletCollision;

    private void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Z Player"))
        {
            other.gameObject.GetComponent<PlayerState>().TakeDamage(damage, bulletOriginator);
        }

        if (NetworkObject != null && NetworkObject.IsSpawned)
        {
            NetworkObject.Despawn();
        }
    }

    public void SetOriginator(ulong id)
    {
        bulletOriginator = id;
    }
}
