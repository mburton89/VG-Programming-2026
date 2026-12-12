using UnityEngine;

public class FlowerRotator : MonoBehaviour
{
    public float maxAngle = 45f;
    public float speed = 2f;

    private Quaternion startRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxAngle *= Random.Range(0.8f, 1.2f);
        speed *= Random.Range(0.8f, 1.2f);

        startRotation = transform.localRotation;
    }

    // Update is called once per frame
    void Update()
    {
        float angle = Mathf.Sin(Time.time * speed) * maxAngle;

        transform.localRotation = startRotation * Quaternion.Euler(0f, 0f, angle);
    }
}
