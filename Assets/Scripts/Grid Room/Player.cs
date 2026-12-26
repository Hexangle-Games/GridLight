using System;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

[RequireComponent(typeof(Renderer), typeof(Rigidbody))]
public class Player : MonoBehaviour
{

    public bool DEVTOOLS = false;
    private Rigidbody body;
    private Transform cameraTransform;
    private float cameraPitch = 0;
    private const float lookSensitivity = 0.3f;
    private bool sprintButtonPressed = false;
    [SerializeField] private float stamina = 0.75f;
    [SerializeField] private float sprintCooldown = 0.0f;
    [SerializeField] private float walkSpeed = 10.0f;
    [SerializeField] private float sprintSpeed = 20.0f;
    [SerializeField] private float moveSpeed = 10.0f;
    [SerializeField] private float jumpSpeed = 10.0f;

    public Func<bool> isGrounded {get; private set;}
    private Vector2 moveInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        body = GetComponent<Rigidbody>();
        body.useGravity = true;
        cameraTransform = transform.GetChild(0);

        isGrounded = () => transform.position.y <= 2.2f;
    }

    void Update()
    {
        if (DEVTOOLS)
        {
            body.useGravity = false;
            if (Keyboard.current.spaceKey.isPressed)
            {
                body.position = new Vector3(body.position.x, body.position.y + 1, body.position.z);
            }
            if (Keyboard.current.ctrlKey.isPressed)
            {
                body.position = new Vector3(body.position.x, body.position.y - 1, body.position.z);
            }
        }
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
        cameraPitch = Mathf.Clamp(cameraPitch, -90f, 75f);

        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    public void OnSprint(InputValue value)
    {
        sprintButtonPressed = value.isPressed && moveInput.sqrMagnitude > 0.01f && isGrounded();
    }


    private void handleMovement()
    {
        handleSprint();

        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;

        Vector3 velocity = body.linearVelocity;
        velocity.x = direction.x * moveSpeed;
        velocity.z = direction.z * moveSpeed;

        body.linearVelocity = velocity;
        if (!DEVTOOLS) body.AddForce(Physics.gravity * 2, ForceMode.Acceleration);
    }

    private void handleSprint()
    {
        bool sprinting = sprintButtonPressed && stamina > 0 && sprintCooldown <= 0f;
        if (sprinting)
        {
            moveSpeed = sprintSpeed;
            stamina -= Time.deltaTime;
        } else
        {
            sprintCooldown = (0.75f - stamina) * 4;
            moveSpeed = walkSpeed;
            stamina += Time.deltaTime;
        }
        stamina = Mathf.Clamp(stamina, 0f, 0.75f);
        sprintCooldown = Mathf.Clamp(sprintCooldown, 0f, 3f);

        Vector3 cameraPosition = cameraTransform.localPosition;
        Vector3 targetPosition = new(cameraPosition.x, (body.position.y - 1.3333333f) - (sprinting ? 0.2f : 0f), cameraPosition.z);
        cameraTransform.localPosition = Vector3.MoveTowards(cameraPosition, targetPosition, 4 * Time.deltaTime);
    }

    public Tile getClosestTileToPlayer()
    {
        object[] closestTile = {double.PositiveInfinity, null};
        foreach (Tile tile in TileSpawner.tiles)
        {
            double distance = Vector2.Distance(new(transform.position.x, transform.position.z), tile.getPos());
            if (distance < (double) closestTile[0])
            {
                closestTile[0] = distance;
                closestTile[1] = tile;
            }
        }
        return (Tile) closestTile[1];
    }

}
