using Unity.Netcode;
using UnityEngine;

public class AutoDestroy : NetworkBehaviour
{
    [SerializeField] private float timeToDestroy = 2f;

    public override void OnNetworkSpawn()
    {
        // if you aren't the server, turn off this script
        if (!IsServer) enabled = false;
    }

    void Update()
    {
        // precaution for if there's a delay in OnNetworkSpawn()
        if (!IsServer) return;

        timeToDestroy -= Time.deltaTime;
        if (timeToDestroy <= 0) GetComponent<NetworkObject>().Despawn();
    }

    private void OnCollisionEnter(Collision other) 
    {
        if (other.gameObject.CompareTag("Z Player") || other.gameObject.CompareTag("Player"))
        {
            // maybe call an event and let players handle the rest
            // I'm guessing we need to grab the client ID and send it in the event
        }

        // destroy on collision with anything
        Destroy(gameObject);
    }
}
