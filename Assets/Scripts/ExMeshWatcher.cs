// using System.IO;
// using System.Text;
// using UnityEngine;
// using UnityEngine.XR.ARFoundation;
// using UnityEngine.XR.ARKit;

// [RequireComponent(typeof(ARMeshManager))]
// public class MeshWatcher : MonoBehaviour
// {
//     [SerializeField] ARMeshManager meshManager;

//     void Awake()
//     {
//         if (!meshManager) meshManager = GetComponent<ARMeshManager>();
//     }

//     void OnEnable()
//     {
// #if UNITY_IOS && !UNITY_EDITOR
//         // 启用 ARKit 的 Mesh Classification
//         if (meshManager.subsystem is ARKitMeshSubsystem arkit)
//         {
//             arkit.meshClassificationEnabled = true;
//             Debug.Log("✅ ARKit Mesh Classification enabled");
//         }
//         else
//         {
//             Debug.LogWarning("⚠️ Not running on ARKit mesh subsystem; classification unavailable.");
//         }
// #endif
//         meshManager.meshesChanged += OnMeshesChanged;
//     }

//     void OnDisable()
//     {
//         meshManager.meshesChanged -= OnMeshesChanged;
//     }

//     void OnMeshesChanged(ARMeshesChangedEventArgs args)
//     {
//         foreach (var mf in args.added)
//         {
// #if UNITY_IOS && !UNITY_EDITOR
//             // 关键：拿 ARMeshAnchor（不是 ARAnchor）
//             if (mf.TryGetComponent<ARMeshAnchor>(out var meshAnchor))
//             {
//                 // 读取分类（桌面 / 地面 / 墙等）
//                 var cls = ARKitMeshClassificationExtensions.GetClassification(meshAnchor);
//                 Debug.Log($"🧱 Mesh classification: {cls}");

//                 if (cls == ARMeshClassification.Table)
//                 {
//                     Debug.Log("🪵 检测到桌面区域，导出该网格");
//                     ExportMesh(mf);
//                 }
//                 // 若只想导出桌面，其他分类直接忽略即可
//             }
//             else
//             {
//                 // 部分平台/情形可能拿不到 anchor，按需处理
//                 ExportMesh(mf); // 兜底导出
//             }
// #else
//             // 非 iOS 或编辑器：没有分类能力，直接导出
//             ExportMesh(mf);
// #endif
//         }
//     }

//     void ExportMesh(MeshFilter mf)
//     {
//         var mesh = mf.sharedMesh;
//         var t = mf.transform;
//         var sb = new StringBuilder();

//         sb.AppendLine("# Exported from Unity (ARKit mesh)");

//         // 顶点（转世界坐标更直观）
//         foreach (var v in mesh.vertices)
//         {
//             var w = t.TransformPoint(v);
//             sb.AppendLine($"v {w.x} {w.y} {w.z}");
//         }

//         // 法线（转世界方向）
//         foreach (var n in mesh.normals)
//         {
//             var wn = t.TransformDirection(n).normalized;
//             sb.AppendLine($"vn {wn.x} {wn.y} {wn.z}");
//         }

//         // 三角形（.obj 索引从 1 开始）
//         var tris = mesh.triangles;
//         for (int i = 0; i < tris.Length; i += 3)
//         {
//             int a = tris[i] + 1, b = tris[i + 1] + 1, c = tris[i + 2] + 1;
//             sb.AppendLine($"f {a}//{a} {b}//{b} {c}//{c}");
//         }

//         var filename = $"mesh_{Time.frameCount}.obj";
//         var path = Path.Combine(Application.persistentDataPath, filename);
//         File.WriteAllText(path, sb.ToString());
//         Debug.Log($"✅ Mesh 已导出: {path}");
//     }
// }