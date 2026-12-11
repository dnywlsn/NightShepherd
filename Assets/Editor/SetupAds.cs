using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using System.Reflection;

// Menu: NightShepherd/Setup Ads
// 1) writes the Google TEST app id into the AdMob settings
// 2) adds AdManager and the "watch ad" button to Level1
public static class SetupAds
{
    const string testAppId = "ca-app-pub-3940256099942544~3347511713";

    [MenuItem("NightShepherd/Setup Ads")]
    public static void Run()
    {
        SetAppId();

        EditorSceneManager.OpenScene("Assets/Scenes/Level1.unity");

        if (Object.FindFirstObjectByType<AdManager>() == null)
        {
            new GameObject("AdManager").AddComponent<AdManager>();
        }

        HudUI hud = Object.FindFirstObjectByType<HudUI>();
        if (hud != null && GameObject.Find("AdButton") == null)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject go = new GameObject("AdButton");
            go.transform.SetParent(hud.transform, false);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.25f, 0.3f, 0.5f);
            RectTransform r = go.GetComponent<RectTransform>();
            r.anchorMin = new Vector2(0.5f, 0f);
            r.anchorMax = new Vector2(0.5f, 0f);
            r.pivot = new Vector2(0.5f, 0f);
            r.anchoredPosition = new Vector2(0, 40);
            r.sizeDelta = new Vector2(520, 100);
            Button b = go.AddComponent<Button>();

            GameObject lab = new GameObject("Label");
            lab.transform.SetParent(go.transform, false);
            Text t = lab.AddComponent<Text>();
            t.font = font;
            t.fontSize = 44;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = Loc.Get("watch_ad");
            RectTransform lr = lab.GetComponent<RectTransform>();
            lr.anchorMin = Vector2.zero;
            lr.anchorMax = Vector2.one;
            lr.offsetMin = Vector2.zero;
            lr.offsetMax = Vector2.zero;
            LocText lt = lab.AddComponent<LocText>();
            lt.key = "watch_ad";

            UnityEventTools.AddPersistentListener(b.onClick, hud.OnWatchAd);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Ads set up in Level1");
    }

    // the settings class is internal, so we use reflection
    static void SetAppId()
    {
        System.Type type = System.Type.GetType("GoogleMobileAds.Editor.GoogleMobileAdsSettings, GoogleMobileAds.Editor");
        if (type == null)
        {
            Debug.LogError("GoogleMobileAdsSettings not found. Is the package imported?");
            return;
        }
        BindingFlags all = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        object settings = type.GetMethod("LoadInstance", all).Invoke(null, null);
        type.GetProperty("GoogleMobileAdsAndroidAppId", all).SetValue(settings, testAppId);
        EditorUtility.SetDirty((Object)settings);
        AssetDatabase.SaveAssets();
        Debug.Log("AdMob test app id set");
    }
}
