using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AltPlayerMovement : MonoBehaviour
{
    [SerializeField] private float sailSpeed = 5f;
    [SerializeField] private float turnSpeed = 90f; // Degrees per second

    private  Rigidbody2D rb;
    private float turnInput;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // A / Left Arrow turns counter-clockwise (+1), D / Right Arrow turns clockwise (-1)
        turnInput = Input.GetAxisRaw("Horizontal");
    }

    
    private void FixedUpdate()
    {
        // Rotate around Z so transform.up always points where the boat is facing
        if(!Mathf.Approximately(turnInput,0f))
        {
            float angleDelta = turnInput * turnSpeed * Time.fixedDeltaTime;
            rb.MoveRotation(rb.rotation + angleDelta);
        }

        // Move straight along the boat's current forward direction (local +Y)
        Vector2 forwardDirection = transform.up;
        rb.MovePosition(rb.position + forwardDirection * sailSpeed * Time.fixedDeltaTime);
    }
}
