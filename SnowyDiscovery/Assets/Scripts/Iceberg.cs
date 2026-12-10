using UnityEngine;

public class Iceberg : MonoBehaviour
{
    public float moveSpeed = Random.Range(5f, 30f);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.down * moveSpeed * Time.deltaTime);
    }

}
