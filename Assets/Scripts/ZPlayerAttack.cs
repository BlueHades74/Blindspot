using Unity.Netcode;
using UnityEngine;

public class ZPlayerAttack : NetworkBehaviour
{
    private Animator animator;
    private bool isSwinging;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        animator = GetComponent<Animator>();
    }

    public void Swing()
    {
        if (!IsOwner) return;

        isSwinging = animator.GetBool("Swing");
        
        if (isSwinging) return;

        animator.SetBool("Swing", true);
    }

    public void NotSwinging()
    {
        if (!IsOwner) return;

        animator.SetBool("Swing", false);
    }
}
