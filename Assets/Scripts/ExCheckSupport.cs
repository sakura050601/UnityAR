// ExCheckSupport.cs
// Unity 2023/2024 (Unity 6) + AR Foundation 6.x
#pragma warning disable 0649

using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.XR.ARFoundation;

#if UNITY_ANDROID
using UnityEngine.Android;
#endif

namespace UnityAR
{
    public class ExCheckSupport : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TextMeshProUGUI message;   // Bind to Text (TMP)

        [Header("AR")]
        [SerializeField] private ARSession session;          // Bind to AR Session in the scene

        private bool isReady;

        private void ShowMessage(string text) => message.text = $"{text}\r\n";
        private void AddMessage(string text) => message.text += $"{text}\r\n";

        private void Awake()
        {
            // Basic check
            if (message == null || session == null)
            {
                if (message != null)
                    ShowMessage("Error: Missing SerializeField assignment (Please assign Message / ARSession).");

#if !UNITY_EDITOR
                // Quit immediately on device; stay in editor for debugging
                Application.Quit();
#endif
                enabled = false;
                return;
            }

            // Force using Unity built-in Arial font
            // message.font = TMP_FontAsset.CreateFontAsset(Resources.GetBuiltinResource<Font>("Arial.ttf"));

            ShowMessage("Checking AR support...");
            isReady = true;
        }

        private void Start()
        {
            if (!isReady) return;

#if UNITY_ANDROID
            // Request camera permission on Android devices
            if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
            {
                Permission.RequestUserPermission(Permission.Camera);
                AddMessage("Requested camera permission.");
            }
#endif
            StartCoroutine(CheckSupport());
        }

        private IEnumerator CheckSupport()
        {
            // 1) Check device AR availability
            yield return ARSession.CheckAvailability();

            // AR software needs to be installed or updated
            if (ARSession.state == ARSessionState.NeedsInstall)
            {
                AddMessage("AR service requires software installation. Installing...");
                yield return ARSession.Install();
            }

            // Installation failed or declined
            if (ARSession.state == ARSessionState.NeedsInstall ||
                ARSession.state == ARSessionState.Installing)
            {
                AddMessage("Software installation failed or was declined.");
                AddMessage($"State: {ARSession.state}");
                yield break;
            }

            // Device not supported
            if (ARSession.state == ARSessionState.Unsupported)
            {
                AddMessage("This device does not support AR.");
                AddMessage($"State: {ARSession.state}");
                yield break;
            }

            // Supported → start AR Session
            AddMessage("AR is supported. Starting session...");
            session.enabled = true;

            // 2) Wait for session to initialize / start tracking
            float timeout = 8f;
            while (timeout > 0f &&
                   ARSession.state != ARSessionState.SessionInitializing &&
                   ARSession.state != ARSessionState.SessionTracking)
            {
                AddMessage($"State: {ARSession.state}...");
                timeout -= Time.deltaTime;
                yield return null;
            }

            AddMessage($"Final State: {ARSession.state}");
            if (ARSession.state == ARSessionState.SessionTracking)
                AddMessage("Tracking started successfully.");
            else
                AddMessage("Tracking not established (check environment or permissions).");
        }
    }
}