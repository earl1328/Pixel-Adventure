using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AudioSource))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float jumpForce = 5f;
    public float rotationSpeed = 5f;
    public float maxRotation = 45f;
    public float minRotation = -90f;

    [Header("Audio")]
    public AudioClip jumpSound;
    public AudioClip dieSound;

    [Header("Death")]
    public float deathAnimationTime = 0.5f;

    private Rigidbody2D rb;
    private Animator animator;
    private AudioSource audioSource;
    private bool isDead = false;
    private Vector3 startPosition;

    private int idleState;
    private int jumpState;
    private int fallState;
    private int dieTrigger;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        startPosition = transform.position;

        idleState = Animator.StringToHash("Idle");
        jumpState = Animator.StringToHash("Jump");
        fallState = Animator.StringToHash("Fall");
        dieTrigger = Animator.StringToHash("Die");

        rb.gravityScale = 0;
        PlayAnimation(idleState);
    }

    void Update()
    {
        if (isDead) return;

        // First input starts game
        if (rb.gravityScale == 0 && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)))
        {
            rb.gravityScale = 1;
            GameManager.Instance.StartGame();
            Jump();
        }
        else if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }

        // Animation switching
        if (rb.velocity.y > 0.1f)
            PlayAnimation(jumpState);
        else if (rb.velocity.y < -0.1f)
            PlayAnimation(fallState);

        // Rotation
        float targetRotation = Mathf.Lerp(minRotation, maxRotation, rb.velocity.y / 10f + 0.5f);
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, targetRotation), rotationSpeed * Time.deltaTime);
    }

    void Jump()
    {
        rb.velocity = Vector2.up * jumpForce;
        PlayAnimation(jumpState);

        if (jumpSound != null)
            audioSource.PlayOneShot(jumpSound);
    }

    void PlayAnimation(int stateHash)
    {
        if (animator.GetCurrentAnimatorStateInfo(0).shortNameHash != stateHash)
        {
            animator.Play(stateHash);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isDead)
            Die();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // REMOVED: ScoreZone check - now handled by ScoreZone script only

        // Only handle Pipe collision here
        if (other.CompareTag("Pipe") && !isDead)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        rb.velocity = Vector2.zero;
        rb.gravityScale = 0;

        animator.SetTrigger(dieTrigger);

        if (dieSound != null)
            audioSource.PlayOneShot(dieSound);

        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        yield return new WaitForSecondsRealtime(deathAnimationTime);

        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();
    }

    public void ResetPlayer()
    {
        isDead = false;
        transform.position = startPosition;
        transform.rotation = Quaternion.identity;
        rb.velocity = Vector2.zero;
        rb.gravityScale = 0;

        animator.ResetTrigger(dieTrigger);
        PlayAnimation(idleState);
    }
}