using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.LowLevelPhysics;

public class TrainMovement : MonoBehaviour
{
    public Transform startDestination;
    //public Transform endDestination;
    public List<Transform> Stops;
    //public Vector3 direction;
    public float movementSpeed;
    //public float brakingSpeed;

    [HideInInspector] public int currentStopId;
    //Rigidbody trainRB;
    
    private bool readyToMove = true;

    private void Start()
    {
        startDestination = transform;
    }

    private void FixedUpdate()
    {
        MoveTrainToNextStop();
    }

    void IncrementStopId()
    {
        currentStopId += 1;

        //Resets the stop id to the start
        if (currentStopId >= Stops.Count)
        {
            currentStopId = 0;
        }
    }

    void MoveTrainToNextStop()
    {
        if (readyToMove != true)
            return;

        if (startDestination != Stops[currentStopId])
        {
            float choochoo = movementSpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, Stops[currentStopId].position, choochoo);

            if (transform.position == Stops[currentStopId].position)
            {
                //Add pause before moving again here
                IncrementStopId();

            }
        }
    }

    public void ReadyToMove(bool move)
    {
        readyToMove = move;
    }

    public bool CheckIfReadyToMove()
    {
        return readyToMove;
    }
}
