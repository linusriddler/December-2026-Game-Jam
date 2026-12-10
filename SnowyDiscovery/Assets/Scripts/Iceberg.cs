using UnityEngine;

public class Iceberg : MonoBehaviour
{
    public float minSpeed = 5f;
    public float maxSpeed = 30f;
    private float randomSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        randomSpeed = Random.Range(minSpeed, maxSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.down * randomSpeed * Time.deltaTime);
    }

}
