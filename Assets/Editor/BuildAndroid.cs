using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Menu: NightShepherd/Build Android (APK + AAB)
// The keystore and its password stay OUTSIDE the repo, in ~/Documents/NightShepherd-keys.
// The builds go to ~/Documents/NightShepherd-builds (also outside the repo).
public static class BuildAndroid
{
    [MenuItem("NightShepherd/Build Android (APK + AAB)")]
    public static void Run()
    {
        string docs = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal) + "/Documents";
        string keyFolder = docs + "/NightShepherd-keys";
        string outFolder = docs + "/NightShepherd-builds";
        Directory.CreateDirectory(outFolder);

        string pass = File.ReadAllText(keyFolder + "/password.txt").Trim();

        PlayerSettings.companyName = "LanternCrew";
        PlayerSettings.productName = "Night Shepherd";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.lanterncrew.nightshepherd");
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = keyFolder + "/nightshepherd.keystore";
        PlayerSettings.Android.keystorePass = pass;
        PlayerSettings.Android.keyaliasName = "nightshepherd";
        PlayerSettings.Android.keyaliasPass = pass;

        string[] scenes = {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/Level1.unity",
            "Assets/Scenes/Level2.unity",
            "Assets/Scenes/Level3.unity"
        };

        Build(scenes, outFolder + "/NightShepherd.apk", false);
        Build(scenes, outFolder + "/NightShepherd.aab", true);
    }

    static void Build(string[] scenes, string path, bool aab)
    {
        EditorUserBuildSettings.buildAppBundle = aab;
        BuildPlayerOptions o = new BuildPlayerOptions();
        o.scenes = scenes;
        o.locationPathName = path;
        o.target = BuildTarget.Android;
        o.options = BuildOptions.None;
        BuildReport r = BuildPipeline.BuildPlayer(o);
        Debug.Log("Build " + path + ": " + r.summary.result);
    }
}
