
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MovingPlatform : MonoBehaviour
{
    public float moveDistance = 5f;
    public float moveSpeed = 2f;
    public Vector3 moveDirection = Vector3.right;

    private Vector3 startPosition;
    private Vector3 previousPosition;

    private Rigidbody platformRigidbody;

    private Player currentPlayer;

    void Start()
    {
        startPosition = transform.position;
        previousPosition = startPosition;

        platformRigidbody = GetComponent<Rigidbody>();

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

        Vector3 platformDelta = targetPosition - previousPosition;

        if (currentPlayer != null)
        {
            currentPlayer.playerRigidBody.MovePosition(
                currentPlayer.playerRigidBody.position + platformDelta
            );
        }

        if (platformRigidbody != null)
        {
            platformRigidbody.MovePosition(targetPosition);
        }
        else
        {
            transform.position = targetPosition;
        }

        previousPosition = targetPosition;
    }

    void OnCollisionStay(Collision collision)
    {
        Player player = collision.gameObject.GetComponentInParent<Player>();

        if (player == null)
            return;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                currentPlayer = player;
                return;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        Player player = collision.gameObject.GetComponentInParent<Player>();

        if (player == currentPlayer)
        {
            currentPlayer = null;
        }
    }
}
