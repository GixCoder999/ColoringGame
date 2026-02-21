using UnityEngine;
using UnityEngine.UI;

public class BackButtonHandler : MonoBehaviour
{
    private Button backButton;
    
    void Start()
    {
        backButton = GetComponent<Button>();
        if (backButton != null)
        {
            backButton.onClick.AddListener(OnBackClicked);
        }
    }
    
    
    void OnBackClicked()
    {
        // 1. Get the save manager through ColoringPanelManager
        DrawingSaveManager saveManager = ColoringPanelManager.Instance.GetCurrentSaveManager();
        
        if (saveManager != null)
        {
            saveManager.SaveColors();
            Debug.Log("Saved(from BackButtonHandler): " + saveManager.drawingName);
        }
        else
        {
            Debug.LogWarning("No DrawingSaveManager found to save.");
        }
    }
    
    // Optional: Also save when app quits (for mobile)
    void OnApplicationQuit()
    {
        ColoringPanelManager.Instance.SaveCurrentDrawing();
    }
    
    // For mobile: when app goes to background
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus) // Going to background
        {
            ColoringPanelManager.Instance.SaveCurrentDrawing();
        }
    }
}