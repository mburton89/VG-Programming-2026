
using UnityEngine;

public class MovingPlatform1 : MonoBehaviour
{
    public float moveDistance = 5f;
    public float moveSpeed = 2f;
    public Vector3 moveDirection = Vector3.right;

    private Vector3 startPosition;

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
}
