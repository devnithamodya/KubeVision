using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Required for loading the Main Menu scene

public class LessonManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI stepTitleText;
    public TextMeshProUGUI progressCounterText;
    public TextMeshProUGUI codeSnippetText;
    public TextMeshProUGUI subtitleText; // Assign your Subtitle Text UI element here
    public GameObject quizPanel;
    public GameObject bottomDashboard; // Drag your BottomDashboard object here

    [Header("Animation & State")]
    public Animator clusterAnimator;

    [Header("Audio Narration & Subtitles")]
    public AudioSource audioSource;
    [TextArea(2, 3)]
    public string[] stepSubtitles = new string[5]; // Fill in Inspector for steps 1-5
    public AudioClip[] stepAudioClips = new AudioClip[5]; // Drag voiceover clips here

    private int currentStep = 1;
    private int totalSteps = 5;

    void Start()
    {
        // Ensure quiz is hidden at start and initial step is loaded
        if (quizPanel != null) quizPanel.SetActive(false);
        if (bottomDashboard != null) bottomDashboard.SetActive(true);
        UpdateSceneState();
    }

    public void OnNextStepClicked()
    {
        currentStep++;
        
        if (currentStep > totalSteps)
    {
        Debug.Log("Final step reached! Hiding dashboard and showing quiz.");
        if (quizPanel != null) quizPanel.SetActive(true);
        if (bottomDashboard != null) bottomDashboard.SetActive(false);
        if (audioSource != null) audioSource.Stop();
        return;
    }

        UpdateSceneState();
    }

    // Call this method from your "Return to Main Menu" button OnClick event
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu"); 
    }

    void UpdateSceneState()
    {
        // Update progress counter text
        if (progressCounterText != null)
        {
            progressCounterText.text = "Step " + currentStep + " of " + totalSteps;
        }

        // Play matching subtitle and audio for the current step (array index is currentStep - 1)
        int index = currentStep - 1;

        if (subtitleText != null && index < stepSubtitles.Length)
        {
            subtitleText.text = stepSubtitles[index];
        }

        if (audioSource != null && index < stepAudioClips.Length && stepAudioClips[index] != null)
        {
            audioSource.Stop();
            audioSource.clip = stepAudioClips[index];
            audioSource.Play();
        }

        // State machine switch cases handling UI, text, and animations
        switch (currentStep)
        {
            case 1:
                if (stepTitleText != null) stepTitleText.text = "1. Cluster Initialization & YAML Config";
                if (codeSnippetText != null) codeSnippetText.text = "apiVersion: apps/v1\nkind: Deployment\nmetadata:\n  name: web-app";
                break;

            case 2:
                if (stepTitleText != null) stepTitleText.text = "2. Pod Scheduling & Worker Nodes";
                if (codeSnippetText != null) codeSnippetText.text = "spec:\n  replicas: 3\n  selector:\n    matchLabels:\n      app: web";
                if (clusterAnimator != null) clusterAnimator.SetTrigger("DeployPods");
                break;

            case 3: // Auto-scaling active state
                if (stepTitleText != null) stepTitleText.text = "3. Horizontal Pod Auto-scaler (HPA)";
                if (codeSnippetText != null) codeSnippetText.text = "status:\n  conditions:\n  - type: NodeReady\n    status: True # Auto-scaling active";
                if (clusterAnimator != null) clusterAnimator.SetTrigger("ScaleUp");
                break;

            case 4:
                if (stepTitleText != null) stepTitleText.text = "4. Service Mesh & Load Balancing";
                if (codeSnippetText != null) codeSnippetText.text = "kind: Service\nspec:\n  type: LoadBalancer\n  ports: - port: 80";
                if (clusterAnimator != null) clusterAnimator.SetTrigger("BalanceLoad");
                break;

            case 5:
                if (stepTitleText != null) stepTitleText.text = "5. Self-Healing & Fault Recovery";
                if (codeSnippetText != null) codeSnippetText.text = "events:\n  - Warning: Unhealthy pod restarted\n  - Normal: New pod running";
                if (clusterAnimator != null) clusterAnimator.SetTrigger("SelfHeal");
                break;
        }
    }
}