using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class ARObjectSpawner : MonoBehaviour
{
    public GameObject objectToSpawn;
    public float heightOffset = 0.0f;

    [SerializeField] private ARRaycastManager raycastManager;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Update()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        // Skip if touch is over UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            return;

        if (touch.phase == TouchPhase.Began)
        {
            if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = hits[0].pose;
                Vector3 spawnPosition = hitPose.position + Vector3.up * heightOffset;
                Instantiate(objectToSpawn, spawnPosition, hitPose.rotation);
            }
        }
    }
}
