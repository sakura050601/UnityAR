#pragma warning disable 0649
using UnityEngine;
using TMPro;
using UnityEngine.XR.ARFoundation;
using System.Collections;

namespace UnityAR
{
    [RequireComponent(typeof(ARFaceManager))]
    public class ExFaceTrackingMesh : MonoBehaviour
    {
        [SerializeField] private TMP_Text message;
        [SerializeField] private ARCameraManager cameraManager;
        private ARFaceManager faceManager;

        private bool isReady;

        void Awake()
        {
            faceManager = GetComponent<ARFaceManager>();

            if (faceManager == null)
            {
                Debug.LogError("ARFaceManager not found on this GameObject.");
                isReady = false;
                return;
            }

            if (cameraManager == null)
            {
                Debug.LogWarning("ARCameraManager is not assigned.");
            }
            else
            {
                // ✅ 仅在存在 cameraManager 时再请求前摄
                cameraManager.requestedFacingDirection = CameraFacingDirection.User;
            }

            if (message == null)
            {
                Debug.LogWarning("TMP_Text is not assigned. Messages will be logged to Console only.");
            }

            isReady = true;

            // ✅ 只有在有 cameraManager 时才尝试重启会话以应用前摄
            if (cameraManager != null)
            {
                StartCoroutine(RestartSessionForUserCamera());
            }
        }

        void Update()
        {
            if (!isReady) { return; }

            ShowMessage("Face Tracking (Mesh)");
            AddMessage($"Mesh UVs support: {faceManager.descriptor != null && faceManager.descriptor.supportsFaceMeshUVs}");
            AddMessage($"Current camera facing direction: {(cameraManager ? cameraManager.currentFacingDirection.ToString() : "Unknown")}");
            AddMessage($"Supported face count: {faceManager.supportedFaceCount}");
            AddMessage($"Maximum detectable face count: {faceManager.currentMaximumFaceCount}");
            AddMessage($"Currently tracked faces: {faceManager.trackables.count}");

            if (cameraManager)
            {
                AddMessage($"Requested: {cameraManager.requestedFacingDirection}");
                AddMessage($"Current  : {cameraManager.currentFacingDirection}");
            }
        }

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

        IEnumerator RestartSessionForUserCamera()
        {
            if (cameraManager == null) yield break;       // ✅ 判空
            cameraManager.requestedFacingDirection = CameraFacingDirection.User;

            var session = FindAnyObjectByType<ARSession>();
            if (session)
            {
                session.enabled = false;
                yield return null; // wait one frame
                session.enabled = true;
            }
        }
    }
}