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
    public class ExPlaneOcclusion : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI message;
        [SerializeField] GameObject placementPrefab;
        [SerializeField] GameObject occlusionPlane;

        ARPlaneManager planeManager;
        ARRaycastManager raycastManager;
        PlayerInput playerInput;
        bool isReady;

        void ShowMessage(string text) { message.text = $"{text}\r\n"; }
        void AddMessage(string text) { message.text += $"{text}\r\n"; }

        void Awake()
        {
            if (message == null) { Application.Quit(); }

            planeManager = GetComponent<ARPlaneManager>();
            playerInput = GetComponent<PlayerInput>();
            raycastManager = GetComponent<ARRaycastManager>();

            if (placementPrefab == null
                || occlusionPlane == null
                || planeManager == null || planeManager.planePrefab == null
                || raycastManager == null
                || playerInput == null || playerInput.actions == null)
            {
                isReady = false;
                ShowMessage("Error: Missing or unassigned SerializeField components.");
            }
            else
            {
                isReady = true;
                ShowMessage("Scan the floor with your camera. The plane will be detected shortly.\n>>> Tap on the plane to place a chair.");
            }
        }

        GameObject instantiatedObject = null;

        void OnTouch(InputValue touchInfo)
        {
            if (!isReady || instantiatedObject != null) { return; }

            var touchPosition = touchInfo.Get<Vector2>();
            var hits = new List<ARRaycastHit>();
            if (raycastManager.Raycast(touchPosition, hits, TrackableType.PlaneWithinPolygon))
            {
                var hitPose = hits[0].pose;
                instantiatedObject = Instantiate(placementPrefab, hitPose.position, hitPose.rotation);

                foreach (var plane in planeManager.trackables)
                {
                    plane.gameObject.SetActive(false);
                }

                planeManager.planePrefab = occlusionPlane;
                ShowMessage("Plane Occlusion Activated");
                AddMessage("The plane in front of the virtual object has been detected.\n>>> Please confirm that the occlusion effect is working properly.");
            }
        }
    }
}