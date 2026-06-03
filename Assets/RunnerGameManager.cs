using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class RunnerGameManager : MonoBehaviour
{
    public static RunnerGameManager Instance;

    public GameObject menuPanel;     
    public GameObject gameOverPanel;
    
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;

    private int score = 0;
    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        menuPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        scoreText.gameObject.SetActive(false); 
        
        Time.timeScale = 0f; 
    }

    public void StartGame()
    {
        menuPanel.SetActive(false);            
        scoreText.gameObject.SetActive(true);  
        Time.timeScale = 1f;                    
    }

    public void AddScore(int points)
    {
        if (isGameOver) return;
        score += points;
        scoreText.text = "Points: " + score;
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        
        Time.timeScale = 0f; 
        
        gameOverPanel.SetActive(true);
        finalScoreText.text = "Your score: " + score;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}