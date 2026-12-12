using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class Customer : MonoBehaviour
{
    public float movementSpeed;
    //float angle;
    private float maxDistanceX;
    private float maxDistanceZ;
    private float minDistanceX;
    private float minDistanceZ;
    public Vector3 currentTarget;

    [HideInInspector]
    public Vector3 spawnLocation;
    

    //float timeCounter = 0;
    public bool waiting = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //currentTarget = new Vector3(Random.Range(minDistanceX, maxDistanceX), 1.5f, Random.Range(minDistanceZ, maxDistanceZ));
        
        // fix with math? 
        // maybe reference CustomerSpawner
        // min/max distances within the spawn points

        //use spawnpoints to have it move within those isntead of a min/max distance
    }

    // Update is called once per frame
    void Update()
    {

        if (transform.position == currentTarget && waiting==false)
        {
            Debug.Log("Move to new point");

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
        //CallList();
        yield return new WaitForSeconds(.5f);

        minDistanceX = spawnLocation.x - 10;
        maxDistanceX = spawnLocation.x + 10;
        minDistanceZ = spawnLocation.z - 10;
        maxDistanceZ = spawnLocation.z + 10;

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

    public void CallList()
    {
        //spawnLocation = FindObjectOfType<CustomerSpawner>().customerSpawnPoints;

        if(spawnLocation == null)
        {
            Debug.Log(":(");
        }
    }

    public void HandlePlayerCollision()
    {

    }



    public float GetXAxis(List<GameObject>spawnLocation )
    {
        return transform.position.x;
    }

    public float GetZAxis(List<GameObject> spawnLocation)
    {
        return transform.position.z;
    }
}
