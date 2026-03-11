using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public Text scoreText;
    public GameObject startScreen;
    public GameObject gameOverScreen;
    public Text finalScoreText;

    private int score = 0;
    private bool gameStarted = false;

    void Awake()
    {
        // Ensure only one GameManager
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        ResetGame();
    }

    // RESET GAME STATE
    void ResetGame()
    {
        Time.timeScale = 0f;
        gameStarted = false;
        score = 0;

        UpdateScoreUI();

        if (startScreen != null) startScreen.SetActive(true);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (finalScoreText != null) finalScoreText.text = "";
    }

    // START GAME
    public void StartGame()
    {
        if (gameStarted) return;

        gameStarted = true;
        Time.timeScale = 1f;

        if (startScreen != null) startScreen.SetActive(false);
    }

    // ADD SCORE
    public void AddScore(int points = 1)
    {
        if (!gameStarted) return;

        score += points;
        UpdateScoreUI();
    }

    // UPDATE SCORE UI
    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = score.ToString("D4");
    }

    // GAME OVER
    public void GameOver()
    {
        if (!gameStarted) return;

        gameStarted = false;
        Time.timeScale = 0f;

        if (finalScoreText != null)
            finalScoreText.text = "Score: " + score.ToString("D4");

        if (gameOverScreen != null)
            gameOverScreen.SetActive(true);
    }

    // RESTART GAME
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // QUIT GAME
    public void QuitGame()
    {
        Debug.Log("Quit Game");

        Application.Quit();

        // Allows quitting in Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // CHECK IF GAME STARTED
    public bool IsGameStarted()
    {
        return gameStarted;
    }
}
