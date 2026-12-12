using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//find spawnpoints, use +- to keep spawn dynamic

public class CustomerSpawner : MonoBehaviour
{
    public static CustomerSpawner Instance;
    public GameObject customerPrefab;
    private float minDistanceX;
    private float maxDistanceX;
    private float minDistanceZ;
    private float maxDistanceZ;

    public List<GameObject> customerSpawnPoints; 

    //public int minCustomers;
    //public int maxCustomers;

    // use a for loop to spawn in customers for that level/day

    private void Awake()
    {
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnCustomer();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnCustomer()
    {
        StartCoroutine(DelayCustomerSpawn());
    }

    IEnumerator DelayCustomerSpawn()
    {
        foreach (GameObject spawnPoints in customerSpawnPoints)
        {
            minDistanceX = GetXAxis(customerSpawnPoints) - 10;
            maxDistanceX = GetXAxis(customerSpawnPoints) + 10;
            minDistanceZ = GetZAxis(customerSpawnPoints) - 10;
            maxDistanceZ = GetZAxis(customerSpawnPoints) + 10;

            yield return new WaitForSeconds(3);
            float spawnXPoint = Random.Range(minDistanceX,maxDistanceX);
            float spawnZPoint = Random.Range(minDistanceZ, maxDistanceZ);
            Vector3 spawnPosition = new Vector3(spawnXPoint, 0, spawnZPoint);

            //int customerCount = Random.Range(minCustomers, maxCustomers + 1);
            GameObject newCustomer = Instantiate(customerPrefab, spawnPosition, Quaternion.identity);

            newCustomer.GetComponent<Customer>().spawnLocation = spawnPosition;
            newCustomer.GetComponent<Customer>().currentTarget = spawnPosition;
            // newCustomer.GetComponent<Customer>();
        }
    }
    
    
    private void OnDestroy()
    {
        SpawnCustomer();
    }

    public float GetXAxis(List<GameObject> customerSpawnPoints)
    {
        int rand = Random.Range(0, customerSpawnPoints.Count);

        return customerSpawnPoints[rand].transform.position.x;
        
    }

    public float GetZAxis(List<GameObject> customerSpawnPoints)
    {
        int rand = Random.Range(0, customerSpawnPoints.Count);
        return customerSpawnPoints[rand].transform.position.z;
    }

}
