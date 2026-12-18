using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float mSpeed;
    public float mAcceleration;
    public float airAccelerationFactor;
    
    float leftOrRight;
    float upOrDown;

    public float xVelocity;
    public float zVelocity;

    float xDirection;
    float zDirection;

    public float GroundedDistance;

    public float jumpSpeed;

    Quaternion yRotation;

    public Vector3 velocity;

    public KeyCode leftKey;
    public KeyCode rightKey;
    public KeyCode upKey;
    public KeyCode downKey;
    public KeyCode jumpKey;

    public Rigidbody playerRigidBody;

    public ItemPickerUpper itemPickerUpper;
    //public Customer activeCustomer;

    public void Update()
    {
        if (Input.GetKey(upKey))
        {
            upOrDown = 1;
        }
        else if (Input.GetKey(downKey))
        {
            upOrDown = -1;
        }
        else
        {
            upOrDown= 0;
        }

        if (Input.GetKey(leftKey))
        {
            leftOrRight = -1;
        }
        else if (Input.GetKey(rightKey))
        {
            leftOrRight = 1;
        }
        else
        {
            leftOrRight= 0;
        }

        //checking for movement keys

        if (Input.GetKeyDown(jumpKey) && IsGrounded())
        {
            Jump();
        }

        MoveAndSlide();

    }

    private bool IsGrounded()
    {
        if (playerRigidBody.linearVelocity.y > 0)
            return false;
        else return Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, GroundedDistance);
    }

    private void Jump()
    {
        velocity = new Vector3(playerRigidBody.linearVelocity.x, jumpSpeed, playerRigidBody.linearVelocity.z);
        playerRigidBody.linearVelocity = velocity;
    }

    public void inheritVelocity(float xMomentum, float zMomentum)
    {
        print("Adding " + xMomentum + " to x velocity and " + zMomentum + " to z velocity");
        velocity = new Vector3(playerRigidBody.linearVelocity.x + xMomentum, playerRigidBody.linearVelocity.y, playerRigidBody.linearVelocity.z + zMomentum);
        playerRigidBody.linearVelocity = velocity;
    }

    public void MoveAndSlide()
    {
        xVelocity = playerRigidBody.linearVelocity.x;
        zVelocity = playerRigidBody.linearVelocity.z;
        // get the direction the player is currently moving in
        if (xVelocity > 0)
        {
            xDirection = 1;
        }
        else if (xVelocity < 0)
        {
            xDirection = -1;
        }
        else
        { 
            xDirection = 0; 
        }

        if (zVelocity > 0)
        {
            zDirection = 1;
        }
        else if (zVelocity < 0)
        {
            zDirection = -1;
        }
        else
        { 
            zDirection = 0; 
        }

        float accelerationFactor = 1.0f;
        if (!IsGrounded())
        {
            accelerationFactor = airAccelerationFactor;
        }

        // compair that to the directions the player is trying to move it
        if ( leftOrRight == xDirection || xDirection == 0 )
        {
            // if the player is moving in the desired direction add acceleration and cap speed
            xVelocity += leftOrRight * mAcceleration * accelerationFactor;
            if (xVelocity > mSpeed)
            {
                xVelocity = mSpeed;
            }
            else if (xVelocity < -mSpeed)
            {
                xVelocity = -mSpeed;
            }
        }
        // if the player is moving in the wrong direction decrease speed
        else
        {
            if (xVelocity > 0)
            {
                xVelocity -= mAcceleration * accelerationFactor;
            }
            else if (xVelocity < 0)
            {
                xVelocity += mAcceleration * accelerationFactor;
            }
            //  if we're going slow set speed to zero
            if (math.abs(xVelocity) < mSpeed / 2 && IsGrounded())
            {
                xVelocity = 0;
            }
        }

        if ( upOrDown == zDirection || zDirection == 0 )
        {
            zVelocity += upOrDown * mAcceleration * accelerationFactor;
            if (zVelocity > mSpeed)
            {
                zVelocity = mSpeed;
            }
            else if (zVelocity < -mSpeed)
            {
                zVelocity = -mSpeed;
            }
        }
        else
        {
            if (zVelocity > 0)
            {
                zVelocity -= mAcceleration * accelerationFactor;
            }
            else if (zVelocity < 0)
            {
                zVelocity += mAcceleration * accelerationFactor;
            }
            //  if we're going slow set speed to zero
            if (math.abs(zVelocity) < mSpeed / 2 && IsGrounded())
            {
                zVelocity = 0;
            }
        }

        velocity = new Vector3(xVelocity, playerRigidBody.linearVelocity.y, zVelocity);
        playerRigidBody.linearVelocity = velocity;

        Quaternion desiredRotation = Quaternion.Euler(0f, GetRotation(), 0f);
        yRotation = playerRigidBody.rotation;



        if (desiredRotation != yRotation && !(leftOrRight == 0 && upOrDown == 0) )
        {
            playerRigidBody.rotation = Quaternion.Slerp(yRotation, desiredRotation, 0.03125f);
        }
    }

    public float GetRotation ()
    {
        float radians = MathF.Atan2(-upOrDown, leftOrRight);
        float degrees = radians * Mathf.Rad2Deg;
        return degrees;
    }

    public void MakeDelivery()
    {

    }
}
