
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MovingPlatform : MonoBehaviour
{
    public float moveDistance = 5f;
    public float moveSpeed = 2f;

    public Vector3 moveDirection = Vector3.right;

    private Vector3 startPosition;
    private Vector3 previousTargetPosition;

    private Rigidbody platformRigidbody;
    private Collider platformCollider;

    public Vector3 PlatformDelta { get; private set; }

    void Start()
    {
        startPosition = transform.position;
        previousTargetPosition = startPosition;

        platformRigidbody = GetComponent<Rigidbody>();
        platformCollider = GetComponent<Collider>();

        if (platformRigidbody != null)
        {
            platformRigidbody.isKinematic = true;
            platformRigidbody.interpolation =
                RigidbodyInterpolation.Interpolate;
        }
    }

    void FixedUpdate()
    {
        float movement = Mathf.PingPong(
            Time.time * moveSpeed,
            moveDistance
        );

        Vector3 targetPosition = startPosition +
            moveDirection.normalized * movement;

        PlatformDelta = targetPosition - previousTargetPosition;

        previousTargetPosition = targetPosition;

        if (platformRigidbody != null)
        {
            platformRigidbody.MovePosition(targetPosition);
        }
        else
        {
            transform.position = targetPosition;
        }
    }

    void OnCollisionStay(Collision collision)
    {
        Player player = collision.gameObject.GetComponentInParent<Player>();

        if (player == null)
            return;

        // Only carry the player when standing on top

        Collider playerCollider = collision.collider;

        if (playerCollider.bounds.min.y >=
            platformCollider.bounds.max.y - 0.15f)
        {
            player.SetMovingPlatform(this);
        }
    }

    void OnCollisionExit(Collision collision)
    {
        Player player = collision.gameObject.GetComponentInParent<Player>();

        if (player == null)
            return;

        player.RemoveMovingPlatform(this);
    }
}
