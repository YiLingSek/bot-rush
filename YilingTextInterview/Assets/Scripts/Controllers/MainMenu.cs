using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [Header("How to Play")]
    [SerializeField] GameObject howToPlayPanel;

    public void ShowHowToPlayPanel()
    {
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Click);
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(true);
    }

    public void CloseHowToPlayPanel()
    {
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Click);
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);
    }

    // Add methods for main menu buttons
    public void StartGame()
    {
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Click);
        if (GameManager.Instance != null)
            GameManager.Instance.LoadGameScene();
    }

    public void QuitGame()
    {
        AudioManager.Instance.PlaySFX(AudioManager.SFX.Click);
        if (GameManager.Instance != null)
            GameManager.Instance.QuitGame();
    }
}
