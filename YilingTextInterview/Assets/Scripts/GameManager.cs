using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Cursor Settings")]
    [SerializeField] Texture2D gameSceneCursor;
    [SerializeField] Vector2 cursorHotspot = Vector2.zero;

    [Header("Scene Names")]
    [SerializeField] string mainMenuSceneName = "MainMenu";
    [SerializeField] string gameSceneName = "MainGame";
    [SerializeField] string gameOverSceneName = "EndGame";
    [SerializeField] private float gameOverDelay = 2f;
    
    public bool isGameOver = false;

    [Header("Game State")]
    [SerializeField] int currentScore = 0;
    [SerializeField] int currentStreak = 0;
    [SerializeField] int currentWave = 1;
    [SerializeField] float currentTimeTilNextWave = 0f;
    [SerializeField] float lastKillTime = 0f;
    [SerializeField] bool comboActive = false;

    [Header("High Score")]
    [SerializeField] private int highScore = 0;

    [Header("Pause Settings")]
    [SerializeField] private bool isPaused = false;
    
    // PlayerPrefs keys
    private const string HIGH_SCORE_KEY = "HighScore";
    private const string TOTAL_GAMES_KEY = "TotalGames";
    private const string TOTAL_KILLS_KEY = "TotalKills";
    private const string BEST_STREAK_KEY = "BestStreak";

    public System.Action<int> OnScoreChanged;
    public System.Action<int> OnStreakChanged;
    public System.Action<int> OnWaveChanged;
    public System.Action<float> OnWaveTimerChanged;
    public System.Action<int> OnHighScoreChanged;

    public int CurrentScore => currentScore;
    public int CurrentStreak => currentStreak;
    public int CurrentWave => currentWave;
    public float CurrentTimeTilNextWave => currentTimeTilNextWave;
    public int HighScore => highScore;
    public bool IsPaused => isPaused;

    public static event System.Action OnGamePaused;
    public static event System.Action OnGameResumed;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += OnSceneLoaded;
            
            LoadPlayerData();
            
            SetCursorForCurrentScene();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.OnPlayerDead += HandlePlayerDeath;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM(AudioManager.BGM.Intro);
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.OnPlayerDead -= HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath()
    {
        if (isGameOver) return;
        
        isGameOver = true;
        
        CheckAndSaveHighScore();
        
        SaveGameStats();
        
        Time.timeScale = 0f;

        LoadGameOver();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetCursorForCurrentScene();
        
        if (scene.name == gameSceneName && PlayerController.Instance != null)
        {
            PlayerController.Instance.OnPlayerDead += HandlePlayerDeath;
        }
    }

    private void SetCursorForCurrentScene()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        
        switch (currentSceneName)
        {
            case var name when name == gameSceneName:
                SetCursor(gameSceneCursor);
                break;
                
            default:
                SetCursor(null);
                break;
        }
    }

    private void SetCursor(Texture2D cursorTexture)
    {
        if (cursorTexture != null)
        {
            Cursor.SetCursor(cursorTexture, cursorHotspot, CursorMode.Auto);
        }
        else
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }
    }

    public void ResetCursorToSceneDefault()
    {
        SetCursorForCurrentScene();
    }

    #region Score and Game State Management
    public void UpdateScore(int newScore)
    {
        currentScore = newScore;
        OnScoreChanged?.Invoke(currentScore);
    }

    public void AddToScore(int points)
    {
        currentScore += points;
        OnScoreChanged?.Invoke(currentScore);
        
        if (currentScore > highScore)
        {
            UpdateHighScore(currentScore);
        }
    }

    public void UpdateStreak(int newStreak)
    {
        currentStreak = newStreak;
        OnStreakChanged?.Invoke(currentStreak);
    }

    public void IncrementStreak()
    {
        currentStreak++;
        OnStreakChanged?.Invoke(currentStreak);
        
        int bestStreak = PlayerPrefs.GetInt(BEST_STREAK_KEY, 0);
        if (currentStreak > bestStreak)
        {
            PlayerPrefs.SetInt(BEST_STREAK_KEY, currentStreak);
        }
    }

    public void ResetStreak()
    {
        currentStreak = 0;
        OnStreakChanged?.Invoke(currentStreak);
    }

    public void UpdateWave(int newWave)
    {
        currentWave = newWave;
        OnWaveChanged?.Invoke(currentWave);
    }

    public void NextWave()
    {
        currentWave++;
        OnWaveChanged?.Invoke(currentWave);
    }

    public void UpdateWaveTimer(float timeRemaining)
    {
        currentTimeTilNextWave = timeRemaining;
        OnWaveTimerChanged?.Invoke(currentTimeTilNextWave);
    }

    public void TogglePause()
    {
        if (isGameOver) return; 
        
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused || isGameOver) return;
        
        isPaused = true;
        Time.timeScale = 0f; 

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        OnGamePaused?.Invoke();
        
        Debug.Log("Game Paused");
    }

    public void ResumeGame()
    {
        if (!isPaused) return;
        
        isPaused = false;
        Time.timeScale = 1f;
        
        ResetCursorToSceneDefault();
        
        OnGameResumed?.Invoke();
        
        Debug.Log("Game Resumed");
    }

    public void ResetGameState()
    {
        currentScore = 0;
        currentStreak = 0;
        currentWave = 1;
        currentTimeTilNextWave = 0f;
        comboActive = false;
        lastKillTime = 0f;
        isGameOver = false;
        isPaused = false; 
        
        Time.timeScale = 1f;
        
        OnScoreChanged?.Invoke(currentScore);
        OnStreakChanged?.Invoke(currentStreak);
        OnWaveChanged?.Invoke(currentWave);
        OnWaveTimerChanged?.Invoke(currentTimeTilNextWave);
    }
    #endregion

    #region PlayerPrefs and Data Management
    private void LoadPlayerData()
    {
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
        
        OnHighScoreChanged?.Invoke(highScore);
    }

    private void CheckAndSaveHighScore()
    {
        if (currentScore > highScore)
        {
            UpdateHighScore(currentScore);
        }
    }

    private void UpdateHighScore(int newHighScore)
    {
        highScore = newHighScore;
        PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
        PlayerPrefs.Save();
        
        OnHighScoreChanged?.Invoke(highScore);
    }

    public void SetHighScore(int score)
    {
        if (score > highScore)
        {
            UpdateHighScore(score);
        }
    }

    private void SaveGameStats()
    {
        int totalGames = PlayerPrefs.GetInt(TOTAL_GAMES_KEY, 0);
        PlayerPrefs.SetInt(TOTAL_GAMES_KEY, totalGames + 1);
        
        PlayerPrefs.Save();
        Debug.Log($"GameManager: Game stats saved. Total games: {totalGames + 1}");
    }

    public int GetTotalGamesPlayed() => PlayerPrefs.GetInt(TOTAL_GAMES_KEY, 0);
    public int GetTotalKills() => PlayerPrefs.GetInt(TOTAL_KILLS_KEY, 0);
    public int GetBestStreak() => PlayerPrefs.GetInt(BEST_STREAK_KEY, 0);

    public void ResetAllPlayerData()
    {
        PlayerPrefs.DeleteKey(HIGH_SCORE_KEY);
        PlayerPrefs.DeleteKey(TOTAL_GAMES_KEY);
        PlayerPrefs.DeleteKey(TOTAL_KILLS_KEY);
        PlayerPrefs.DeleteKey(BEST_STREAK_KEY);
        PlayerPrefs.Save();
        
        // Reset local values
        highScore = 0;
        OnHighScoreChanged?.Invoke(highScore);
        
        Debug.Log("GameManager: All player data reset");
    }
    #endregion

    #region Scene Management
    public void LoadMainMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void LoadGameScene()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM(AudioManager.BGM.InGame);
        }
        ResetGameState();
        SceneManager.LoadScene(gameSceneName);
    }

    public void LoadGameOver()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM(AudioManager.BGM.EndGame);
        }
        SceneManager.LoadScene(gameOverSceneName);
    }

    public void RestartGame()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM(AudioManager.BGM.InGame);
        }
        ResetGameState();
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        PlayerPrefs.Save();
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    #endregion
}