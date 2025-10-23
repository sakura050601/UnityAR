#pragma warning disable 0649
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;
using TMPro;

namespace UnityAR
{
    [RequireComponent(typeof(ARPlaneManager))]
    [RequireComponent(typeof(ARRaycastManager))]
    [RequireComponent(typeof(PlayerInput))]
    public class ExPlaneDetection : MonoBehaviour
    {
        [SerializeField]  private TextMeshProUGUI message;   // Bind to Text (TMP)
        [SerializeField] GameObject placementPrefab;

        ARPlaneManager planeManager;
        ARRaycastManager raycastManager;
        PlayerInput playerInput;

        GameObject instantiatedObject = null;
        bool isReady;

        void ShowMessage(string text) => message.text = $"{text}\r\n";
        void AddMessage(string text) => message.text += $"{text}\r\n";

        void Awake()
        {
            if (message == null)
            {
                Application.Quit();
                return;
            }

            planeManager = GetComponent<ARPlaneManager>();
            playerInput = GetComponent<PlayerInput>();
            raycastManager = GetComponent<ARRaycastManager>();

            if (placementPrefab == null
                || planeManager == null || planeManager.planePrefab == null
                || raycastManager == null
                || playerInput == null || playerInput.actions == null)
            {
                isReady = false;
                ShowMessage("Error: Missing SerializedField or component setup.");
            }
            else
            {
                isReady = true;
                ShowMessage("Plane Detection Initialized");
                AddMessage("Please scan the floor. Detected planes will appear shortly.");
                AddMessage(">>> Tap on a plane to place a chair.");
            }
        }

        // --- Touch-based object placement ---
        void OnTouch(InputValue touchInfo)
        {
            if (!isReady) return;

            var touchPosition = touchInfo.Get<Vector2>();
            var hits = new List<ARRaycastHit>();

            if (raycastManager.Raycast(touchPosition, hits, TrackableType.PlaneWithinPolygon))
            {
                var hitPose = hits[0].pose;

                if (instantiatedObject == null)
                {
                    instantiatedObject = Instantiate(placementPrefab, hitPose.position, hitPose.rotation);
                }
                else
                {
                    instantiatedObject.transform.position = hitPose.position;
                }
            }
        }
    }
}