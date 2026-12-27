using System;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildStarAcres
{
    public static void AndroidArm64()
    {
        string output = Environment.GetEnvironmentVariable("STAR_ACRES_APK");
        if (string.IsNullOrWhiteSpace(output))
            throw new ArgumentException("Set STAR_ACRES_APK to the output APK path.");

        string sdk = Environment.GetEnvironmentVariable("STAR_ACRES_ANDROID_SDK");
        if (!string.IsNullOrWhiteSpace(sdk))
            AndroidExternalToolsSettings.sdkRootPath = sdk;

        string ndk = Environment.GetEnvironmentVariable("STAR_ACRES_ANDROID_NDK");
        if (!string.IsNullOrWhiteSpace(ndk))
            AndroidExternalToolsSettings.ndkRootPath = ndk;

        string jdk = Environment.GetEnvironmentVariable("STAR_ACRES_ANDROID_JDK");
        if (!string.IsNullOrWhiteSpace(jdk))
            AndroidExternalToolsSettings.jdkRootPath = jdk;

        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "jp.colopl.nyankous.offline");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Minimal);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
        PlayerSettings.Android.forceInternetPermission = false;
        PlayerSettings.bundleVersion = "2.0.1-offline.3";
        PlayerSettings.Android.bundleVersionCode = 40;
        EditorUserBuildSettings.buildAppBundle = false;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Game/Scene/Boot.unity", "Assets/Game/Scene/game.unity" },
            target = BuildTarget.Android,
            locationPathName = output,
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"Android build {report.summary.result} ({report.summary.totalErrors} errors).");
    }
}


public class OfflineLauncherArt : UnityEditor.Android.IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 500;
    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string res = System.IO.Path.GetFullPath(System.IO.Path.Combine(path,"../launcher/src/main/res"));
        string src = System.IO.Path.Combine(Application.dataPath,"Texture2D/Splash_CatLeft.png");
        if (!System.IO.Directory.Exists(res) || !System.IO.File.Exists(src)) return;
        string dest = System.IO.Path.Combine(res,"drawable-nodpi");
        System.IO.Directory.CreateDirectory(dest);
        System.IO.File.Copy(src,System.IO.Path.Combine(dest,"staracres_cat.png"),true);
        const string icon = "<adaptive-icon xmlns:android=\"http://schemas.android.com/apk/res/android\"><background android:drawable=\"@android:color/holo_blue_light\"/><foreground><inset android:drawable=\"@drawable/staracres_cat\" android:insetLeft=\"21%\" android:insetTop=\"17%\" android:insetRight=\"21%\" android:insetBottom=\"9%\"/></foreground></adaptive-icon>";
        foreach (string n in new [] {"app_icon.xml","app_icon_round.xml"})
            System.IO.File.WriteAllText(System.IO.Path.Combine(res,"mipmap-anydpi-v26",n),icon);
        System.IO.File.Copy(src,System.IO.Path.Combine(res,"mipmap-mdpi/app_icon.png"),true);
    }
}
