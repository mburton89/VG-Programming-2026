using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private GameManager instance;
    private Quaternion targetCameraRotation = new Quaternion(0, 360, 0, 0);
    public Transform mainCameraPivot;
    public float mainCameraTurnSpeed;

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
}
