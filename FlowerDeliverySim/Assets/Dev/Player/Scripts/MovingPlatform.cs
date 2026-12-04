
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MovingPlatform : MonoBehaviour
{
    public float moveDistance = 5f;
    public float moveSpeed = 2f;
    public Vector3 moveDirection = Vector3.right;

    private Vector3 startPosition;
    private Vector3 previousPosition;

    public Vector3 FrameDelta { get; private set; }

    void Start()
    {
        startPosition = transform.position;
        previousPosition = startPosition;
    }

    void Update()
    {
        float movement = Mathf.PingPong(
            Time.time * moveSpeed,
            moveDistance
        );

        Vector3 targetPosition = startPosition +
            moveDirection.normalized * movement;

        transform.position = targetPosition;

        // Calculate exactly how far the platform moved this frame
        FrameDelta = targetPosition - previousPosition;

        previousPosition = targetPosition;
    }
}
