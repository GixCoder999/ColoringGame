using UnityEngine;
// REMOVE: using UnityEngine.UI;           // No longer using Image
// REMOVE: using UnityEngine.EventSystems; // No longer using IPointerClickHandler

public class FillPart : MonoBehaviour  // Remove: , IPointerClickHandler
{
    private SpriteRenderer spriteRenderer;  // Changed from Image
    
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();  // Changed from GetComponent<Image>()
    }
    
    // OPTION 1: Simple mouse click (for PC testing)
    void OnMouseDown()
    {
        ColoringPanelManager.Instance.ColorFillPart(spriteRenderer);
    }
    
    // OPTION 2: Better touch/mouse handling
    void Update()
    {
        // Handle mouse (for testing)
        if (Input.GetMouseButtonDown(0))
        {
            CheckClick(Input.mousePosition);
        }
        
        // Handle touch (for mobile)
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            CheckClick(Input.GetTouch(0).position);
        }
    }
    
    void CheckClick(Vector2 screenPosition)
    {
        // Convert screen position to world position
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        
        // Check if this collider was clicked
        Collider2D hit = Physics2D.OverlapPoint(worldPosition);
        
        if (hit != null && hit.gameObject == gameObject)
        {
            ColoringPanelManager.Instance.ColorFillPart(spriteRenderer);
        }
    }
}