#pragma warning disable 0649
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.XR.ARFoundation;
using TMPro;

namespace UnityAR
{
    [RequireComponent(typeof(Light))]
    public class ExLightEstimation : MonoBehaviour
    {
        [SerializeField] TMP_Text message;
        [SerializeField] ARCameraManager cameraManager;
        [SerializeField] GameObject worldSpaceObject;
        [SerializeField] GameObject lightDirectionArrow;
        Light directionalLight;

        bool isReady;
        // [SerializeField] Unity.XR.CoreUtils.XROrigin sessionOrigin;
        // [SerializeField] AREnvironmentProbeManager envMgr;

        // void Reset()
        // {
        //     if (cameraManager == null) cameraManager = FindObjectOfType<ARCameraManager>();
        //     // if (sessionOrigin == null) sessionOrigin = FindObjectOfType<XROrigin>();
        // }

        // void Awake()
        // {
        //     // if (sessionOrigin == null) sessionOrigin = FindObjectOfType<XROrigin>();
        //     // envMgr = FindObjectOfType<AREnvironmentProbeManager>();
        //     // if (envMgr == null && sessionOrigin != null)
        //     // {
        //     //     envMgr = sessionOrigin.gameObject.AddComponent<AREnvironmentProbeManager>();
        //     //     Debug.Log("[EnsureHDR] Added AREnvironmentProbeManager to AR Session Origin");
        //     // }
        // }

        void Start()
        {
            if (cameraManager != null)
            {
                cameraManager.requestedLightEstimation =
                    LightEstimation.MainLightDirection |
                    LightEstimation.MainLightIntensity |
                    LightEstimation.AmbientSphericalHarmonics;
                Debug.Log($"[EnsureHDR] requested LE = {cameraManager.requestedLightEstimation}");
            }
            else Debug.LogWarning("[EnsureHDR] ARCameraManager missing");

            // if (envMgr != null)
            // {
            //     envMgr.environmentTextureHDR = true;
            //     // 某些版本使用 environmentTextureHDR / 或默认已启用 HDR 纹理:
            //     // envMgr.environmentTextureHDR = true; // 若你的版本有该字段就打开
            //     Debug.Log($"[EnsureHDR] EnvProbe auto={envMgr.automaticPlacement} (HDR ON)");
            // }
            // else Debug.LogWarning("[EnsureHDR] AREnvironmentProbeManager missing");
        }


        void ShowMessage(string text) { message.text = $"{text}\r\n"; }
        void AddMessage(string text) { message.text += $"{text}\r\n"; }

        void Awake()
        {
            if (cameraManager != null)
                cameraManager.frameReceived += FrameChanged;
            if (message == null) { Application.Quit(); }

            directionalLight = GetComponent<Light>();
            if (directionalLight == null || cameraManager == null
                || worldSpaceObject == null || lightDirectionArrow == null)
            {
                isReady = false;
                ShowMessage("エラー：SerializeFieldなどの設定不備");
            }
            else { isReady = true; }
        }

        void OnEnable()
        {
            Debug.Log("[ExLightEstimation] OnEnable called");
            if (!isReady) { return; }

            cameraManager.frameReceived += FrameChanged;
            Application.onBeforeRender += OnBeforeRender;
            lightDirectionArrow.SetActive(false);
        }

        void OnDisable()
        {
            if (!isReady) { return; }

            Application.onBeforeRender -= OnBeforeRender;
            cameraManager.frameReceived -= FrameChanged;
        }

        void OnBeforeRender()
        {
            if (!isReady) { return; }

            var cameraTransform = cameraManager.GetComponent<Camera>().transform;
            var distanceFromCamera = cameraTransform.forward * 10f;
            worldSpaceObject.transform.position
                = cameraTransform.position + distanceFromCamera;
            lightDirectionArrow.transform.position
                = worldSpaceObject.transform.position;
        }
        float? brightness;
        float? colorTemperature;
        Color? colorCorrection;
        Vector3? mainLightDirection;
        Color? mainLightColor;
        float? averageMainLightBrightness;
        SphericalHarmonicsL2? sphericalHarmonics;

        void FrameChanged(ARCameraFrameEventArgs eventArgs)
        {
            if (!isReady) { return; }


            var lightEst = eventArgs.lightEstimation;
            Debug.Log($"[LightEstimation] frame received");

            if (lightEst.mainLightDirection.HasValue)
                Debug.Log($"Main Light Direction: {lightEst.mainLightDirection.Value}");
            else
                Debug.Log("[LightEstimation] mainLightDirection is null");

            if (lightEst.mainLightColor.HasValue)
                Debug.Log($"Main Light Color: {lightEst.mainLightColor.Value}");
            else
                Debug.Log("[LightEstimation] mainLightColor is null");

            if (lightEst.averageMainLightBrightness.HasValue)
                Debug.Log($"Main Light Intensity: {lightEst.averageMainLightBrightness.Value}");
            else
                Debug.Log("[LightEstimation] averageMainLightBrightness is null");

            if (lightEst.ambientSphericalHarmonics.HasValue)
                Debug.Log("[LightEstimation] ambientSphericalHarmonics received");
            else
                Debug.Log("[LightEstimation] ambientSphericalHarmonics is null");

            brightness = lightEst.averageBrightness;
            if (brightness.HasValue)
            {
                directionalLight.intensity = brightness.Value;
            }

            colorTemperature = lightEst.averageColorTemperature;
            if (colorTemperature.HasValue)
            {
                directionalLight.colorTemperature = colorTemperature.Value;
            }

            colorCorrection = lightEst.colorCorrection;
            if (colorCorrection.HasValue)
            {
                directionalLight.color = colorCorrection.Value;
            }

            mainLightDirection = lightEst.mainLightDirection;
            if (mainLightDirection.HasValue)
            {
                directionalLight.transform.rotation =
                    Quaternion.LookRotation(mainLightDirection.Value);
                lightDirectionArrow.transform.rotation =
                    directionalLight.transform.rotation;
                lightDirectionArrow.SetActive(true);
            }
            else
            {
                lightDirectionArrow.SetActive(false);
            }
            mainLightColor = lightEst.mainLightColor;
            if (mainLightColor.HasValue)
            {
                directionalLight.color = mainLightColor.Value;
            }

            averageMainLightBrightness = lightEst.averageMainLightBrightness;
            if (averageMainLightBrightness.HasValue)
            {
                directionalLight.intensity = averageMainLightBrightness.Value;
            }

            sphericalHarmonics = lightEst.ambientSphericalHarmonics;
            if (sphericalHarmonics.HasValue)
            {
                RenderSettings.ambientMode = AmbientMode.Skybox;
                RenderSettings.ambientProbe = sphericalHarmonics.Value;
            }
        }

        string SetTextForUI<T>(string label, T? data) where T : struct
        {
            var result = data.HasValue ? "○" : "×";
            return $"{label}:{result}";
        }

        void Update()
        {
            if (!isReady) { return; }

            ShowMessage("Light Estimation");

            AddMessage(SetTextForUI("Ambient Brightness", brightness));
            AddMessage(SetTextForUI("Ambient Color Temperature", colorTemperature));
            AddMessage(SetTextForUI("Color Correction", colorCorrection));
            AddMessage(SetTextForUI("Main Light Direction", mainLightDirection));
            AddMessage(SetTextForUI("Main Light Color", mainLightColor));
            AddMessage(SetTextForUI("Main Light Intensity", averageMainLightBrightness));
            AddMessage(SetTextForUI("Spherical Harmonics", sphericalHarmonics));
        }



    }
}