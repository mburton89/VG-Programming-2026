using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.LowLevelPhysics;

public class TrainMovement : MonoBehaviour
{
    //public Transform startDestination;
    public List<Transform> Stops;
    public float movementSpeed;
    //public float brakingSpeed;
    public bool isRedTrain;
    public float pauseDuration = 5f;

    private int currentStopId;
    private bool forward = true;
    private Coroutine trainIsPaused; // Coroutine variable that gets the pause timer assigned to it

    private void Start()
    {

    }

    private void FixedUpdate()
    {
        float choochoo = movementSpeed * Time.deltaTime;

        transform.position = Vector3.MoveTowards(transform.position, Stops[currentStopId].position, choochoo);

        if (transform.position == Stops[currentStopId].position)
        {
            //Wait here
            if (trainIsPaused == null) // check if a pause timer currently exists
                trainIsPaused = StartCoroutine(trainPause()); // assign the new timer to the coroutine (timer) variable
            //IncrementStopId();
        }
    }
    
    void IncrementStopId()
    {
        if (forward)
        {
            currentStopId++;
        }
        else
        {
            currentStopId--;
        }

        if (isRedTrain)
        {
            if (currentStopId == Stops.Count)
            {
                currentStopId = 0;
            }
        }
        else if (currentStopId == Stops.Count - 1)
        {
            forward = false;
        }
        else if (currentStopId == 0)
        {
            forward = true;
        }
    }

    IEnumerator trainPause()
    {
        yield return new WaitForSeconds(pauseDuration); // wait for this amount of time
        IncrementStopId(); // increment the stop id
        trainIsPaused = null; // say the the timer is over
    }
}