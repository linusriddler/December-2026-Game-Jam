using UnityEngine;

public class Cannonball : MonoBehaviour
{
    public float moveSpeed;
    public GameObject CannonBall;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.up * moveSpeed * Time.deltaTime);
        Destroy();
    }
    void Destroy()
    {
        if (collision.gameObject.CompareTag("Bound"))
        {
            Destroy(CannonBall);
        }
    }
}
