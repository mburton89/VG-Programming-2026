
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MovingPlatform : MonoBehaviour
{
    private Vector3 previousPosition;

    public Vector3 PositionDelta { get; private set; }

    void Update()
    {
        // Calculate exactly how far the platform moved this frame
        PositionDelta = transform.position - previousPosition;

        previousPosition = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag.Equals("Player"))
        {
            other.gameObject.transform.parent = this.transform;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag.Equals("Player"))
        {
            other.gameObject.transform.parent = null;
        }
    }
    //gets velocity
    Vector3 GetVelocity()
    {
        return PositionDelta / Time.deltaTime;
    }
}
