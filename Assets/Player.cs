using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

[RequireComponent(typeof(Renderer), typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    private Rigidbody body;
    private Transform cameraTransform;
    private float cameraPitch = 0;
    private float lookSensitivity = 0.3f;
    private bool shouldSprint = false;
    [SerializeField] private float stamina = 5.0f;
    [SerializeField] private float sprintCooldown = 0.0f;
    [SerializeField] private float walkSpeed = 10.0f;
    [SerializeField] private float sprintSpeed = 20.0f;
    [SerializeField] private float moveSpeed = 7.0f;
    [SerializeField] private float jumpSpeed = 6.0f;

    private Func<bool> isGrounded;
    private Vector2 moveInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        body = GetComponent<Rigidbody>();
        cameraTransform = transform.GetChild(0);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isGrounded = () => transform.position.y <= 2.1;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        handleMovement();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && isGrounded())
        {
            Vector3 velocity = body.linearVelocity;
            velocity.y = jumpSpeed;
            body.linearVelocity = velocity;
        }
    }

    public void OnLook(InputValue value)
    {
        Vector2 lookInput = value.Get<Vector2>();
        transform.Rotate(0f, lookInput.x * lookSensitivity, 0f);

        cameraPitch -= lookInput.y * lookSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, -80f, 80f);

        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    public void OnSprint(InputValue value)
    {
        shouldSprint = value.isPressed && moveInput.sqrMagnitude > 0.01f && isGrounded();
    }


    private void handleMovement()
    {
        handleSprint();

        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;

        Vector3 velocity = body.linearVelocity;
        velocity.x = direction.x * moveSpeed;
        velocity.z = direction.z * moveSpeed;

        body.linearVelocity = velocity;
    }

    private void handleSprint()
    {
        bool sprinting = shouldSprint && stamina > 0 && sprintCooldown <= 0f;
        if (sprinting)
        {
            moveSpeed = sprintSpeed;
            stamina -= Time.fixedDeltaTime;
        } else
        {
            sprintCooldown = 3 - stamina;
            moveSpeed = walkSpeed;
            stamina += Time.fixedDeltaTime;
            sprintCooldown -= Time.fixedDeltaTime;
            if (sprintCooldown <= 0) sprintCooldown = 0f;
        }
        stamina = Mathf.Clamp(stamina, 0f, 3f);
        sprintCooldown = Mathf.Clamp(sprintCooldown, 0f, 3f);

        Vector3 cameraPosition = cameraTransform.localPosition;
        cameraPosition.y = 0.6666667f
                        + (sprinting ? -0.2f : 0f);
        cameraTransform.localPosition = cameraPosition;
    }
}
