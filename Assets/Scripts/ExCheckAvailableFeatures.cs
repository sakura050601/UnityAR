#pragma warning disable 0649
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Unity.Collections;

namespace UnityAR
{
    /// <summary>
    /// Unity 6 / AR Foundation 5.x
    /// - Checks availability, installs if needed, starts ARSession
    /// - Reports supported features (planes, raycast, face tracking, eye tracking)
    /// </summary>
    public class ExCheckAvailableFeatures : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TMP_Text message;

        [Header("AR")]
        [SerializeField] private ARSession session;

        private bool isReady;

        // Feature flags
        private bool planeDetectionSupported = false;
        private bool raycastSupported = false;
        private bool faceTrackingSupported = false;
        private bool eyeTrackingSupported = false;
        private bool faceTrackingWithWorldFacingCameraSupported = false; // heuristic
        private bool faceTrackingWithUserFacingCameraSupported = false; // heuristic

        #region UI Helpers
        private void ShowMessage(string text)
        {
            if (message) message.text = $"{text}\n";
            Debug.Log(text);
        }

        private void AddMessage(string text)
        {
            if (message) message.text += $"{text}\n";
            Debug.Log(text);
        }
        #endregion

        private void Awake()
        {
            if (!message)
                Debug.LogWarning("[ExCheckAvailableFeatures] TMP_Text not assigned; messages will only appear in Console.");

            // Try to auto-find ARSession if not wired in Inspector
            if (!session && !TryGetComponent(out session))
                session = FindAnyObjectByType<ARSession>(FindObjectsInactive.Include);

            if (!session)
            {
                isReady = false;
                ShowMessage("Error: ARSession not found. Please add an ARSession to the scene.");
            }
            else
            {
                isReady = true;
                ShowMessage("Init: ARSession detected. Checking device availability…");
            }
        }
        void Start()
        {
            if (!isReady) { return; }

            CheckAvailableFeatures();
            ShowMessage("Checking feature support...");
            AddMessage($"Plane detection: {planeDetectionSupported}");
            AddMessage($"Raycast: {raycastSupported}");
            AddMessage($"Face tracking: {faceTrackingSupported}");
            AddMessage($"Eye tracking: {eyeTrackingSupported}");
            AddMessage($"Face tracking +WorldFacing: {faceTrackingWithWorldFacingCameraSupported}");
            AddMessage($"Face tracking +UserFacing: {faceTrackingWithUserFacingCameraSupported}");
        }

        void CheckAvailableFeatures()
        {
            var planeDescriptors = new List<XRPlaneSubsystemDescriptor>();
            SubsystemManager.GetSubsystemDescriptors(planeDescriptors);
            planeDetectionSupported = planeDescriptors.Count > 0;

            var rayCastDescriptors = new List<XRRaycastSubsystemDescriptor>();
            SubsystemManager.GetSubsystemDescriptors(rayCastDescriptors);
            raycastSupported = rayCastDescriptors.Count > 0;

            var faceDescriptors = new List<XRFaceSubsystemDescriptor>();
            SubsystemManager.GetSubsystemDescriptors(faceDescriptors);
            if (faceDescriptors.Count > 0)
            {
                faceTrackingSupported = true;
                foreach (var faceDescriptor in faceDescriptors)
                {
                    if (faceDescriptor.supportsEyeTracking)
                    {
                        eyeTrackingSupported = true;
                        break;
                    }
                }
            }

            var configs = session.subsystem.GetConfigurationDescriptors(Allocator.Temp);
            if (configs.IsCreated)
            {
                using (configs)
                {
                    foreach (var config in configs)
                    {
                        if (config.capabilities.All(Feature.WorldFacingCamera | Feature.FaceTracking))
                        {
                            faceTrackingWithWorldFacingCameraSupported = true;
                        }
                        if (config.capabilities.All(Feature.UserFacingCamera | Feature.FaceTracking))
                        {
                            faceTrackingWithUserFacingCameraSupported = true;
                        }
                    }
                }
            }
        }

    }
}