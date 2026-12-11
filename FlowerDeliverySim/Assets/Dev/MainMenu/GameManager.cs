using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private GameManager instance;

    [Header("Main Camera Variables")]
    public Transform mainCameraPivot;
    public float mainCameraTurnSpeed;
    private Quaternion targetCameraRotation = new Quaternion(0, 360, 0, 0);

    [Header("Set Dressing Variables")]
    public GameObject groundPlane;
    public List<GameObject> setDressingPrefabs;
    public float densityOfSetDressing;

    private void Awake()
    {
        instance = this;
    }
    
    private void FixedUpdate()
    {
        mainCameraPivot.Rotate(mainCameraPivot.up, mainCameraTurnSpeed);
    }

    public void SwapScene(int id)
    {
        SceneManager.LoadScene(id);
        // 0 = MainMenu
        // 1 = GamePlay
    }

    private void SpawnSetDressing()
    {
        Renderer planeRenderer = groundPlane.GetComponent<Renderer>();

        Bounds bounds = planeRenderer.bounds;

    }
}
