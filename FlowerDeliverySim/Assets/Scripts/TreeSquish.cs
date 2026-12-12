using UnityEngine;

public class TreeSquish : MonoBehaviour
{
    public float squishAmount = 0.2f;
    public float speed = 2f;

    private Vector3 startScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startScale = transform.localScale;

        squishAmount *= Random.RandomRange(0.8f, 1.2f);
        speed *= Random.RandomRange(0.8f, 1.2f);
    }

    // Update is called once per frame
    void Update()
    {
        float wave = Mathf.Sin(Time.time * speed);

        float scaleY = startScale.z * (1f - wave * squishAmount);
        float scaleX = startScale.z * (1f + wave * (squishAmount * 0.5f));
        float scaleZ = startScale.z * (1f + wave * (squishAmount * 0.5f));
        
        transform.localScale = new Vector3(scaleX, scaleY, scaleZ);
    }
}
