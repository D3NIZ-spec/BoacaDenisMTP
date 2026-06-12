using UnityEngine;
using TMPro; // Pentru textele de pe ecran
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;      // Textul pentru scorul curent
    public TextMeshProUGUI highScoreText;  // Textul pentru High Score

    private bool isGameOver = false;
    private int currentScore = 0;
    private int highScore = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // Ascundem ecranul de Game Over la început
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Time.timeScale = 1f;

        // Încărcăm cel mai mare scor salvat în calculator (dacă nu există, e 0)
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateScoreUI();
    }

    void Update()
    {
        // Dacă e Game Over și apeși SPACE, jocul repornește
        if (isGameOver && Input.GetKeyDown(KeyCode.Space))
        {
            RestartGame();
        }
    }

    // Funcția care adaugă puncte când omori un inamic
    public void AddScore(int amount)
    {
        if (isGameOver) return;

        currentScore += amount;

        // Dacă ai depășit recordul, îl actualizăm și îl SALVEAZA permanent
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "SCOR: " + currentScore;
        if (highScoreText != null) highScoreText.text = "HIGH SCORE: " + highScore;
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); // Aici aprindem ecranul!
        }

        Time.timeScale = 0f; // Înghețăm jocul
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Dezghețăm timpul înainte de restart
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}