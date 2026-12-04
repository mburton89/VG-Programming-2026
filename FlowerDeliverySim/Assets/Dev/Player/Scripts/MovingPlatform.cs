
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MovingPlatform : MonoBehaviour
{
    private Vector3 previousPosition;

    public Vector3 FrameDelta { get; private set; }

    void Update()
    {
        // Calculate exactly how far the platform moved this frame
        FrameDelta = transform.position - previousPosition;

        previousPosition = transform.position;
    }
}
