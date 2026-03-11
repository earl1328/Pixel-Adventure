using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Pipe : MonoBehaviour
{
    [HideInInspector] public float moveSpeed = 3f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameStarted())
            rb.velocity = Vector2.left * moveSpeed;
        else
            rb.velocity = Vector2.zero;
    }

    public void SetSpeed(float speed)
    {
        moveSpeed = speed;
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
