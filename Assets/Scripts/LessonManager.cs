using UnityEngine;
using TMPro;

public class LessonManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI codeText;

    [Header("3D Cluster Objects")]
    public GameObject extraDronesContainer; // Assign extra drones container if created
    public GameObject crashWarning;        // Assign Crash_Warning model

    private int currentStep = 1;

    void Start()
    {
        UpdateSceneState();
    }

    public void NextStep()
    {
        currentStep++;
        if (currentStep > 5) currentStep = 1; // Cycle back to Scene 1

        UpdateSceneState();
    }

    private void UpdateSceneState()
    {
        switch (currentStep)
        {
            case 1: // Scene 1: Deployment Definition
                codeText.text = "apiVersion: apps/v1\nkind: Deployment\nmetadata:\n  name: web-app\nspec:\n  <color=yellow>replicas: 1</color>";
                if (extraDronesContainer != null) extraDronesContainer.SetActive(false);
                if (crashWarning != null) crashWarning.SetActive(false);
                break;

            case 2: // Scene 2: Control Plane Active
                codeText.text = "spec:\n  selector:\n    matchLabels:\n      app: web-app\n  # <color=cyan>Control plane monitoring node health</color>";
                break;

            case 3: // Scene 3: Auto-Scaling Triggered
                codeText.text = "apiVersion: apps/v1\nkind: Deployment\nspec:\n  <color=yellow>replicas: 3</color> # Auto-scaling active!";
                if (extraDronesContainer != null) extraDronesContainer.SetActive(true);
                break;

            case 4: // Scene 4: Load Balancer Service
                codeText.text = "kind: Service\nspec:\n  type: LoadBalancer\n  # <color=cyan>Distributing web traffic</color>";
                break;

            case 5: // Scene 5: Node Crash & Recovery
                codeText.text = "status:\n  conditions:\n  - type: NodeReady\n    <color=red>status: False</color> # Self-healing...";
                if (crashWarning != null) crashWarning.SetActive(true);
                break;
        }
    }
}