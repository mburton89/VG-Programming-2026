using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float mSpeed;
    public float mAcceleration;
    
    float leftOrRight;
    float upOrDown;

    float xVelocity;
    float zVelocity;

    float xDirection;
    float zDirection;

    Quaternion yRotation;

    public Vector3 velocity;

    public KeyCode leftKey;
    public KeyCode rightKey;
    public KeyCode upKey;
    public KeyCode downKey;

    public Rigidbody playerRigidBody;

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

        

        MoveAndSlide();

    }

    public void MoveAndSlide()
    {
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

        // compair that to the directions the player is trying to move it
        if ( leftOrRight == xDirection || xDirection == 0 )
        {
            // if the player is moving in the desired direction add acceleration and cap speed
            xVelocity += leftOrRight * mAcceleration;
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
                xVelocity -= mAcceleration;
            }
            else if (xVelocity < 0)
            {
                xVelocity += mAcceleration;
            }
            //  if we're going slow set speed to zero
            if (math.abs(xVelocity) < mSpeed / 2)
            {
                xVelocity = 0;
            }
        }

        if ( upOrDown == zDirection || zDirection == 0 )
        {
            zVelocity += upOrDown * mAcceleration;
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
                zVelocity -= mAcceleration;
            }
            else if (zVelocity < 0)
            {
                zVelocity += mAcceleration;
            }
            //  if we're going slow set speed to zero
            if (math.abs(zVelocity) < mSpeed / 2)
            {
                zVelocity = 0;
            }
        }

        velocity = new Vector3(xVelocity, 0, zVelocity);
        //playerRigidBody.position += velocity;
        playerRigidBody.linearVelocity = velocity;

        Quaternion desiredRotation = Quaternion.Euler(0f, GetRotation(), 0f);
        yRotation = playerRigidBody.rotation;

        //float rightCheck = desiredRotation - yRotation;
        //float leftCheck = yRotation - desiredRotation + 180;
        //if leftCheck is bigger than rightCheck, turn character counterclockwise, else if rightCheck is bigger than leftCheck, turn clockwise

        if (desiredRotation != yRotation && velocity != new Vector3(0.0f, 0.0f, 0.0f ))
        {
            playerRigidBody.rotation = Quaternion.Slerp(yRotation, desiredRotation, 0.125f); // there's still problems
        }
        //{
        //    if (leftCheck < rightCheck)
        //    {
        //        Debug.Log("current clockwise difference is " + (yRotation - desiredRotation));
        //        yRotation = Mathf.Lerp(yRotation, desiredRotation, 0.0625f);
        //    }
        //    else if (rightCheck < leftCheck)
        //    {
        //        Debug.Log("current counterclockwise difference is " + (yRotation - desiredRotation));
        //        yRotation = Mathf.Lerp(yRotation, desiredRotation, 0.0625f);

        //    }
        //}
    }

    public float GetRotation ()
    {
        float radians = MathF.Atan2(-zDirection, xDirection);
        float degrees = radians * Mathf.Rad2Deg;
        return degrees;
    }

    public void MakeDelivery()
    {

    }
}
