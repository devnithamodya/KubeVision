using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARRaycastManager))]
public class ClusterPlacer : MonoBehaviour
{
    public GameObject content;          // ClusterWorld
    public GameObject ring;             // PlacementRing
    public ARPlaneManager planeManager;

    public bool IsPlaced { get; private set; }

    ARRaycastManager rm;
    static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        rm = GetComponent<ARRaycastManager>();
        content.SetActive(false);
        ring.SetActive(false);
    }

    void Start()
    {
        // Lets you test in the editor without AR.
        if (Application.isEditor) Place(new Pose(new Vector3(0, -0.3f, 1.2f), Quaternion.identity));
    }

    void Update()
    {
        if (IsPlaced) return;

        // Aim slightly above screen centre, because UI will cover the lower half later.
        var aim = new Vector2(Screen.width / 2f, Screen.height * 0.6f);
        bool hit = rm.Raycast(aim, hits, TrackableType.PlaneWithinPolygon);

        ring.SetActive(hit);
        if (!hit) return;

        ring.transform.SetPositionAndRotation(hits[0].pose.position, hits[0].pose.rotation);

        if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Began)
            Place(hits[0].pose);
    }

    void Place(Pose pose)
    {
        // +180 so the control plane ends up at the back, farthest from you.
        float yaw = Camera.main.transform.eulerAngles.y + 180f;
        content.transform.SetPositionAndRotation(pose.position, Quaternion.Euler(0, yaw, 0));
        content.SetActive(true);
        ring.SetActive(false);

        planeManager.SetTrackablesActive(false);   // hide the detected-plane mesh
        planeManager.enabled = false;              // stop detecting new planes
        IsPlaced = true;
    }
}