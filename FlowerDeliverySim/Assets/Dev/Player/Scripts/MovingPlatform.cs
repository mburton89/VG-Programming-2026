
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MovingPlatform : MonoBehaviour
{
    public float moveDistance = 5f;
    public float moveSpeed = 2f;
    public Vector3 moveDirection = Vector3.right;

    public float momentumMultiplier = 10f;

    private Vector3 startPosition;

    private Vector3 previousPosition;

    public Vector3 PositionDelta { get; private set; }

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.PingPong(
            Time.time * moveSpeed,
            moveDistance
        );

        transform.position = startPosition +
            moveDirection.normalized * movement;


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
            Vector3 velocity = GetVelocity();
            print(velocity);
            other.gameObject.transform.parent = null;
            Player player = other.gameObject.GetComponent<Player>();
            player.inheritVelocity(velocity.x*momentumMultiplier, velocity.z*momentumMultiplier);
        }
    }
    //gets velocity
    Vector3 GetVelocity()
    {
        return PositionDelta / Time.deltaTime;
    }
}
