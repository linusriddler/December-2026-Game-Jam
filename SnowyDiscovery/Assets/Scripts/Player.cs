using Unity.VisualScripting;
using UnityEngine;


public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 5f;
    public float rotationSpeed = 200f;
    public GameObject Ship;
    public GameObject Cannonball;
    public float cannonballCooldown;
    public float nextFireTime;
    public Animator anim;

    void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Instantiate (Cannonball,transform.position + new Vector3(0, 5, 0),transform.rotation * Quaternion.Euler(0, 0, 180));
            nextFireTime = Time.time + cannonballCooldown;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Iceberg"))
            {
                Destroy(Ship);
            }
    }
    
}
