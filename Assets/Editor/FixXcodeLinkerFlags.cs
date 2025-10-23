#if UNITY_IOS
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using System.IO;
using System.Text.RegularExpressions;
using System;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class FixOtherLdflagsCompat
{
    [PostProcessBuild(999)]
    public static void OnPostProcessBuild(BuildTarget target, string path)
    {
        if (target != BuildTarget.iOS) return;

        // 1) 处理 Unity 主工程
        var pbxPath = PBXProject.GetPBXProjectPath(path);
        var proj = new PBXProject();
        proj.ReadFromFile(pbxPath);

        // 兼容不同版本的 target 名称/获取方式
        string mainTarget, frameworkTarget;
#if UNITY_2019_3_OR_NEWER
        mainTarget = proj.GetUnityMainTargetGuid();
        frameworkTarget = proj.GetUnityFrameworkTargetGuid();
#else
        mainTarget     = proj.TargetGuidByName("Unity-iPhone");
        frameworkTarget= proj.TargetGuidByName("UnityFramework"); // 旧版可能没有，返回空也没关系
#endif

        CleanOtherLdflagsForTarget(proj, mainTarget);
        if (!string.IsNullOrEmpty(frameworkTarget))
            CleanOtherLdflagsForTarget(proj, frameworkTarget);

        // Project 级也清一次（Xcode UI会聚合显示）
        CleanOtherLdflagsForTarget(proj, proj.ProjectGuid());

        proj.WriteToFile(pbxPath);

        // 2) 处理 Pods 工程（很多 flag 在这里）
        var podsProjPath = Path.Combine(path, "Pods/Pods.xcodeproj/project.pbxproj");
        if (File.Exists(podsProjPath))
        {
            var txt = File.ReadAllText(podsProjPath);
            txt = StripLdFlagsInText(txt);
            File.WriteAllText(podsProjPath, txt);
        }

        // 3) 兜底：清理 Pods 的各个 .xcconfig
        var tsf = Path.Combine(path, "Pods/Target Support Files");
        if (Directory.Exists(tsf))
        {
            foreach (var file in Directory.GetFiles(tsf, "*.xcconfig", SearchOption.AllDirectories))
            {
                var t = File.ReadAllText(file);
                t = StripLdFlagsOnXcconfigLine(t);
                File.WriteAllText(file, t);
            }
        }

        UnityEngine.Debug.Log("✅ Fixed OTHER_LDFLAGS: removed -ld64 / -ld_classic (Unity project + Pods).");
    }

    // —— 对指定 target 的 Debug/Release 配置：读→清洗→写回
    static void CleanOtherLdflagsForTarget(PBXProject proj, string guid)
    {
        if (string.IsNullOrEmpty(guid)) return;

        string[] cfgs = { "Debug", "Release", "ReleaseForProfiling", "ReleaseForRunning" };
        foreach (var cfg in cfgs)
        {
            var cfgGuid = proj.BuildConfigByName(guid, cfg);
            if (string.IsNullOrEmpty(cfgGuid)) continue;

            var flags = proj.GetBuildPropertyForConfig(cfgGuid, "OTHER_LDFLAGS");
            if (string.IsNullOrEmpty(flags)) continue;

            var cleaned = RemoveFlags(flags);
            if (cleaned != flags)
                proj.SetBuildPropertyForConfig(cfgGuid, "OTHER_LDFLAGS", cleaned);
        }
    }

    // —— 统一删除 -ld64 / -ld_classic（兼容加引号/不加引号/数组/行内多空格等写法）
    static string RemoveFlags(string s)
    {
        // 删除加引号的数组项
        s = Regex.Replace(s, @"\s*""-ld64""\s*,?", " ");
        s = Regex.Replace(s, @"\s*""-ld_classic""\s*,?", " ");
        // 删除未加引号的写法
        s = Regex.Replace(s, @"\s*-ld64\b", " ");
        s = Regex.Replace(s, @"\s*-ld_classic\b", " ");
        // 清理多余空格/逗号
        s = Regex.Replace(s, @"\s{2,}", " ").Trim();
        s = Regex.Replace(s, @",\s*,", ",");
        s = Regex.Replace(s, @"^\s*,|,\s*$", "");
        return s;
    }

    // —— Pods 的 pbxproj：只改 OTHER_LDFLAGS 的部分（既支持数组也支持行内）
    static string StripLdFlagsInText(string content)
    {
        content = Regex.Replace(content,
            @"(OTHER_LDFLAGS\s*=\s*\()(.*?)(\);)",
            m => m.Groups[1].Value + RemoveFlags(m.Groups[2].Value) + m.Groups[3].Value,
            RegexOptions.Singleline);

        content = Regex.Replace(content,
            @"(OTHER_LDFLAGS\s*=\s*)(.*?)(;)",
            m => m.Groups[1].Value + RemoveFlags(m.Groups[2].Value) + m.Groups[3].Value,
            RegexOptions.Singleline);

        return content;
    }

    // —— Pods 的 .xcconfig：只处理包含 OTHER_LDFLAGS 的行
    static string StripLdFlagsOnXcconfigLine(string text)
    {
        return Regex.Replace(text, @"^OTHER_LDFLAGS\s*=\s*.*$",
            m => RemoveFlags(m.Value),
            RegexOptions.Multiline);
    }
}


public static class AutoBuildIOS
{
    [MenuItem("Build/iOS/Export to Timestamped Folder")]
    public static void BuildIOS()
    {
        var projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string stamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
        string outDir = Path.Combine(projectRoot, "IOSApps", $"{stamp}");
        Directory.CreateDirectory(outDir);


        BuildPlayerOptions opts = new BuildPlayerOptions
        {
            scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes),
            locationPathName = outDir,
            target = BuildTarget.iOS,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result == BuildResult.Succeeded)
            EditorUtility.RevealInFinder(outDir);
        else
            EditorUtility.DisplayDialog("Build Failed", "Check console for details.", "OK");
    }
}

#endif