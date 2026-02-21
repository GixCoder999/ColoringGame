using UnityEngine;
using System.IO;

public class DrawingSaveManager : MonoBehaviour
{
    [Header("SAVE SETTINGS")]
    public string drawingName = "Cat"; // CHANGE THIS for each drawing!
    
    [Header("ASSIGN PARTS HERE")]
    public FillPart[] allParts; // DRAG ALL FillParts from this drawing here!
    
    void Start()
    {
        LoadColors();
    }
    
    // Call this to save (e.g., on back button)
    public void SaveColors()
    {
        string path = GetFilePath();
        Debug.Log("Saving to: " + path);//why not getting called? 
        
        using (StreamWriter writer = new StreamWriter(path))
        {
            foreach (FillPart part in allParts)
            {
                Color c = part.GetComponent<SpriteRenderer>().color;
                writer.WriteLine($"{c.r},{c.g},{c.b},{c.a}");
            }
        }
        Debug.Log("Saved: " + drawingName);
    }
    
    void LoadColors()
    {
        Debug.Log("Loading: " + drawingName);
        string path = GetFilePath();
        if (!File.Exists(path)) return;
        
        string[] lines = File.ReadAllLines(path);
        
        for (int i = 0; i < allParts.Length && i < lines.Length; i++)
        {
            string[] values = lines[i].Split(',');
            if (values.Length == 4)
            {
                Color color = new Color(
                    float.Parse(values[0]),
                    float.Parse(values[1]),
                    float.Parse(values[2]),
                    float.Parse(values[3])
                );
                allParts[i].GetComponent<SpriteRenderer>().color = color;
            }
        }
    }
    
    string GetFilePath()
    {
        string folder = Application.persistentDataPath + "/Drawings/";
        Directory.CreateDirectory(folder);
        Debug.Log("Save folder: " + folder);
        return folder + drawingName + ".txt";
    }
}