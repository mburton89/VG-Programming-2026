using System.Collections;
using System.Runtime.ConstrainedExecution;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEditor.Hardware;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.UI.Image;

public class Passenger : MonoBehaviour
{
    public enum PassengerMovementType
    {
        Default,
        Anxious,
        Aggressive
    }
    public PassengerMovementType passengerMovementType;
    public float movementSpeed;
    private Vector3 targetPos;
    private Player player;

    void Start()
    {
        player = FindFirstObjectByType<Player>();
        targetPos = player.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Navigate();
    }
    void Navigate()
    {
        if (IsNearTargetPosition())
        {
            targetPos = GetNewTargetPosition();
        }
        else
        {
            var currentDirection = Vector3.up;
            currentDirection = targetPos - transform.position;
            Move(currentDirection.normalized);
        }

    }
    bool IsNearTargetPosition()
    {
        return Vector3.Distance(targetPos, transform.position) < 1;
    }
    Vector3 GetNewTargetPosition()
    {
        var newPosition = new Vector3();
        if (passengerMovementType == PassengerMovementType.Default)
        {
            var randomDistance = Random.Range(20f, 100f);
            newPosition = player.transform.position + (Random.onUnitSphere * randomDistance);
            newPosition.y = player.transform.position.y;
        }
        else if (passengerMovementType == PassengerMovementType.Anxious)
        {
            newPosition = (2*transform.position) - player.transform.position;
        }
        else
        {
            newPosition = player.transform.position;
        }
        return newPosition;
    }
    void Move(Vector3 direction)
    {
        transform.position += direction * (movementSpeed / 100);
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
