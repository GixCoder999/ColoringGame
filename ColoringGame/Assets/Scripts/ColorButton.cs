using UnityEngine;

public class ColorButton : MonoBehaviour
{
    public Color color;          // set in inspector
    public GameObject border;    // child border object

    public void SelectColor()
    {
        // Tell manager this button was clicked
        ColoringPanelManager.Instance.SetSelectedColorButton(this);
    }
}
