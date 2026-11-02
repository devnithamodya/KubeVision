using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class QuizQuestion
{
    public string questionText;
    public string[] options;
    public int correctIndex; 
    public string feedbackText;
}

public class QuizManager : MonoBehaviour
{
    [Header("Module Settings")]
    public int currentModuleNumber = 1; // Change to 2, 3, 4, or 5 in the Inspector for other scenes

    [Header("UI References")]
    public TextMeshProUGUI questionDisplayText;
    public Button[] answerButtons; // Assign your 3 answer buttons here
    public TextMeshProUGUI[] answerButtonTexts; // Assign the TextMeshPro components inside the 3 buttons
    public TextMeshProUGUI feedbackDisplayText;
    
    [Header("Completion UI")]
    public GameObject activeQuizContainer; // The container holding the questions/buttons
    public GameObject completionPanel; // The "Quiz Complete!" screen
    public TextMeshProUGUI finalScoreText;

    private List<QuizQuestion> activeQuestions;
    private int currentQuestionIndex = 0;
    private int score = 0;

    void OnEnable()
    {
        // Auto-load the specific 4 questions for the current module
        activeQuestions = LoadModuleQuestions(currentModuleNumber);
        currentQuestionIndex = 0;
        score = 0;
        
        if (completionPanel != null) completionPanel.SetActive(false);
        if (activeQuizContainer != null) activeQuizContainer.SetActive(true);
        if (feedbackDisplayText != null) feedbackDisplayText.text = "";

        DisplayQuestion();
    }

    void DisplayQuestion()
    {
        if (currentQuestionIndex < activeQuestions.Count)
        {
            QuizQuestion q = activeQuestions[currentQuestionIndex];
            questionDisplayText.text = q.questionText;

            for (int i = 0; i < answerButtons.Length; i++)
            {
                if (i < q.options.Length)
                {
                    answerButtonTexts[i].text = q.options[i];
                    int indexToPass = i; // Local copy for the listener
                    answerButtons[i].onClick.RemoveAllListeners();
                    answerButtons[i].onClick.AddListener(() => OnAnswerSelected(indexToPass));
                    answerButtons[i].interactable = true; // Enable buttons for new question
                }
            }
            feedbackDisplayText.text = ""; // Clear old feedback
        }
        else
        {
            EndQuiz();
        }
    }

    public void OnAnswerSelected(int selectedIndex)
    {
        QuizQuestion q = activeQuestions[currentQuestionIndex];
        
        // Disable buttons so user can't double-click
        foreach (Button btn in answerButtons) { btn.interactable = false; }

        if (selectedIndex == q.correctIndex)
        {
            score += 10;
            feedbackDisplayText.text = "<color=#14B8A6>" + q.feedbackText + "</color>"; // Teal color for correct
        }
        else
        {
            feedbackDisplayText.text = "<color=#E11D48>Incorrect.</color> " + q.feedbackText; // Red color for incorrect
        }

        // Wait 3 seconds to let them read the feedback, then load next question
        Invoke("NextQuestion", 3.5f);
    }

    void NextQuestion()
    {
        currentQuestionIndex++;
        DisplayQuestion();
    }

    void EndQuiz()
    {
        if (activeQuizContainer != null) activeQuizContainer.SetActive(false);
        if (completionPanel != null) completionPanel.SetActive(true);
        
        if (finalScoreText != null) 
        {
            finalScoreText.text = "Your Score: " + score + "\nAll-Time High Score: " + score;
        }
    }

