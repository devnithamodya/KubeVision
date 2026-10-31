using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceCluster : MonoBehaviour
{
    public GameObject clusterPrefab;
    private GameObject spawnedCluster;
    private ARRaycastManager raycastManager;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Start()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
                {
                    Pose hitPose = hits[0].pose;
                    if (spawnedCluster == null)
                    {
                        spawnedCluster = Instantiate(clusterPrefab, hitPose.position, hitPose.rotation);
                    }
                    else
                    {
                        spawnedCluster.transform.position = hitPose.position;
                    }
                }
            }
        }
    }
}