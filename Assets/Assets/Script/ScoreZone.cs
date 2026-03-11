using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ScoreZone : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip scoreSound;
    [Range(0f, 1f)] public float volume = 1f;

    private bool scored = false;
    private AudioSource audioSource;

    void Awake()
    {
        // Ensure collider is trigger
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;

        // Setup audio source
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Already scored, don't count again
        if (scored) return;

        if (other.CompareTag("Player"))
        {
            scored = true;

            // Add 1 point - ONLY PLACE THAT SCORES
            if (GameManager.Instance != null)
                GameManager.Instance.AddScore(1);

            // Play sound
            if (scoreSound != null)
                audioSource.PlayOneShot(scoreSound, volume);
        }
    }

    // Call this when game restarts to allow scoring again
    public void ResetScoreZone()
    {
        scored = false;
    }
}