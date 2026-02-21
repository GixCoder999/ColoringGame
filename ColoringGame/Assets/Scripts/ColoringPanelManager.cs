using UnityEngine;
// REMOVE: using UnityEngine.UI;  // No longer needed for Image

public class ColoringPanelManager : MonoBehaviour
{
    public static ColoringPanelManager Instance;

    public Transform drawingParent;    
    public Color selectedColor = Color.red;
    public GameObject currentDrawing;

    private ColorButton currentSelectedButton;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // ✅ SAME - ColorButton selection logic
    public void SetSelectedColorButton(ColorButton newSelected)
    {
        if (currentSelectedButton != null && currentSelectedButton.border != null)
            currentSelectedButton.border.SetActive(false);

        currentSelectedButton = newSelected;
        if (currentSelectedButton.border != null)
            currentSelectedButton.border.SetActive(true);

        selectedColor = newSelected.color;
    }

    // ✅ SAME - Drawing loading
    public void LoadDrawing(GameObject drawingPrefab)
    {
        if (currentDrawing != null)
            Destroy(currentDrawing);

        currentDrawing = Instantiate(drawingPrefab, drawingParent);
        // Position/scale already set in prefab
    }

    // ✅ SAME - Color selection
    public void SelectColor(Color color)
    {
        selectedColor = color;
    }

    // ❌❌❌ CHANGE THIS METHOD! ❌❌❌
    // OLD: Works with UI Image
    // NEW: Works with SpriteRenderer
    public void ColorFillPart(SpriteRenderer fillPart)  // Changed parameter type!
    {
        fillPart.color = selectedColor;
    }
    
    // ✅ ADD NEW helper method for GameObject
    public void ColorGameObject(GameObject obj)
    {
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = selectedColor;
        }
    }

    // NEW METHOD: Save before exiting!
    public void SaveAndExit()
    {
        SaveCurrentDrawing();
        // Your code to go back/exit...
    }
    
    // NEW METHOD: Auto-save current drawing
    public void SaveCurrentDrawing()
    {
        if (currentDrawing != null)
        {
            DrawingSaveManager saveManager = currentDrawing.GetComponent<DrawingSaveManager>();
            if (saveManager != null)
            {
                saveManager.SaveColors();
                Debug.Log("Auto-saved before exit!");
            }
        }
    }

    public DrawingSaveManager GetCurrentSaveManager()
    {
        if (currentDrawing != null)
        {
            return currentDrawing.GetComponent<DrawingSaveManager>();
        }
        return null;
    }
}