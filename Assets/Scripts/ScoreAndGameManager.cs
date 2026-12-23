using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class ScoreAndGameManager : MonoBehaviour
{
    public static ScoreAndGameManager Instance;

    public int currentScore = 0;
    public bool isGameOver = false;

    public UnityEvent<int> onScoreChanged;
    public UnityEvent onGameOver;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        currentScore = 0;
        isGameOver = false;
        Time.timeScale = 1f;
        onScoreChanged?.Invoke(currentScore);
    }

    public void AddScore(int points)
    {
        if (isGameOver) return;
        currentScore += points;
        onScoreChanged?.Invoke(currentScore);
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;
        onGameOver?.Invoke();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
