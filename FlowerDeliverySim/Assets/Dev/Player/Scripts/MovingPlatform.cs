
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float moveDistance = 5f;
    public float moveSpeed = 2f;
    public Vector3 moveDirection = Vector3.right;

    private Vector3 startPosition;

    //public Vector3 velocity;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        //Vector3 previousPostion = transform.position;
        float movement = Mathf.PingPong(
            Time.time * moveSpeed,
            moveDistance
        );

        transform.position = startPosition +
            moveDirection.normalized * movement;
        //velocity = new Vector3 (transform.position.x - previousPostion.x, transform.position.y - previousPostion.y, transform.position.z - previousPostion.z);
        //print(velocity.x);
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
            //Vector3 otherRB = other.GetComponent<Rigidbody>().linearVelocity;
            //float previousXVelocity = otherRB.x;
            other.gameObject.transform.parent = null;
            //other.GetComponent<Rigidbody>().linearVelocity = new Vector3 (otherRB.x + velocity.x, otherRB.y + velocity.y, otherRB.z + velocity.z);
            
            //print (otherRB.x);
            //print (previousXVelocity);
        }
    }
}
