using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject guideModal; // Assign your Teacher Guide panel here in Inspector

    public void LoadModule(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ToggleGuide(bool isOpen)
    {
        if (guideModal != null)
            guideModal.SetActive(isOpen);
    }

    public void QuitApp()
    {
        Debug.Log("Quitting App...");
        Application.Quit();
    }
}