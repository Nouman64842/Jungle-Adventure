using UnityEngine;
using UnityEngine.InputSystem;

// Moves and jumps the player. Attached to: Player/Adventurer
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 9f;
    public float jumpForce = 7f;
    public float turnSpeed = 12f;

    [Header("References")]
    public Rigidbody body;
    public Animator animator;
    public Transform model;      // the visible character, turned to face the movement
    public Transform feet;       // empty object at the bottom of the player

    private Vector3 moveDirection;
    private bool isGrounded;
    private bool jumpRequested;
    private bool canMove = true;
    private bool isSprinting;

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !canMove || Time.timeScale == 0f) return;

        float x = 0f;
        float z = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) z -= 1f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) z += 1f;

        // "normalized" stops diagonal movement from being faster
        moveDirection = new Vector3(x, 0f, z).normalized;

        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            jumpRequested = true;
            AudioManager.instance.PlayJump();
        }

        isSprinting = keyboard.leftShiftKey.isPressed;

        if (moveDirection != Vector3.zero)
        {
            Quaternion target = Quaternion.LookRotation(moveDirection);
            model.rotation = Quaternion.Slerp(model.rotation, target, turnSpeed * Time.deltaTime);
        }

        // 0 = idle, 1 = walk, 2 = run
        animator.SetFloat("Speed", moveDirection.magnitude * (isSprinting ? 2f : 1f));
        animator.SetBool("IsGrounded", isGrounded);
    }

    // Physics is changed in FixedUpdate
    void FixedUpdate()
    {
        isGrounded = CheckGrounded();

        Vector3 velocity = body.linearVelocity;
        float speed = isSprinting ? sprintSpeed : moveSpeed;
        velocity.x = moveDirection.x * speed;
        velocity.z = moveDirection.z * speed;

        if (jumpRequested)
        {
            velocity.y = jumpForce;
            jumpRequested = false;
        }

        body.linearVelocity = velocity;
    }

    // True if something solid (not a trigger, not ourselves) is under our feet
    bool CheckGrounded()
    {
        Collider[] hits = Physics.OverlapSphere(feet.position, 0.2f, ~0, QueryTriggerInteraction.Ignore);
        foreach (Collider hit in hits)
        {
            if (hit.attachedRigidbody != body) return true;
        }
        return false;
    }

    public void Bounce()
    {
        Vector3 velocity = body.linearVelocity;
        velocity.y = jumpForce * 0.7f;
        body.linearVelocity = velocity;
    }

    public void Respawn(Vector3 position)
    {
        body.linearVelocity = Vector3.zero;
        body.position = position;
        transform.position = position;
    }

    public void AllowMoving()
    {
        canMove = true;
    }

    public void StopMoving()
    {
        canMove = false;
        moveDirection = Vector3.zero;
        animator.SetFloat("Speed", 0f);
    }
}
