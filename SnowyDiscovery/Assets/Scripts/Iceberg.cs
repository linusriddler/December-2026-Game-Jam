using JetBrains.Annotations;
using UnityEngine;

public class Iceberg : MonoBehaviour
{
    public float moveSpeed = 2f;
    public Sprite Broken;
    public SpriteRenderer IcebergRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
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
        if (collision.gameObject.CompareTag("Cannonball"))
        {
            gameObject.tag = "Broken";
            IcebergRenderer.sprite = Broken;
        }
    }
}
