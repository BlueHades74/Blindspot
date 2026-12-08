using Unity.Netcode;
using UnityEngine;

public class BulletMovement : NetworkBehaviour
{
    [SerializeField] private float speed = 20f;

    private void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Z Player"))
        {
            // call event
        }

        if (NetworkObject != null && NetworkObject.IsSpawned)
        {
            NetworkObject.Despawn();
        }
    }
}
