using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 5f;
    public float rotationSpeed = 200f;
    void Update()
    {
        float moveInput = Input.GetAxisRaw("Vertical");
        float rotateInput = Input.GetAxisRaw("Horizontal");

        rb.linearVelocity = (Vector2)transform.up * moveInput * moveSpeed;

        rb.angularVelocity = -rotateInput * rotationSpeed;
    }
}
