using UnityEngine;

public class ObjectMover : MonoBehaviour
{
    // The speed at which the object will move
    public float speed = 5f;

    // The point where the object will reset its position
    public float resetXPosition = -15f;
    public float startXPosition = 15f;

    // A boolean to distinguish between obstacles and platforms
    public bool isPlatform;

    void Update()
    {
        // 1. Move the object to the left
        // transform.Translate(Vector2.left * speed * Time.deltaTime);

        // 2. Flip the object based on its height. This is a separate check!
        if (transform.position.y == -1.2f) {
            transform.Translate(Vector2.right *speed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0, 0, 180);
        } else {
            transform.Translate(Vector2.left * speed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        // 3. Check if the object is off-screen. This is also a separate check!
        if (transform.position.x < resetXPosition)
        {
            if (isPlatform)
            {
                // If the "Is Platform" box is checked, it teleports
                transform.position = new Vector2(startXPosition, transform.position.y);
            }
            else
            {
                // If the "Is Platform" box is UNchecked, it gets destroyed
                Destroy(gameObject);
            }
        }
    }
}