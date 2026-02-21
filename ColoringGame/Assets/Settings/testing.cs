using UnityEngine;
using UnityEngine.UI;

public class Test : MonoBehaviour
{
    void Start()
    {
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClick);
            Debug.Log("Button listener added");
        }
        else
        {
            Debug.LogError("No Button component found!");
        }
    }
    
    void OnButtonClick()
    {
        Debug.Log("Button clicked!");
    }
}