using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Customer : MonoBehaviour
{
    public float movementSpeed;
    //float angle;
    public float maxDistanceX;
    public float maxDistanceZ;
    public float minDistanceX;
    public float minDistanceZ;
    public Vector3 currentTarget;

    //float timeCounter = 0;
    public bool waiting = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentTarget = new Vector3(Random.Range(minDistanceX, maxDistanceX), 1.5f, Random.Range(minDistanceZ, maxDistanceZ));
        // fix with math? 
        // maybe reference CustomerSpawner
        // min/max distances within the spawn points

        //use spawnpoints to have it move within those isntead of a min/max distance
    }

    // Update is called once per frame
    void Update()
    {

        if (transform.position == currentTarget  &&waiting==false)
        {
            StartCoroutine(MoveToNewPoint());
            waiting = true;
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, currentTarget, 0.5f * Time.deltaTime * movementSpeed);
        }
            ////angle = Random.Range(0, maxDistance);
            //angle += movementSpeed * Time.deltaTime;
            //transform.position = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle) ) * maxDistance;
            //MoveCustomer();
    }

    IEnumerator MoveToNewPoint()
    {
        yield return new WaitForSeconds(.5f);

        currentTarget = new Vector3(Random.Range(minDistanceX, maxDistanceX), 1.5f, Random.Range(minDistanceZ, maxDistanceZ));
        waiting = false;
    }


    public void MoveCustomer()
    {

        //timeCounter += Time.deltaTime;
        //float x = Mathf.Cos(timeCounter);
        //float y = 0;
        //float z = Mathf.Sin(timeCounter);
        //transform.position = new Vector3(x, y, z);

        //Vector3 newRotation = new Vector3(0, 1, 0);
        //transform.Rotate(newRotation);
        //transform.position += Vector3.forward * movementSpeed;

        //Vector3 movement = transform.position += Vector3.forward * movementSpeed;
        //movement = transform.rotation * movement;
        //Vector3 movement = transform.position * movementSpeed;
        // movement = transform.right * movementSpeed;

    }

    

    public void HandlePlayerCollision()
    {

    }
}
