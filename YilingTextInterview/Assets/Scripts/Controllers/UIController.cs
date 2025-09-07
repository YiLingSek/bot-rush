using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("Player Health Bar")]
    [SerializeField] Slider playerHealthSlider;
    [SerializeField] TextMeshProUGUI playerHealthCountText;

    [Header("Waves")]
    [SerializeField] TextMeshProUGUI waveCountText;
    [SerializeField] TextMeshProUGUI countdownToNextWave;

    [Header("Scores")]
    [SerializeField] TextMeshProUGUI currentScoreText;
    [SerializeField] TextMeshProUGUI currentStreakText;

    [Header("Internal Data")]
    float maxPlayerHealth;

    void Start()
    {
        if (PlayerController.Instance != null)
        {
            maxPlayerHealth = PlayerController.Instance.GetHealth();
            HandlePlayerOnHit(maxPlayerHealth);
            PlayerController.Instance.OnInjured += HandlePlayerOnHit;
        }

        SubscribeToGameManagerEvents();
        InitializeUIWithCurrentState();
    }

    void OnDestroy()
    {
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.OnInjured -= HandlePlayerOnHit;
        }

        UnsubscribeFromGameManagerEvents();
    }

    private void SubscribeToGameManagerEvents()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += UpdateScoreUI;
            GameManager.Instance.OnStreakChanged += UpdateStreakUI;
            GameManager.Instance.OnWaveChanged += UpdateWaveUI;
            GameManager.Instance.OnWaveTimerChanged += UpdateWaveTimerUI;
        }
    }

    private void UnsubscribeFromGameManagerEvents()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged -= UpdateScoreUI;
            GameManager.Instance.OnStreakChanged -= UpdateStreakUI;
            GameManager.Instance.OnWaveChanged -= UpdateWaveUI;
            GameManager.Instance.OnWaveTimerChanged -= UpdateWaveTimerUI;
        }
    }

    private void InitializeUIWithCurrentState()
    {
        if (GameManager.Instance != null)
        {
            UpdateScoreUI(GameManager.Instance.CurrentScore);
            UpdateStreakUI(GameManager.Instance.CurrentStreak);
            UpdateWaveUI(GameManager.Instance.CurrentWave);
            UpdateWaveTimerUI(GameManager.Instance.CurrentTimeTilNextWave);
        }
    }

    private void HandlePlayerOnHit(float currentHealth)
    {
        if (playerHealthSlider == null || playerHealthCountText == null) return;

        playerHealthSlider.maxValue = maxPlayerHealth;
        playerHealthSlider.minValue = 0;
        playerHealthSlider.value = currentHealth;

        playerHealthCountText.text = currentHealth.ToString("F0");
    }

    private void UpdateScoreUI(int newScore)
    {
        if (currentScoreText != null)
            currentScoreText.text = newScore.ToString();
    }

    private void UpdateStreakUI(int newStreak)
    {
        if (currentStreakText != null)
            currentStreakText.text = newStreak.ToString();
    }

    private void UpdateWaveUI(int newWave)
    {
        if (waveCountText != null)
            waveCountText.text = newWave.ToString();
    }

    private void UpdateWaveTimerUI(float timeRemaining)
    {
        if (countdownToNextWave != null)
        {
            if (timeRemaining > 0)
            {
                countdownToNextWave.text =  timeRemaining.ToString("F1") + "s";
            }
            else
            {
                countdownToNextWave.text = "";
            }
        }
    }
}