using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    public Transform player;
    public Transform mainCamera;
    public float xOffset;
    public float zOffset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        mainCamera.position = new Vector3(player.position.x + xOffset, mainCamera.position.y, player.position.z + zOffset);
        borderCheck();
    }

    private void borderCheck()
    {
        Vector3 currentPos = mainCamera.position;

        float borderX = Mathf.Clamp(currentPos.x, -49.5f, 40.5f);
        float borderY = Mathf.Clamp(currentPos.y, 0.45f, 1000f);
        float borderZ = Mathf.Clamp(currentPos.z, -60.5f, 40.5f);

        Vector3 targetPos = new Vector3(borderX, borderY, borderZ);

        if (currentPos != targetPos)
        {
            mainCamera.position = targetPos;
        }
    }

}
