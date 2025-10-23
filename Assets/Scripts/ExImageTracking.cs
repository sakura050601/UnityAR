#pragma warning disable 0649
using System.Collections.Generic;
using UnityEngine;
// using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;


namespace UnityAR
{
    [RequireComponent(typeof(ARTrackedImageManager))]
    public class ExImageTracking : MonoBehaviour
    {
        [SerializeField] private TMP_Text message;
        [SerializeField] List<GameObject> placementPrefabs;       // Prefab list to instantiate on detected images
        ARTrackedImageManager imageManager;
        bool isReady;

        void ShowMessage(string text) { message.text = $"{text}\r\n"; }
        void AddMessage(string text) { message.text += $"{text}\r\n"; }

        void Awake()
        {
            if (message == null) { Application.Quit(); }

            imageManager = GetComponent<ARTrackedImageManager>();
            if (imageManager == null || imageManager.referenceLibrary == null
                || imageManager.referenceLibrary.count != placementPrefabs.Count)
            {
                isReady = false;
                ShowMessage("Error: Missing or invalid SerializeField settings.");
            }
            else { isReady = true; }
        }

        Dictionary<string, GameObject> correspondingChartForMarkersAndPrefabs
            = new Dictionary<string, GameObject>();

        Dictionary<string, GameObject> instantiatedObjects
            = new Dictionary<string, GameObject>();

        void OnEnable()
        {
            if (!isReady) { return; }

            var markerList = new List<string>();
            for (var i = 0; i < imageManager.referenceLibrary.count; i++)
            {
                markerList.Add(imageManager.referenceLibrary[i].name);
            }
            markerList.Sort();

            for (var i = 0; i < placementPrefabs.Count; i++)
            {
                correspondingChartForMarkersAndPrefabs.Add(markerList[i], placementPrefabs[i]);
                instantiatedObjects.Add(markerList[i], null);
            }

            imageManager.trackedImagePrefab = null;
            imageManager.trackablesChanged.AddListener(OnTrackablesChanged);
            Debug.Log($"[ImageTracking] OnEnable. manager={(imageManager != null)} libCount={(imageManager?.referenceLibrary?.count ?? -1)}");


            ShowMessage("Mapping AR markers with prefabs:");
            foreach (var data in correspondingChartForMarkersAndPrefabs)
            {
                AddMessage($"{data.Key}: {data.Value}");
            }
            AddMessage("After confirming the mapping between AR markers and prefabs, please point your camera at the AR markers.");
        }

        void OnDisable()
        {
            if (!isReady) { return; }
            // TODO: Unsubscribe from event
            imageManager.trackablesChanged.RemoveListener(OnTrackablesChanged);
            Debug.Log("[ImageTracking] OnDisable: unsubscribe trackablesChanged");
        }

        // ✅ 新事件签名
        // ✅ 新版事件签名：与旧逻辑等价
        // ✅ 改为处理 KeyValuePair<TrackableId, ARTrackedImage>
        void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
        {
            Debug.Log($"[ImageTracking] OnTrackablesChanged fired. " +
              $"added={args.added.Count}, updated={args.updated.Count}, removed={args.removed.Count}");

            ShowMessage("Image detected.");

            // ---- Handle newly added tracked images ----
            foreach (var trackedImage in args.added)
            {
                // Use trackedImage directly as it's already the ARTrackedImage
                var imageName = trackedImage.referenceImage.name;

                if (correspondingChartForMarkersAndPrefabs.TryGetValue(imageName, out GameObject prefab))
                {
                    const float scale = 0.2f;
                    trackedImage.transform.localScale = Vector3.one * scale;

                    GameObject instance = Instantiate(prefab, trackedImage.transform);
                    instantiatedObjects[imageName] = instance;
                }
            }

            // ---- Handle updated tracked images ----
            foreach (var trackedImage in args.updated)
            {
                // Use trackedImage directly as it's already the ARTrackedImage
                var imageName = trackedImage.referenceImage.name;

                if (instantiatedObjects.TryGetValue(imageName, out GameObject inst))
                {
                    bool visible = trackedImage.trackingState != TrackingState.None;
                    inst.SetActive(visible);

                    AddMessage($"{imageName}: {trackedImage.trackingState}");
                }
            }

            // ---- Handle removed tracked images ----
            foreach (var kv in args.removed)
            {
                ARTrackedImage trackedImage = kv.Value;
                string imageName = trackedImage.referenceImage.name;

                if (instantiatedObjects.TryGetValue(imageName, out GameObject inst) && inst != null)
                    inst.SetActive(false);
            }
        }

        void Start()
        {
            // 开场打印一次库里都有哪些图
            if (imageManager?.referenceLibrary != null)
            {
                for (int i = 0; i < imageManager.referenceLibrary.count; i++)
                {
                    var ri = imageManager.referenceLibrary[i];
                    Debug.Log($"[ImageTracking] RefImage[{i}] name={ri.name} size={ri.size}");
                }
            }
        }

        void Update()
        {
            int count = 0;
            foreach (var ti in imageManager.trackables) count++;
            if (Time.frameCount % 60 == 0)
                Debug.Log($"[ImageTracking] trackables in manager = {count}");
        }


        // void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
        // {
        //     ShowMessage("Image detected.");

        //     // ---- Handle newly added tracked images ----
        //     foreach (var trackedImage in eventArgs.added)
        //     {
        //         var imageName = trackedImage.referenceImage.name;

        //         if (correspondingChartForMarkersAndPrefabs.TryGetValue(imageName, out var prefab))
        //         {
        //             var scale = 0.2f;
        //             trackedImage.transform.localScale = Vector3.one * scale;
        //             instantiatedObjects[imageName] = Instantiate(prefab, trackedImage.transform);
        //         }
        //     }

        //     // ---- Handle updated tracked images ----
        //     foreach (var trackedImage in eventArgs.updated)
        //     {
        //         var imageName = trackedImage.referenceImage.name;

        //         if (instantiatedObjects.TryGetValue(imageName, out var instantiatedObject))
        //         {
        //             if (trackedImage.trackingState != TrackingState.None)
        //             {
        //                 instantiatedObject.SetActive(true);
        //             }
        //             else
        //             {å
        //                 instantiatedObject.SetActive(false);
        //             }

        //             AddMessage($"{imageName}: {trackedImage.trackingState}");
        //         }
        //     }
        // }
    }

}