using UnityEngine;

public class TestClick : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Test script loaded!");
    }
    
    public void OnButtonClick()
    {
        Debug.Log("🎉 BUTTON CLICKED SUCCESSFULLY!");
        // Make button jump for visual feedback
        transform.localScale = Vector3.one * 1.2f;
        Invoke("ResetSize", 0.2f);
    }
    
    void ResetSize()
    {
        transform.localScale = Vector3.one;
    }
}