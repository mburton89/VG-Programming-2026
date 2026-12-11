using System.Collections.Generic;
using UnityEngine;

public class ProceduralGeneration : MonoBehaviour
{
    public int gridDensity = 10;
    public List<GameObject> setDressingPrefabs;
    [Range(1, 100)] public int objectDensity;

    private Vector3[,] gridCenters;
    //get rid of later
    private Vector3 cellSize;

    private void Start()
    {
        GenerateGrid();
    }

    public void GenerateGrid()
    {
        Renderer planeRenderer = GetComponent<Renderer>();

        if (planeRenderer == null)
        {
            Debug.LogError("PlaneGrid requires a Renderer component on the same GameObject.");
            return;
        }

        if (gridDensity <= 0 || gridDensity <= 0)
        {
            Debug.LogError("Rows and columns must be greater than zero.");
            return;
        }

        Bounds bounds = planeRenderer.bounds;

        Vector3 bottomLeft = bounds.min;

        float cellWidth = bounds.size.x / gridDensity;
        float cellDepth = bounds.size.z / gridDensity;

        //Get rid of later
        cellSize = new Vector3(cellWidth, 0.1f, cellDepth);

        gridCenters = new Vector3[gridDensity, gridDensity];

        for (int x = 0; x < gridDensity; x++)
        {
            for (int z = 0; z < gridDensity; z++)
            {
                float centerX = bottomLeft.x + (x * cellWidth) + (cellWidth / 2);
                float centerZ = bottomLeft.z + (z * cellDepth) + (cellDepth / 2);

                Vector3 center = new Vector3(centerX, bounds.center.y, centerZ);

                gridCenters[x, z] = center;
            }
        }

        foreach (Vector3 spawnPoint in gridCenters)
        {
            int randomCheck = Random.Range(1, 100);

            if (randomCheck <= objectDensity)
            {
                int randomId = Random.Range(0, setDressingPrefabs.Count);

                Instantiate(setDressingPrefabs[randomId], spawnPoint, transform.rotation);
            }
        }
    }

    // Get rid of later
    private void OnDrawGizmos()
    {
        if (gridCenters == null) return;

        Gizmos.color = Color.green;

        for (int x = 0; x < gridDensity; x++)
        {
            for (int z = 0; z < gridDensity; z++)
            {
                Gizmos.DrawWireCube(gridCenters[x, z], cellSize);
            }
        }
    }
}
