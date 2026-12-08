using UnityEngine;

public class Drifting : MonoBehaviour
{
    public Rigidbody2D rb;

    public float moveSpeed = 5f;
    public float rotationSpeed = 200f;
    public float acceleration = 10f;
    public float drag = 1f;
    public float braking = 5f;
    void Update()
    {
        float moveInput = Input.GetAxisRaw("Vertical");
        float rotateInput = Input.GetAxisRaw("Horizontal");
        rb.angularVelocity = -rotateInput * rotationSpeed;
        Vector2 movement = (Vector2)transform.up * moveInput;
        rb.AddForce(movement * acceleration);
        if (rb.linearVelocity.magnitude > moveSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * moveSpeed;
        }
        if (moveInput == 0)
        {
            rb.linearVelocity = Vector2.Lerp(
                rb.linearVelocity,
                Vector2.zero,
                drag * Time.deltaTime
            );
        }
        if (Input.GetKey(KeyCode.Space))
        {
            rb.linearVelocity = Vector2.Lerp(
                rb.linearVelocity,
                Vector2.zero,
                braking * Time.deltaTime
            );
        }
    }
}
