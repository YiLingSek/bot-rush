using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUIManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button quitButton;
    
    void Start()
    {
        SetupUI();
        SetupButtons();
    }
    
    private void SetupUI()
    {
        if (GameManager.Instance != null)
        {
            int currentScore = GameManager.Instance.CurrentScore;
            int highScore = GameManager.Instance.HighScore;
            
            // Check for new high score
            if (currentScore > highScore)
            {
                GameManager.Instance.SetHighScore(currentScore);
                highScore = currentScore;
            }
            
            // Update UI
            if (finalScoreText != null)
            {
                finalScoreText.text = currentScore.ToString();
            }
            
            if (bestScoreText != null)
            {
                bestScoreText.text = highScore.ToString();
            }
        }
        else
        {
            if (finalScoreText != null) finalScoreText.text = "0";
            if (bestScoreText != null) bestScoreText.text = "0";
        }
    }
    
    private void SetupButtons()
    {
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }
        
        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitGame);
        }
    }
    
    private void RestartGame()
    {
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Click);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
    }
    
    private void QuitGame()
    {
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Click);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitGame();
        }
        else
        {
            // Fallback quit
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }
    }
}