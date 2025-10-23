#pragma warning disable 0649
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace UnityAR
{
    // 确保同一物体上存在这些组件（通常挂在 AR Session Origin 上）
    [RequireComponent(typeof(XROrigin))]
    [RequireComponent(typeof(ARPlaneManager))]
    [RequireComponent(typeof(ARRaycastManager))]
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(ARAnchorManager))]

    public class ExMakeAppearOnPlane : MonoBehaviour
    {
        ARAnchorManager anchorManager;
        // --- Components ---
        XROrigin xrOrigin;
        ARPlaneManager planeManager;
        ARRaycastManager raycastManager;
        PlayerInput playerInput;

        // --- Prefab to place ---
        [SerializeField] GameObject placementPrefab;

        // 已实例化的对象（仅放置一个；再次点击移动它）
        GameObject instantiatedObject = null;

        // 内部状态
        bool isReady = false;

        // 用于 Raycast 的临时列表（减少 GC）
        // static readonly List<ARRaycastHit> s_Hits = new List<ARRaycastHit>();
        // --- 缩放 ---
        float scale = 1f;
        // public float Scale
        public float Scale
        {
            get => scale;
            set
            {
                scale = value;
                if (instantiatedObject != null)
                {
                    instantiatedObject.transform.localScale = Vector3.one * scale;
                }
            }
        }
        // {
        //     get => scale;
        //     set
        //     {
        //         scale = value;
        //         if (xrOrigin != null && instantiatedObject != null)
        //         {
        //             // 与旧版 sessionOrigin.transform.localScale = Vector3.one / scale; 等价
        //             xrOrigin.transform.localScale = Vector3.one / scale;
        //         }
        //     }
        // }

        // --- 旋转 ---
        Quaternion rotation = Quaternion.identity;
        public Quaternion Rotation
        {
            get => rotation;
            set
            {
                rotation = value;
                if (xrOrigin != null && instantiatedObject != null)
                {
                    // 在新版本中需手动更新位置+朝向
                    instantiatedObject.transform.SetPositionAndRotation(
                        instantiatedObject.transform.position,
                        rotation
                    );
                }
            }
        }
        // public bool IsAvailable{ get; private set; }

        void Awake()
        {
            xrOrigin = GetComponent<XROrigin>();
            planeManager = GetComponent<ARPlaneManager>();
            raycastManager = GetComponent<ARRaycastManager>();
            playerInput = GetComponent<PlayerInput>();

            // 基本校验
            if (placementPrefab == null ||
                xrOrigin == null ||
                planeManager == null ||
                raycastManager == null ||
                playerInput == null ||
                playerInput.actions == null)
            {
                isReady = false;
                Debug.LogError("[ExMakeAppearOnPlane] Setup error: check Serialized fields and required components.");
                return;
                // IsAvailable = false;
            }
            // else
            // {
            //     IsAvailable = true;
            // }



            isReady = true;

            // // 友好提示（英文）
            // Debug.Log("[ExMakeAppearOnPlane] Ready: point your camera to the floor until planes appear, then tap to place the object.");
            // Debug.Log("[ExMakeAppearOnPlane] Tip: tap again to move the object.");
        }

        /// <summary>
        /// New Input System：PlayerInput（Behavior=Send Messages）会调用此方法。
        /// Actions 中的触控/点击绑定到此回调（例如 action 名为 'Touch'）。
        /// </summary>
        /// <param name="touchValue">来自 Input System 的屏幕坐标（Vector2）。</param>
        void OnTouch(InputValue touchInfo)
        {
            if (!isReady) return;
            var touchPosition = touchInfo.Get<Vector2>();
            var hits = new List<ARRaycastHit>();
            if (!raycastManager.Raycast(touchPosition, hits, TrackableType.PlaneWithinPolygon)) return;

            var hit = hits[0];
            var hitPose = hit.pose;
            var plane = planeManager.GetPlane(hit.trackableId);

            if (instantiatedObject == null)
            {
                // 先实例化，再附着 Anchor
                instantiatedObject = Instantiate(placementPrefab, hitPose.position, hitPose.rotation);
                var anchor = anchorManager.AttachAnchor(plane, hitPose);
                if (anchor != null) instantiatedObject.transform.SetParent(anchor.transform, worldPositionStays: true);
            }
            else
            {
                // 已存在则移动：更新父锚点位置
                var anchor = instantiatedObject.GetComponentInParent<ARAnchor>();
                if (anchor != null)
                {
                    // 重新附着到新的锚（简单做法：销毁旧锚再附新锚）
                    Destroy(anchor.gameObject);
                }
                var newAnchor = anchorManager.AttachAnchor(plane, hitPose);
                instantiatedObject.transform.SetParent(newAnchor.transform, worldPositionStays: true);
                instantiatedObject.transform.rotation = rotation; // 若需要保留你设定的 yaw
            }
        }


        void Update()
        {
            // if (instantiatedObject == null) return;

            // // 当物体生成后，隐藏检测到的平面
            // foreach (var plane in planeManager.trackables)
            // {
            //     plane.gameObject.SetActive(false);
            // }
        }

    }
}