using UnityEngine;

public class Cannonball : MonoBehaviour
{
    public float moveSpeed;
    void Start()
    {
        
    }
    void Update()
    {
        transform.Translate(Vector2.down * moveSpeed * Time.deltaTime);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Boundary"))
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Iceberg"))
        {
            Destroy(gameObject);
        }
    }
}
