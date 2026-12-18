using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;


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

    public int minCustomers;
    public int maxCustomers;
    private int currentCustomers = 10;

    // use a for loop to spawn in customers for that level/day

    public GameObject miniMapMarker;
    private void Awake()
    {
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnCustomers();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnCustomers()
    {
        if ( currentCustomers < maxCustomers )
        {
            StartCoroutine(DelayCustomersSpawn());
        }

               

        
  
    }

    IEnumerator DelayCustomersSpawn()
    {
        foreach (GameObject spawnPoints in customerSpawnPoints)
        {
            minDistanceX = GetXAxis(customerSpawnPoints) - 10;
            maxDistanceX = GetXAxis(customerSpawnPoints) + 10;
            minDistanceZ = GetZAxis(customerSpawnPoints) - 10;
            maxDistanceZ = GetZAxis(customerSpawnPoints) + 10;

            yield return new WaitForSeconds(0.1f);
            float spawnXPoint = Random.Range(minDistanceX,maxDistanceX);
            float spawnZPoint = Random.Range(minDistanceZ, maxDistanceZ);
            Vector3 spawnPosition = new Vector3(spawnXPoint, 1, spawnZPoint);

            //int customerCount = Random.Range(minCustomers, maxCustomers + 1);
            GameObject newCustomer = Instantiate(customerPrefab, spawnPosition, Quaternion.identity);

            newCustomer.GetComponent<Customer>().spawnLocation = spawnPosition;
            newCustomer.GetComponent<Customer>().currentTarget = spawnPosition;
            // newCustomer.GetComponent<Customer>();

            

            GameObject newMiniMapMarker = Instantiate(miniMapMarker, new Vector3(0, 90, 0), transform.rotation);
            newMiniMapMarker.GetComponent<MiniMapFollow>().player = newCustomer.transform;
        }
    }

    public void RespawnNewCustomer(GameObject oldCustomer)
    {
        StartCoroutine(FlowersDeliveredToCustomer(oldCustomer));
    }

    IEnumerator FlowersDeliveredToCustomer(GameObject oldCustomer)
    {
        // blip customer whem given flowers, but it needs to wait for so many seconds before the blip
        // how to blip customers when given flower?
        yield return new WaitForSeconds(5);

        print("Destroy Customer");

        //customers go boom
        Destroy(oldCustomer);
        currentCustomers--;
        //TODO makeSpawnPosition choose a reandom customerSpawnPoint

        int index = Random.Range(0, customerSpawnPoints.Count);
        Vector3 spawnPosition = customerSpawnPoints[index].transform.position;

        //Spawn Just one customer
        GameObject newCustomer = Instantiate(customerPrefab, spawnPosition, Quaternion.identity);
        newCustomer.GetComponent<Customer>().spawnLocation = spawnPosition;
        newCustomer.GetComponent<Customer>().currentTarget = spawnPosition;
        currentCustomers++;

        GameObject newMiniMapMarker = Instantiate(miniMapMarker, new Vector3(0, 90, 0), transform.rotation);
        newMiniMapMarker.GetComponent<MiniMapFollow>().player = newCustomer.transform;
        
        // newCustomer.GetComponent<Customer>();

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
