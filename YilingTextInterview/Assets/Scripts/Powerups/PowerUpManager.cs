using System.Collections.Generic;
using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    [Header("UI Setup")]
    public PowerUpIconUI iconPrefab;
    public Transform iconParent; // Parent container (like a HorizontalLayoutGroup)
    public int maxSlots = 6;
    
    [Header("Layout Settings")]
    public float slotSpacing = 10f;
    
    private List<PowerUpIconUI> powerUpSlots = new List<PowerUpIconUI>();
    private List<ActivePowerUp> activePowerUps = new List<ActivePowerUp>();
    private List<PowerUpsSO> permanentAbilities = new List<PowerUpsSO>();
    
    private struct ActivePowerUp
    {
        public PowerUpsSO data;
        public float remainingTime;
        public int slotIndex;
    }
    private bool isInitialized = false;
    void Start()
    {
        if (isInitialized) return; 
    
        isInitialized = true;
        // Validate setup
        if (iconPrefab == null)
        {
            Debug.LogError("PowerUpManager: iconPrefab is not assigned!");
            return;
        }
        
        Debug.Log($"PowerUpManager: Initializing with {maxSlots} slots");
        InitializeSlots();
    }
    
    private void InitializeSlots()
    {
        foreach (Transform child in iconParent)
        {
            if (Application.isPlaying)
                Destroy(child.gameObject);
            else
                DestroyImmediate(child.gameObject);
        }
        powerUpSlots.Clear();
        
        // Create new slots
        for (int i = 0; i < maxSlots; i++)
        {
            GameObject slotObj = Instantiate(iconPrefab.gameObject, iconParent);
            PowerUpIconUI slot = slotObj.GetComponent<PowerUpIconUI>();
            
            if (slot == null)
            {
                Debug.LogError($"PowerUpManager: Prefab doesn't have PowerUpIconUI component!");
                Destroy(slotObj);
                continue;
            }
            
            // Initially hide the slot
            if (slot.iconContainer != null)
            {
                slot.iconContainer.SetActive(false);
            }
            else
            {
                // If iconContainer is null, assume the whole GameObject is the container
                slotObj.SetActive(false);
            }
            
            powerUpSlots.Add(slot);
            Debug.Log($"PowerUpManager: Created slot {i}");
        }
        
        Debug.Log($"PowerUpManager: Successfully created {powerUpSlots.Count} slots");
    }

    public void AddPowerUp(PowerUpsSO powerUpData)
    {
        Debug.Log($"PowerUpManager: AddPowerUp called with {(powerUpData != null ? powerUpData.powerUpName : "NULL")}");
        
        if (powerUpData == null)
        {
            Debug.LogError("PowerUpManager: powerUpData is null!");
            return;
        }

        // Check if this power-up is already active
        int existingIndex = FindActivePowerUpIndex(powerUpData);
        if (existingIndex != -1)
        {
            // Renew the existing power-up
            ActivePowerUp existingPowerUp = activePowerUps[existingIndex];
            existingPowerUp.remainingTime = powerUpData.duration; // Reset to full duration
            activePowerUps[existingIndex] = existingPowerUp;
            
            // Update the UI to show renewed duration
            powerUpSlots[existingPowerUp.slotIndex].SetPowerUp(powerUpData, powerUpData.duration);
            
            Debug.Log($"PowerUpManager: Renewed {powerUpData.powerUpName} duration in slot {existingPowerUp.slotIndex}");
            return;
        }

        // Find available slot for new power-up
        int slotIndex = FindAvailableSlot();
        Debug.Log($"PowerUpManager: Found slot index: {slotIndex}");
        
        if (slotIndex == -1) 
        {
            Debug.LogWarning("PowerUpManager: No available slots for power-up!");
            return;
        }

        ActivePowerUp newPowerUp = new ActivePowerUp
        {
            data = powerUpData,
            remainingTime = powerUpData.duration,
            slotIndex = slotIndex
        };

        activePowerUps.Add(newPowerUp);
        powerUpSlots[slotIndex].SetPowerUp(powerUpData, powerUpData.duration);
        
        Debug.Log($"PowerUpManager: Successfully added {powerUpData.powerUpName} to slot {slotIndex}");
    }

    private int FindActivePowerUpIndex(PowerUpsSO powerUpData)
    {
        for (int i = 0; i < activePowerUps.Count; i++)
        {
            if (activePowerUps[i].data == powerUpData)
            {
                return i;
            }
        }
        return -1;
    }

    public bool HasActivePowerUp(PowerUpsSO powerUpData)
    {
        return FindActivePowerUpIndex(powerUpData) != -1;
    }

    public bool HasPermanentAbility(PowerUpsSO abilityData)
    {
        return permanentAbilities.Contains(abilityData);
    }

    // Method to check if any version of a power-up is active (temporary or permanent)
    public bool HasAnyVersionOfPowerUp(PowerUpsSO powerUpData)
    {
        return HasActivePowerUp(powerUpData) || HasPermanentAbility(powerUpData);
    }

    private int FindAvailableSlot()
    {
        Debug.Log("PowerUpManager: Looking for available slot...");
        
        for (int i = 0; i < powerUpSlots.Count; i++)
        {
            if (powerUpSlots[i] == null)
            {
                Debug.LogWarning($"PowerUpManager: Slot {i} is null, skipping");
                continue;
            }
            
            bool isActive;
            if (powerUpSlots[i].iconContainer != null)
            {
                isActive = powerUpSlots[i].iconContainer.activeInHierarchy;
            }
            else
            {
                isActive = powerUpSlots[i].gameObject.activeInHierarchy;
            }
            
            Debug.Log($"PowerUpManager: Slot {i} active state: {isActive}");
            
            if (!isActive)
            {
                Debug.Log($"PowerUpManager: Found available slot: {i}");
                return i;
            }
        }
        
        Debug.LogWarning("PowerUpManager: No available slots found!");
        return -1;
    }

    public void AddPermanentAbility(PowerUpsSO abilityData)
    {
        for (int i = 0; i < permanentAbilities.Count; i++)
        {
            Debug.Log($"Existing {i}: {permanentAbilities[i].powerUpName} (ID: {permanentAbilities[i].GetInstanceID()})");
        }
        if (abilityData == null)
        {
            Debug.LogError("PowerUpManager: abilityData is null!");
            return;
        }

        if (HasPermanentAbilityByName(abilityData.powerUpName))
        {
            Debug.LogWarning($"PowerUpManager: {abilityData.powerUpName} is already a permanent ability!");
            return;
        }

        // Check if this ability is already added
        if (permanentAbilities.Contains(abilityData))
        {
            Debug.LogWarning($"PowerUpManager: {abilityData.powerUpName} is already a permanent ability!");
            return;
        }

        // Find available slot
        int slotIndex = FindAvailableSlot();
        if (slotIndex == -1) 
        {
            Debug.LogWarning("PowerUpManager: No available slots for permanent ability!");
            return;
        }

        // Add to permanent abilities list
        permanentAbilities.Add(abilityData);

        // Show the icon without starting cooldown
        powerUpSlots[slotIndex].SetPowerUpPermanent(abilityData);
        
        Debug.Log($"PowerUpManager: Successfully added permanent ability {abilityData.powerUpName} to slot {slotIndex}");
    }
    
    private bool HasPermanentAbilityByName(string abilityName)
    {
        foreach (var ability in permanentAbilities)
        {
            if (ability.powerUpName == abilityName)
            {
                return true;
            }
        }
        return false;
    }

    public void StartAbilityCooldown(PowerUpsSO abilityData, float cooldownTime)
    {
        Debug.Log($"PowerUpManager: StartAbilityCooldown called for {(abilityData != null ? abilityData.powerUpName : "NULL")} with cooldown {cooldownTime}");

        if (abilityData == null)
        {
            Debug.LogError("PowerUpManager: abilityData is null in StartAbilityCooldown!");
            return;
        }

        // Find the slot with this ability
        bool foundSlot = false;
        for (int i = 0; i < powerUpSlots.Count; i++)
        {
            if (powerUpSlots[i] != null && powerUpSlots[i].IsShowingAbility(abilityData))
            {
                Debug.Log($"PowerUpManager: Found ability in slot {i}, starting cooldown");
                powerUpSlots[i].StartCooldownDisplay(cooldownTime);
                foundSlot = true;
                break;
            }
        }

        if (!foundSlot)
        {
            Debug.LogWarning($"PowerUpManager: Could not find slot with ability {abilityData.powerUpName}");

            // Debug: List all active abilities
            Debug.Log("PowerUpManager: Currently active abilities:");
            for (int i = 0; i < powerUpSlots.Count; i++)
            {
                if (powerUpSlots[i] != null)
                {
                    bool isVisible = powerUpSlots[i].iconContainer != null ?
                        powerUpSlots[i].iconContainer.activeInHierarchy :
                        powerUpSlots[i].gameObject.activeInHierarchy;
                    Debug.Log($"  Slot {i}: {(isVisible ? "Active" : "Inactive")}");
                }
            }
        }
    }

    public void RemovePowerUp(PowerUpsSO powerUpData)
    {
        // Remove from active power-ups
        for (int i = activePowerUps.Count - 1; i >= 0; i--)
        {
            if (activePowerUps[i].data == powerUpData)
            {
                int slotIndex = activePowerUps[i].slotIndex;
                powerUpSlots[slotIndex].HideIcon();
                activePowerUps.RemoveAt(i);
                Debug.Log($"PowerUpManager: Removed {powerUpData.powerUpName} from slot {slotIndex}");
                break;
            }
        }
    }

    private void Update()
    {
        // Handle temporary power-ups countdown
        for (int i = activePowerUps.Count - 1; i >= 0; i--)
        {
            ActivePowerUp powerUp = activePowerUps[i];
            powerUp.remainingTime -= Time.deltaTime;

            if (powerUp.remainingTime <= 0)
            {
                // Power-up expired
                powerUpSlots[powerUp.slotIndex].HideIcon();
                activePowerUps.RemoveAt(i);
                Debug.Log($"PowerUpManager: {powerUp.data.powerUpName} expired");
            }
            else
            {
                activePowerUps[i] = powerUp;
            }
        }
    }
    
    // Utility method to get all active power-ups
    public List<PowerUpsSO> GetActivePowerUps()
    {
        List<PowerUpsSO> active = new List<PowerUpsSO>();
        foreach (var powerUp in activePowerUps)
        {
            active.Add(powerUp.data);
        }
        foreach (var permanent in permanentAbilities)
        {
            active.Add(permanent);
        }
        return active;
    }
    
    // Method to clear all power-ups (useful for game restart)
    public void ClearAllPowerUps()
    {
        activePowerUps.Clear();
        permanentAbilities.Clear();
        
        foreach (var slot in powerUpSlots)
        {
            if (slot != null)
            {
                slot.HideIcon();
            }
        }
    }
}