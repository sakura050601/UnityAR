#pragma warning disable 0649
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.AI;

namespace UnityAR
{
    // 需要与放置脚本放在同一个对象上（通常是 XROrigin）
    [RequireComponent(typeof(ExMakeAppearOnPlane))]
    [DisallowMultipleComponent]
    public class ExScaleAndRotation : MonoBehaviour
    {
        [Header("UI (TMP + Slider)")]
        [SerializeField] TextMeshProUGUI message;
        [SerializeField] TextMeshProUGUI scaleText;
        [SerializeField] Slider          scaleSlider;
        [SerializeField] TextMeshProUGUI rotationText;
        [SerializeField] Slider          rotationSlider;

        // 绑定的放置脚本
        ExMakeAppearOnPlane makeAppearOnPlane;

        // 范围
        const float MinScale     = 0.2f;
        const float MaxScale     = 2.0f;
        const float MinRotationY = 0f;     // degree
        const float MaxRotationY = 360f;   // degree

        bool isReady;

        void Awake()
        {
            if (message == null) { Debug.LogError("Message TMP is not assigned."); Application.Quit(); return; }

            isReady =
                scaleText       != null &&
                scaleSlider     != null &&
                rotationText    != null &&
                rotationSlider  != null;

            if (!isReady)
            {
                ShowMessage("Error: Missing UI references (TMP/Slider).");
                return;
            }
        }

        void Start()
        {
            makeAppearOnPlane = GetComponent<ExMakeAppearOnPlane>();
            if (!isReady || makeAppearOnPlane == null)
            {
                isReady = false;
                ShowMessage("Error: ExMakeAppearOnPlane is not available.");
                return;
            }

            isReady = true;

            // 初始提示
            ShowMessage("Scale & Rotation\nPoint your camera to the floor until planes appear.\nTap to place the object. Tap again to move it.");

            // 初始化滑块显示（归一化到 0..1）
            var initScale = 1f;
            ShowScale(initScale);
            scaleSlider.value = Mathf.InverseLerp(MinScale, MaxScale, initScale);

            var initRotY = 0f;
            ShowRotation(initRotY);
            rotationSlider.value = Mathf.InverseLerp(MinRotationY, MaxRotationY, initRotY);

            // 绑定监听
            scaleSlider.onValueChanged.AddListener(OnScaleSliderValueChanged);
            rotationSlider.onValueChanged.AddListener(OnRotationSliderValueChanged);
        }

        void OnEnable()
        {
            if (scaleSlider != null)    scaleSlider.onValueChanged.AddListener(OnScaleSliderValueChanged);
            if (rotationSlider != null) rotationSlider.onValueChanged.AddListener(OnRotationSliderValueChanged);
        }

        void OnDisable()
        {
            if (scaleSlider != null)    scaleSlider.onValueChanged.RemoveListener(OnScaleSliderValueChanged);
            if (rotationSlider != null) rotationSlider.onValueChanged.RemoveListener(OnRotationSliderValueChanged);
        }

        // --- UI helpers ---
        void ShowMessage(string text)     { message.text       = text; }
        void ShowScale(float s)           { scaleText.text     = $"Scale: {s:F1}x"; }
        void ShowRotation(float angleDeg) { rotationText.text  = $"Yaw: {angleDeg:F0}°"; }

        // --- Slider callbacks ---
        void OnScaleSliderValueChanged(float t)
        {
            if (!isReady) return;

            // t: 0..1 → scale: Min..Max
            var scale = Mathf.Lerp(MinScale, MaxScale, t);
            ShowScale(scale);
            makeAppearOnPlane.Scale = scale;     // 调用放置脚本公开接口
        }

        void OnRotationSliderValueChanged(float t)
        {
            if (!isReady) return;

            var rotY = Mathf.Lerp(MinRotationY, MaxRotationY, t);
            ShowRotation(rotY);
            makeAppearOnPlane.Rotation = Quaternion.Euler(0f, rotY, 0f);           // 调用放置脚本公开接口
        }
    }
}