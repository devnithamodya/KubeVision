using UnityEngine;
using TMPro;

public class TapInteraction : MonoBehaviour
{
    public string componentName = "Kubernetes Node";
    [TextArea]
    public string componentDescription = "Manages container execution and node health.";
    
    public TextMeshProUGUI infoDisplayBox; // Drag your UI Text box here

    void OnMouseDown()
    {
        // When clicked or tapped on mobile, display info
        if (infoDisplayBox != null)
        {
            infoDisplayBox.text = $"<b>{componentName}</b>\n{componentDescription}";
        }
        Debug.Log($"Tapped on: {componentName}");
    }
}