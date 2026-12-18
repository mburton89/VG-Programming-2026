using System;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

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
    public KeyCode sprintKey;

    public Rigidbody playerRigidBody;

    public ItemPickerUpper itemPickerUpper;
    //public Customer activeCustomer;

    [SerializeField] private Slider slider;
    private bool isSprinting = false;
    private bool sprintCooldown = false;
    private Coroutine sprintCoroutine;
    private float originalmSpeed;
    public float sprintAddition;

    private void Start()
    {
        originalmSpeed = mSpeed;
    }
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

        if (Input.GetKey(sprintKey))
        {
            if (!isSprinting)
            {
                SprintStart();
            }
        }
        else if (isSprinting)
        {
            SprintCancelled();
        }

        borderCheck();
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
        playerRigidBody.linearVelocity = velocity;

        Quaternion desiredRotation = Quaternion.Euler(0f, GetRotation(), 0f);
        yRotation = playerRigidBody.rotation;

        if (desiredRotation != yRotation && velocity != new Vector3(0.0f, 0.0f, 0.0f ))
        {
            playerRigidBody.rotation = Quaternion.Slerp(yRotation, desiredRotation, 0.03125f);
        }
    }

    public float GetRotation()
    {
        float radians = MathF.Atan2(-zDirection, xDirection);
        float degrees = radians * Mathf.Rad2Deg;
        return degrees;
    }
    private void SprintCancelled()
    {
        isSprinting = false;
    }

    private void SprintStart()
    {
        if (slider.value <= slider.minValue || ((slider.value < slider.maxValue) && sprintCooldown == true))
        {
            return;
        }
        else
        {
            sprintCooldown = false;
            isSprinting = true;

            if (sprintCoroutine == null)
            {
                sprintCoroutine = StartCoroutine(SprintRoutine());
            }
        }
    }

    IEnumerator SprintRoutine()
    {
        while (true)
        {
            if (isSprinting)
            {
                mSpeed = originalmSpeed + sprintAddition;
                slider.value -= 40f * Time.deltaTime;

                if (slider.value <= slider.minValue)
                {
                    slider.value = slider.minValue;
                    sprintCooldown = true;
                    isSprinting = false;
                }

            }
            else
            {
                mSpeed = originalmSpeed;
                slider.value += 20f * Time.deltaTime;
            }

            yield return null;
        }
    }

    private void borderCheck()
    {
        Vector3 slidePos;
        Vector3 currentPos = playerRigidBody.position;

        float borderX = Mathf.Clamp(currentPos.x, -49.5f, 49.5f);
        float borderY = Mathf.Clamp(currentPos.y, 0.45f, 1000f);
        float borderZ = Mathf.Clamp(currentPos.z, -49.5f, 49.5f);

        Vector3 targetPos = new Vector3(borderX, borderY, borderZ);

        if (currentPos != targetPos)
        {
            slidePos = Vector3.MoveTowards(currentPos, targetPos, 20f * Time.fixedDeltaTime);
            playerRigidBody.MovePosition(slidePos);
        }
    }

    public void MakeDelivery()
    {

    }
}
