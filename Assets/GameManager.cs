using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Game Data")]
    private int score = 0;
    private bool isGameOver = false;

    [Header("UI")]
    public TMP_Text scoreText;
    public GameObject gameOverText;

    void Awake()
    {
        // Singleton
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Reset game
        Time.timeScale = 1f;

        // UI awal disembunyikan
        gameOverText.SetActive(false);
        scoreText.gameObject.SetActive(false);
    }

    // Tambah score
    public void AddScore()
    {
        if (isGameOver) return;

        score++;
    }

    // Game Over
    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        Time.timeScale = 0f;

        // Tampilkan UI
        gameOverText.SetActive(true);
        scoreText.gameObject.SetActive(true);

        // Update score akhir
        scoreText.text = "Score: " + score;
    }

    void Update()
    {
        // Restart pakai tombol R
        if (isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }

    void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}