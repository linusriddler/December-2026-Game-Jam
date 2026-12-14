
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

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

    [Header("Shipwreck")]
    public SpriteRenderer shipRenderer;
    public Sprite shipwreckSprite;
    private bool isDead = false;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;

    [Header("Distance Counter")]
    public TMP_Text distanceText;
    public float distancePerSecond = 10f;
    private float distance = 0f;

    void Start()
    {
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        distanceText.text = "DISTANCE: 000000";
    }

    void Update()
    {
        if (isDead)
        {
            return;
        }

        // Distance counter
        distance += distancePerSecond * Time.deltaTime;

        distanceText.text = "DISTANCE: " +
            Mathf.FloorToInt(distance).ToString("D6");

        // Player movement
        float moveInput = Input.GetAxisRaw("Horizontal");

        rb.linearVelocity = new Vector2(
            moveInput * moveSpeed, rb.linearVelocity.y);

        //// Cannonball firing
        //if (Input.GetKeyDown(KeyCode.Space) &&
        //    Time.time >= nextFireTime)
        //{
        //    Instantiate(
        //        Cannonball,
        //        transform.position + new Vector3(0, 5, 0),
        //        transform.rotation * Quaternion.Euler(0, 0, 180)
        //    );

        //    nextFireTime = Time.time + cannonballCooldown;
        //}
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Iceberg") && !isDead)
        {
            Shipwreck();
        }
    }

    private void Shipwreck()
    {
        isDead = true;

        // Stop player movement
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.simulated = false;

        // Disable animations
        if (anim != null)
        {
            anim.enabled = false;
        }

        // Change ship sprite
        shipRenderer.sprite = shipwreckSprite;

        // Display Game Over menu
        gameOverPanel.SetActive(true);

        // Freeze gameplay
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
