
using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float mSpeed;
    public float mAcceleration;
    public float mRotationSpeed = 360f;

    float leftOrRight;
    float upOrDown;

    float xVelocity;
    float zVelocity;

    float xDirection;
    float zDirection;

    float yRotation;

    public Vector3 velocity;

    public KeyCode leftKey;
    public KeyCode rightKey;
    public KeyCode upKey;
    public KeyCode downKey;

    public Rigidbody playerRigidBody;

    // Moving platform reference
    private MovingPlatform currentPlatform;

    public void Start()
    {
        yRotation = playerRigidBody.rotation.eulerAngles.y;
    }

    public void Update()
    {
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
    }

    public void FixedUpdate()
    {
        MoveAndSlide();
    }

    public void MoveAndSlide()
    {
        float deltaTime = Time.fixedDeltaTime;

        // Get current movement directions

        if (xVelocity > 0)
            xDirection = 1;
        else if (xVelocity < 0)
            xDirection = -1;
        else
            xDirection = 0;

        if (zVelocity > 0)
            zDirection = 1;
        else if (zVelocity < 0)
            zDirection = -1;
        else
            zDirection = 0;

        // Horizontal movement

        if (leftOrRight == xDirection || xDirection == 0)
        {
            xVelocity += leftOrRight * mAcceleration * deltaTime;

            xVelocity = Mathf.Clamp(xVelocity, -mSpeed, mSpeed);
        }
        else
        {
            if (xVelocity > 0)
                xVelocity -= mAcceleration * deltaTime;
            else if (xVelocity < 0)
                xVelocity += mAcceleration * deltaTime;

            if (Mathf.Abs(xVelocity) < mSpeed / 2f)
                xVelocity = 0;
        }

        // Vertical movement (Z axis)

        if (upOrDown == zDirection || zDirection == 0)
        {
            zVelocity += upOrDown * mAcceleration * deltaTime;

            zVelocity = Mathf.Clamp(zVelocity, -mSpeed, mSpeed);
        }
        else
        {
            if (zVelocity > 0)
                zVelocity -= mAcceleration * deltaTime;
            else if (zVelocity < 0)
                zVelocity += mAcceleration * deltaTime;

            if (Mathf.Abs(zVelocity) < mSpeed / 2f)
                zVelocity = 0;
        }

        // Calculate player movement

        velocity = new Vector3(xVelocity, 0, zVelocity);

        // Add moving platform movement

        Vector3 platformMovement = Vector3.zero;

        if (currentPlatform != null)
        {
            platformMovement = currentPlatform.PlatformDelta;
        }

        playerRigidBody.MovePosition(
            playerRigidBody.position +
            velocity * deltaTime +
            platformMovement
        );

        // Rotate toward the player's own movement direction

        if (xVelocity != 0 || zVelocity != 0)
        {
            float desiredRotation = GetRotation();

            yRotation = Mathf.MoveTowardsAngle(
                yRotation,
                desiredRotation,
                mRotationSpeed * deltaTime
            );

            playerRigidBody.MoveRotation(
                Quaternion.Euler(0f, yRotation, 0f)
            );
        }
    }

    // Called by the moving platform

    public void SetMovingPlatform(MovingPlatform platform)
    {
        currentPlatform = platform;
    }

    public void RemoveMovingPlatform(MovingPlatform platform)
    {
        if (currentPlatform == platform)
        {
            currentPlatform = null;
        }
    }

    public float GetRotation()
    {
        float radians = Mathf.Atan2(xVelocity, zVelocity);
        float rotation = radians * Mathf.Rad2Deg;

        return rotation;
    }

    public void MakeDelivery()
    {

    }
}
