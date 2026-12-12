using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainMovement : MonoBehaviour
{
    [Header("Train Settings")]
    public List<Transform> Stops;
    public bool isRedTrain;
    public float pauseDuration = 5f;
    public float travelDuration = 5f;

    private int currentStopId;
    private bool forward = true;
    private Coroutine trainIsPaused;
    private Coroutine trainMovement;

    private void Start()
    {
        trainMovement = StartCoroutine(MoveToStop());
    }

    private IEnumerator MoveToStop()
    {
        while (true)
        {
            Vector3 startPosition = transform.position;
            Vector3 targetPosition = Stops[currentStopId].position;

            float elapsedTime = 0f;

            while (elapsedTime < travelDuration)
            {
                elapsedTime += Time.deltaTime;

                float percentageOfDistanceTraveled = Mathf.Clamp01(elapsedTime / travelDuration);

                transform.position = Vector3.Lerp(startPosition, targetPosition, percentageOfDistanceTraveled);

                yield return null;
            }

            transform.position = targetPosition;

            trainIsPaused = StartCoroutine(TrainPause());

            yield return trainIsPaused;
        }
    }

    private void IncrementStopId()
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

    private IEnumerator TrainPause()
    {
        yield return new WaitForSeconds(pauseDuration); // wait for this amount of time
        IncrementStopId(); // increment the stop id
        trainIsPaused = null; // say the the timer is over
    }
}