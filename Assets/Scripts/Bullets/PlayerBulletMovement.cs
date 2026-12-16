using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBulletMovement : NetworkBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;

    [Header("Timer For Firing")]
    [SerializeField] private float shootDelay = 1.5f;
    private bool canShoot = true;

    private bool cursorLocked = false;

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;

        if (!cursorLocked) Cursor.lockState = CursorLockMode.Locked;

        if (!canShoot) return;

        if (context.started)
        {
            ShootBulletServerRpc(firePoint.position, firePoint.rotation, NetworkManager.Singleton.LocalClientId);
            canShoot = false;
            StartCoroutine(WaitToFire());
        }
    }

    [ServerRpc]
    private void ShootBulletServerRpc(Vector3 spawnPos, Quaternion spawnRot, ulong clientId)
    {
        GameObject bullet = Instantiate(bulletPrefab, spawnPos, spawnRot);
        bullet.GetComponent<BulletMovement>().SetOriginator(clientId);
        bullet.GetComponent<NetworkObject>().Spawn(true);
    }

    private IEnumerator WaitToFire()
    {
        yield return new WaitForSeconds(shootDelay);

        canShoot = true;
    }
}