    // --- AUTOMATIC QUESTION BANK ROUTER ---
    public List<QuizQuestion> LoadModuleQuestions(int moduleNumber)
    {
        List<QuizQuestion> questions = new List<QuizQuestion>();

        switch (moduleNumber)
        {
            case 1:
                questions.Add(new QuizQuestion { questionText = "Which control plane component acts as the central gateway and serves the Kubernetes API?", options = new string[] { "kubelet", "kube-apiserver", "etcd" }, correctIndex = 1, feedbackText = "The kube-apiserver acts as the primary front end for the control plane." });
                questions.Add(new QuizQuestion { questionText = "What is the primary purpose of a YAML configuration file in Kubernetes?", options = new string[] { "To write the application's source code.", "To execute terminal commands sequentially.", "To declaratively define the desired state of resources." }, correctIndex = 2, feedbackText = "YAML files act as declarative manifests that tell Kubernetes exactly how your infrastructure should look." });
                questions.Add(new QuizQuestion { questionText = "Which agent runs on every worker node to communicate with the control plane and ensure containers are running?", options = new string[] { "kube-proxy", "kubelet", "kube-scheduler" }, correctIndex = 1, feedbackText = "The kubelet is the 'captain' of the worker node, keeping the containers healthy." });
                questions.Add(new QuizQuestion { questionText = "Which component acts as the highly-available key-value data store for all cluster configuration and state?", options = new string[] { "etcd", "Docker", "kube-controller-manager" }, correctIndex = 0, feedbackText = "etcd is the underlying database that stores every single piece of configuration and state data." });
                break;
            case 2:
                questions.Add(new QuizQuestion { questionText = "What is the smallest, most basic deployable computing object you can create in Kubernetes?", options = new string[] { "A Pod", "A Worker Node", "A Docker Container" }, correctIndex = 0, feedbackText = "While Pods contain containers, the Pod itself is the smallest unit Kubernetes can schedule." });
                questions.Add(new QuizQuestion { questionText = "Can a single Pod encapsulate multiple containers that share the same network and storage?", options = new string[] { "Yes, they can share resources.", "No, a Pod can only hold one container.", "Only on the control plane." }, correctIndex = 0, feedbackText = "Multi-container Pods are commonly used for tightly coupled processes." });
                questions.Add(new QuizQuestion { questionText = "What happens to the data inside a standard container's local file system if the container crashes?", options = new string[] { "It is permanently saved to the node.", "It is backed up automatically.", "It is lost because containers are ephemeral." }, correctIndex = 2, feedbackText = "Containers are temporary by design. When one crashes, it spins up with a blank file system." });
                questions.Add(new QuizQuestion { questionText = "In the context of Kubernetes scheduling, where does a Pod actually run?", options = new string[] { "Inside the API Server.", "On a Worker Node.", "Inside a YAML file." }, correctIndex = 1, feedbackText = "The scheduler assigns Pods to execute on available Worker Nodes." });
                break;
            case 3:
                questions.Add(new QuizQuestion { questionText = "Which Kubernetes resource ensures that a specified, identical number of pod replicas are running at any given time?", options = new string[] { "ConfigMap", "Service", "Deployment" }, correctIndex = 2, feedbackText = "Deployments automatically replace crashed Pods to match your desired replica count." });
                questions.Add(new QuizQuestion { questionText = "If a worker node crashes, how does the control plane respond to maintain the desired state?", options = new string[] { "It reboots the physical server.", "It assigns replacement Pods to healthy nodes.", "It pauses all cluster traffic." }, correctIndex = 1, feedbackText = "The control plane detects the loss and reschedules the missing Pods elsewhere." });
                questions.Add(new QuizQuestion { questionText = "What metric does the Horizontal Pod Autoscaler (HPA) most commonly monitor to determine if it needs to scale Pods?", options = new string[] { "Network latency", "CPU or Memory utilization", "Hard drive temperature" }, correctIndex = 1, feedbackText = "The HPA tracks compute resources to automatically spin up more Pods during traffic spikes." });
                questions.Add(new QuizQuestion { questionText = "In a Deployment YAML file, which specific field dictates the exact number of Pods that should be running?", options = new string[] { "replicas", "image", "ports" }, correctIndex = 0, feedbackText = "The replicas field defines the target scale for your application." });
                break;
            case 4:
                questions.Add(new QuizQuestion { questionText = "Which Kubernetes resource provides a single, stable IP address to access a dynamic, constantly changing set of Pods?", options = new string[] { "Service", "Volume", "Namespace" }, correctIndex = 0, feedbackText = "A Service provides a permanent, reliable network endpoint to route traffic." });
                questions.Add(new QuizQuestion { questionText = "How does a Service know exactly which specific Pods it should route incoming network traffic to?", options = new string[] { "By reading the Pod's MAC address.", "By matching Label Selectors.", "By routing randomly." }, correctIndex = 1, feedbackText = "Services use label selectors to automatically discover and route traffic to matching Pods." });
                questions.Add(new QuizQuestion { questionText = "What type of Service exposes your application to the external internet by provisioning a cloud provider's infrastructure?", options = new string[] { "ClusterIP", "NodePort", "LoadBalancer" }, correctIndex = 2, feedbackText = "A LoadBalancer service automatically requests a public IP and routing hardware from your cloud provider." });
                questions.Add(new QuizQuestion { questionText = "Which node-level network component maintains rules to allow communication to your Pods from inside or outside the cluster?", options = new string[] { "kube-proxy", "kube-scheduler", "etcd" }, correctIndex = 0, feedbackText = "kube-proxy runs on every worker node to handle local network routing and IP tables." });
                break;
            case 5:
                questions.Add(new QuizQuestion { questionText = "Which Kubernetes resource allows a developer's Pod to request a specific size and access mode for storage?", options = new string[] { "ConfigMap", "PersistentVolumeClaim (PVC)", "Deployment" }, correctIndex = 1, feedbackText = "PVCs are used to request storage capacity without needing to know the underlying hardware details." });
                questions.Add(new QuizQuestion { questionText = "What happens to a PersistentVolume (PV) and its database data when the Pod using it is intentionally deleted?", options = new string[] { "The data is permanently erased.", "The PV and data remain intact.", "The PV is transferred to a new cluster." }, correctIndex = 1, feedbackText = "PVs are decoupled from a Pod's lifecycle, ensuring database storage survives." });
                questions.Add(new QuizQuestion { questionText = "Why can't standard, default Pod volumes be used for long-term database storage?", options = new string[] { "They are tied to the Pod's lifecycle and are destroyed when the Pod is removed.", "They are too expensive.", "They cannot read or write data fast enough." }, correctIndex = 0, feedbackText = "Default Pod volumes are ephemeral. If the Pod crashes, the local volume is wiped out." });
                questions.Add(new QuizQuestion { questionText = "Which concept represents a physical piece of storage capacity in the cluster that has been provisioned by an administrator?", options = new string[] { "PersistentVolume (PV)", "Container", "Node" }, correctIndex = 0, feedbackText = "Cluster administrators provision PVs to provide the actual physical storage capacity." });
                break;
        }

        return questions;
    }
}