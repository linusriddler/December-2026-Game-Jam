using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Audio;

public class Iceberg : MonoBehaviour
{
    public float moveSpeed = 2f;
    public Sprite Broken;
    public SpriteRenderer IcebergRenderer;
    public AudioClip Explosion;
    public AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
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
            audioSource.PlayOneShot(Explosion);
        }
    }
}
