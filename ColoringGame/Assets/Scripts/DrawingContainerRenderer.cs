using UnityEngine;

public class DrawingContainerRenderer : MonoBehaviour
{
    public GameObject MainMenuPanel;
    public GameObject DrawingSelectionPanel;
    public GameObject ColoringPanel; // now this is declared

    public void OnDrawingSelected(DrawingData drawingData)
    {
        MainMenuPanel.SetActive(false);
        DrawingSelectionPanel.SetActive(false);
        ColoringPanel.SetActive(true);

        ColoringPanelManager.Instance.LoadDrawing(drawingData.drawingPrefab);
    }    
}
