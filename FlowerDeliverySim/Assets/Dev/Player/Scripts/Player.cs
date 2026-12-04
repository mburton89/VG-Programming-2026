
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    public float mSpeed = 5f;
    public float mAcceleration = 15f;
    public float mRotationSpeed = 360f;

    public float gravity = -20f;
    public float jumpHeight = 2f;

    public KeyCode leftKey;
    public KeyCode rightKey;
    public KeyCode upKey;
    public KeyCode downKey;
    public KeyCode jumpKey = KeyCode.Space;

    float leftOrRight;
    float upOrDown;

    float xVelocity;
    float zVelocity;
    float yVelocity;

    float yRotation;

    public Vector3 velocity;

    private CharacterController controller;

    private MovingPlatform currentPlatform;
    void Start()
    {
        controller = GetComponent<CharacterController>();

        yRotation = transform.eulerAngles.y;
    }

    void Update()
    {
        // Get input

        if (Input.GetKey(upKey))
            upOrDown = 1;
        else if (Input.GetKey(downKey))
            upOrDown = -1;
        else
            upOrDown = 0;

        if (Input.GetKey(leftKey))
            leftOrRight = -1;
        else if (Input.GetKey(rightKey))
            leftOrRight = 1;
        else
            leftOrRight = 0;

        // Gravity and jumping

        if (controller.isGrounded)
        {
            if (yVelocity < 0)
                yVelocity = -2f;

            if (Input.GetKeyDown(jumpKey))
            {
                yVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                currentPlatform = null;
            }
        }
        else
        {
            yVelocity += gravity * Time.deltaTime;
        }

        MoveAndSlide(Time.deltaTime);
    }

    void MoveAndSlide(float deltaTime)
    {
        // Get current movement directions

        float xDirection = Mathf.Sign(xVelocity);
        float zDirection = Mathf.Sign(zVelocity);

        if (xVelocity == 0)
            xDirection = 0;

        if (zVelocity == 0)
            zDirection = 0;

        // Horizontal movement

        if (leftOrRight == xDirection || xDirection == 0)
        {
            xVelocity += leftOrRight * mAcceleration * deltaTime;
            xVelocity = Mathf.Clamp(xVelocity, -mSpeed, mSpeed);
        }
        else
        {
            xVelocity = Mathf.MoveTowards(
                xVelocity, 0, mAcceleration * deltaTime
            );
        }

        // Z movement

        if (upOrDown == zDirection || zDirection == 0)
        {
            zVelocity += upOrDown * mAcceleration * deltaTime;
            zVelocity = Mathf.Clamp(zVelocity, -mSpeed, mSpeed);
        }
        else
        {
            zVelocity = Mathf.MoveTowards(
                zVelocity, 0, mAcceleration * deltaTime
            );
        }

        // Apply movement

        velocity = new Vector3(xVelocity, yVelocity, zVelocity);

        // Calculate normal player movement
        Vector3 movement = velocity * deltaTime;

        // Add platform movement if standing on one
        if (currentPlatform != null &&
            controller.isGrounded &&
            yVelocity <= 0)
        {
            movement += currentPlatform.FrameDelta;
        }

        // Move the player
        controller.Move(movement);

        //Check if we on a platform
        CheckMovingPlatform();

        // Rotate toward movement direction

        if (xVelocity != 0 || zVelocity != 0)
        {
            float desiredRotation = GetRotation();

            yRotation = Mathf.MoveTowardsAngle(
                yRotation,
                desiredRotation,
                mRotationSpeed * deltaTime
            );

            transform.rotation = Quaternion.Euler(0, yRotation, 0);
        }
    }

    public float GetRotation()
    {
        float radians = Mathf.Atan2(xVelocity, zVelocity);
        return radians * Mathf.Rad2Deg;
    }

    public void MakeDelivery()
    {

    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        MovingPlatform platform =
            hit.collider.GetComponentInParent<MovingPlatform>();

        // Only attach to platforms when hitting their top surface
        if (platform != null && hit.normal.y > 0.5f)
        {
            currentPlatform = platform;
        }
    }

    void CheckMovingPlatform()
    {
        if (currentPlatform == null)
            return;

        // If the player is no longer grounded, detach
        if (!controller.isGrounded)
        {
            currentPlatform = null;
            return;
        }

        // Check whether the player is still above the platform
        Vector3 rayOrigin = transform.position + Vector3.up * 0.1f;

        float rayDistance = controller.height / 2f + 0.3f;

        if (Physics.Raycast(
            rayOrigin,
            Vector3.down,
            out RaycastHit hit,
            rayDistance))
        {
            MovingPlatform platform =
                hit.collider.GetComponentInParent<MovingPlatform>();

            if (platform != currentPlatform)
            {
                currentPlatform = null;
            }
        }
        else
        {
            currentPlatform = null;
        }
    }
}
