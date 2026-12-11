using UnityEngine;

public class MiniMapFollow : MonoBehaviour
{
    public Transform player;

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        Vector3 newPosition = player.position;
        newPosition.y = transform.position.y;
        transform.position = newPosition;
    }
}
