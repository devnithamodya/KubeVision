using UnityEngine;
using TMPro;

public class ModelTapper : MonoBehaviour
{
    [Header("Model Details")]
    public string objectName;
    public TextMeshProUGUI floatingLabel; // Drag your StatusLabel UI Text here

    void OnMouseDown()
    {
        if (floatingLabel != null)
        {
            floatingLabel.text = "Status: " + objectName + " Active";
        }
    }
}