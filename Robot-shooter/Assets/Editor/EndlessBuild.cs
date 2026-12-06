using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

public static class EndlessBuild
{
    [MenuItem("Robot Shooter/Build WebGL Review")]
    public static void WebGL()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play mode before building.");
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            throw new InvalidOperationException("Unity WebGL Build Support is required. Restart the Editor if it was just installed.");
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.nameFilesAsHashes = true;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.template = "PROJECT:RobotShooter";
        PlayerSettings.WebGL.threadsSupport = false;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 });
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Low);
        PlayerSettings.stripEngineCode = true;
        PlayerSettings.runInBackground = true;
        PlayerSettings.WebGL.initialMemorySize = 128;
        PlayerSettings.WebGL.maximumMemorySize = 512;
        var output = Environment.GetEnvironmentVariable("ROBOT_WEBGL_OUTPUT");
        if (string.IsNullOrEmpty(output)) output = "Builds/WebGL";
        Directory.CreateDirectory(output);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Endless/Endless.unity" },
            locationPathName = output,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        });
        Directory.CreateDirectory("Docs/Validation");
        File.WriteAllText("Docs/Validation/LastBuild.txt",
            "UTC: " + DateTime.UtcNow.ToString("O") + "\nUnity: " + Application.unityVersion +
            "\nResult: " + report.summary.result + "\nErrors: " + report.summary.totalErrors +
            "\nWarnings: " + report.summary.totalWarnings + "\nBytes: " + report.summary.totalSize +
            "\nDuration: " + report.summary.totalTime + "\nOutput: " + Path.GetFullPath(output) + "\n");
        if (report.summary.result != BuildResult.Succeeded || report.summary.totalErrors != 0
            || !File.Exists(Path.Combine(output,"index.html"))
            || !Directory.Exists(Path.Combine(output,"Build")))
            throw new BuildFailedException("WebGL build has errors or incomplete browser output; see Console and Docs/Validation/LastBuild.txt.");
        File.WriteAllText(Path.Combine(output, ".nojekyll"), "");
        Debug.Log("Robot Shooter WebGL review build succeeded: " + Path.GetFullPath(output));
    }
}
