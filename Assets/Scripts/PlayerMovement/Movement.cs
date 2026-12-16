using Unity.Cinemachine;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Movement : NetworkBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private CinemachineCamera playerCam;

    private CharacterController controller;
    private Vector2 moveInput;
    private float verticalVelocity;

    private bool canMove = false;

    public override void OnNetworkSpawn()
    {
        // for other players, turn off monobehaviour methods
        if (!IsOwner) 
        {
            enabled = false;
            return;
        }
        
        controller = GetComponent<CharacterController>();
        playerCam.Priority = 5;
    }

    private void OnEnable()
    {
        TimerScript.AnnounceGameStart += EnableMove;
    }

    private void OnDisable()
    {
        TimerScript.AnnounceGameStart -= EnableMove;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;
        moveInput = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        if (!canMove) return;
        if (!IsOwner) return;

        // Keep player snapped to ground and stairs
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 moveDirection = (transform.forward * moveInput.y) + (transform.right * moveInput.x);
        Vector3 finalVelocity = (moveDirection * moveSpeed) + (Vector3.up * verticalVelocity);

        controller.Move(finalVelocity * Time.deltaTime);
    }

    public void ZombieMoveSpeed()
    {
        moveSpeed = 8f;
    }

    private void EnableMove()
    {
        canMove = true;
    }
}
