using UnityEngine;


public class PlayerController : MonoBehaviour
{
    // A reference to the Rigidbody 2D component
    private Rigidbody2D rb;

    // How high the player will jump
    public float jumpForce = 5f;

    // A boolean to track if the player is on the ground
    public bool isGrounded;

    // A reference to a child object that will check for ground
    public Transform groundCheck;

    // The radius of the ground check sphere
    public float groundCheckRadius = 0.2f;

    // The LayerMask for the ground
    public LayerMask groundLayer;


    public GameManager gameManager;

    // Get the Rigidbody2D component when the game starts
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // This is called every frame
    void Update()
    {
        // Check if the player is on the ground
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Check for player input (e.g., spacebar) and if they are on the ground
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            // Apply an upward force to the Rigidbody 2D to make the character jump
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
    // This is a special Unity function that is called when a 2D collider touches another
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the object we collided with has the tag "Obstacle"
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            gameManager.GameOver();
        }
    }
}