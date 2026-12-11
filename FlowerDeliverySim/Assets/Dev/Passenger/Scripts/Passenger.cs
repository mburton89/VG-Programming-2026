using System.Collections;
using System.Runtime.ConstrainedExecution;
using UnityEditor.Hardware;
using UnityEngine;

public class Passenger : MonoBehaviour
{
    public enum PassengerMovementType
    {
        Default,
        //THIS EXISTS SO IT'S EASIER TO RUN INTO PASSENGERS DURING PLAYTESTING. IT ISN'T FOR THE FINAL GAME.
        RoadRage
    }
    public PassengerMovementType passengerMovementType;
    public float MovementSpeed;
    public float MovementDistance;
    public float MaxRadius;
    public float AveragePauseTime;

    private Vector3 startingPoint;
    private Vector3 currentDirection;
    private Vector3 targetPos;
    private bool isNavigating;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isNavigating = true;
        startingPoint = transform.position;
        targetPos = GetTargetPos();
    }

    // Update is called once per frame
    void Update()
    {
        Navigate();
    }
    void Navigate()
    {
        if(passengerMovementType == PassengerMovementType.Default)
        {
            NavigateDefault();
        }
        else
        {
            NavigateRoadRage();
        }
    }
    void NavigateDefault()
    {
        if (!isNavigating)
        {
            return;
        }
        if (Vector3.Distance(transform.position, targetPos) > 0.1f)
        {
            Move(currentDirection);
        }
        else
        {
            StartCoroutine(PauseNavigation());
        }
    }
    void NavigateRoadRage()
    {
        var player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            var direction = player.transform.position - transform.position;
            transform.position += direction * MovementSpeed;
        }
    }
    Vector3 GetTargetPos()
    {
        var rotation = Quaternion.AngleAxis(Random.Range(-180,180),Vector3.up);
        currentDirection = rotation * transform.forward;
        return transform.position + currentDirection * MovementDistance;
    }
    bool IsWithinDistance(Vector3 targetPos)
    {
        return Vector3.Distance(targetPos, startingPoint) < MaxRadius;
    }
    IEnumerator PauseNavigation()
    {
        isNavigating = false;
        yield return new WaitForSeconds(AveragePauseTime * Random.Range(0.75f,1.25f));
        isNavigating = true;
        do
        {
            targetPos = GetTargetPos();
        } while (!IsWithinDistance(targetPos));
    }
    void Move(Vector3 direction)
    {
        transform.position += direction * MovementSpeed;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Player player))
        {
            CollideWithPlayer(player);
        }
        else if (collision.gameObject.TryGetComponent(out Passenger passenger))
        {
            CollideWithOtherPassenger(passenger);
        }
    }
    void CollideWithPlayer(Player player)
    {
        var itemPickerUpper = player.itemPickerUpper;
        if (itemPickerUpper.activeItem != null)
        {
            itemPickerUpper.DropItem();
        }
    }
    void CollideWithOtherPassenger(Passenger passenger)
    {

    }

}
