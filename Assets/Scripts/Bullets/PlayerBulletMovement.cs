using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBulletMovement : NetworkBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;
        if (context.started)
        {
            ShootBulletServerRpc(firePoint.position, firePoint.rotation);
        }
    }

    [ServerRpc]
    private void ShootBulletServerRpc(Vector3 spawnPos, Quaternion spawnRot)
    {
        GameObject bullet = Instantiate(bulletPrefab, spawnPos, spawnRot);
        bullet.GetComponent<NetworkObject>().Spawn(true);
    }
}