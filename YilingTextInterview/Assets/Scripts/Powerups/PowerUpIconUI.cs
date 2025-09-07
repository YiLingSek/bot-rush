using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PowerUpIconUI : MonoBehaviour
{
    [Header("UI References")]
    public Image iconImage;
    public Image cooldownFillImage;
    public TextMeshProUGUI cooldownText;
    public GameObject iconContainer;

    [Header("Animation")]
    public float pulseScale = 1.1f;
    public float pulseDuration = 0.2f;

    private PowerUpsSO currentPowerUp;
    private Coroutine cooldownCoroutine;

    public void SetPowerUp(PowerUpsSO PowerUpsSO, float remainingTime)
    {
        currentPowerUp = PowerUpsSO;

        if (iconImage)
        {
            iconImage.sprite = PowerUpsSO.iconSprite;
            iconImage.color = PowerUpsSO.iconTint;
        }

        ShowIcon();

        if (remainingTime > 0)
        {
            StartCooldownDisplay(remainingTime);
        }

        // Pulse animation when activated
        StartCoroutine(PulseAnimation());
    }

    public void StartCooldownDisplay(float duration)
    {
        if (cooldownCoroutine != null)
            StopCoroutine(cooldownCoroutine);

        cooldownCoroutine = StartCoroutine(CooldownAnimation(duration));
    }

    private IEnumerator CooldownAnimation(float duration)
    {
        float timeRemaining = duration;

        while (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            float fillAmount = timeRemaining / duration;

            if (cooldownFillImage)
                cooldownFillImage.fillAmount = fillAmount;

            if (cooldownText)
                cooldownText.text = Mathf.Ceil(timeRemaining).ToString();

            yield return null;
        }

        HideIcon();
    }

    private IEnumerator PulseAnimation()
    {
        Vector3 originalScale = transform.localScale;
        Vector3 targetScale = originalScale * pulseScale;

        // Scale up
        float elapsed = 0f;
        while (elapsed < pulseDuration / 2)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (pulseDuration / 2);
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }

        // Scale down
        elapsed = 0f;
        while (elapsed < pulseDuration / 2)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (pulseDuration / 2);
            transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            yield return null;
        }

        transform.localScale = originalScale;
    }

    private void ShowIcon()
    {
        if (iconContainer)
            iconContainer.SetActive(true);
    }

    public void SetPowerUpPermanent(PowerUpsSO PowerUpsSO)
    {
        currentPowerUp = PowerUpsSO;
        
        if (iconImage)
        {
            iconImage.sprite = PowerUpsSO.iconSprite;
            iconImage.color = PowerUpsSO.iconTint;
        }

        ShowIcon();
        
        // No cooldown animation on start - ability is ready to use
        if (cooldownFillImage)
            cooldownFillImage.fillAmount = 0f;
            
        if (cooldownText)
            cooldownText.text = "";

        // Pulse animation when first added
        StartCoroutine(PulseAnimation());
    }

    public bool IsShowingAbility(PowerUpsSO abilityData)
    {
        return currentPowerUp == abilityData && iconContainer.activeInHierarchy;
    }

    // Override the HideIcon method to prevent permanent abilities from hiding
    public void HideIcon()
    {
        // Check if this is a permanent ability before hiding
        if (currentPowerUp != null && IsPermanentAbility())
        {
            // Just reset cooldown display but keep icon visible
            if (cooldownFillImage)
                cooldownFillImage.fillAmount = 0f;
                
            if (cooldownText)
                cooldownText.text = "";
        }
        else
        {
            // Hide normally for temporary power-ups
            if (iconContainer)
                iconContainer.SetActive(false);
                
            if (cooldownFillImage)
                cooldownFillImage.fillAmount = 0f;
                
            if (cooldownText)
                cooldownText.text = "";
        }
    }

    private bool IsPermanentAbility()
    {
        // Simple check - you can expand this logic as needed
        return currentPowerUp != null && currentPowerUp.powerUpName.Contains("Dash");
    }
}
