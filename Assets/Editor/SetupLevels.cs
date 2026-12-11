using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;

// Menu: NightShepherd/Build 3 Levels and Save
// - makes 3 LevelData assets (Assets/Levels)
// - copies Level1 to Level2 and Level3
// - adds a "Next level" button to the end panel of every level
// - adds a sound on/off button to the main menu
// - sets the build settings scene list
public static class SetupLevels
{
    [MenuItem("NightShepherd/Build 3 Levels and Save")]
    public static void Run()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Levels")) AssetDatabase.CreateFolder("Assets", "Levels");

        LevelData l1 = MakeData(1, 60f, 2, 1.0f, "Level2");
        LevelData l2 = MakeData(2, 75f, 2, 1.2f, "Level3");
        LevelData l3 = MakeData(3, 90f, 2, 1.4f, "");
        LevelData[] all = { l1, l2, l3 };

        for (int n = 2; n <= 3; n++)
        {
            string path = "Assets/Scenes/Level" + n + ".unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            {
                AssetDatabase.CopyAsset("Assets/Scenes/Level1.unity", path);
            }
        }
        AssetDatabase.Refresh();

        for (int n = 1; n <= 3; n++)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Level" + n + ".unity");
            GameManager gm = Object.FindFirstObjectByType<GameManager>();
            gm.level = all[n - 1];

            HudUI hud = Object.FindFirstObjectByType<HudUI>();
            if (hud.nextButton == null)
            {
                Button b = MakeButton(hud.endPanel.transform, "NextButton", "next_level", new Vector2(0, -300));
                UnityEventTools.AddPersistentListener(b.onClick, hud.OnNext);
                hud.nextButton = b.gameObject;
                // the button sits in the panel, hidden until a win (HudUI shows it)
            }
            hud.nextButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -300);
            EditorUtility.SetDirty(gm);
            EditorUtility.SetDirty(hud);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
        }

        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        MainMenu menu = Object.FindFirstObjectByType<MainMenu>();
        if (menu.soundLabel == null)
        {
            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            Button b = MakeButton(canvas.transform, "SoundButton", "sound_on", new Vector2(0, -460));
            // this label is changed by MainMenu itself, not by LocText
            Object.DestroyImmediate(b.GetComponentInChildren<LocText>());
            menu.soundLabel = b.GetComponentInChildren<Text>();
            UnityEventTools.AddPersistentListener(b.onClick, menu.ToggleSound);
        }
        EditorUtility.SetDirty(menu);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();

        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level1.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level2.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level3.unity", true),
        };
        Debug.Log("3 levels and save are ready");
    }

    static LevelData MakeData(int number, float night, int win, float speed, string next)
    {
        string path = "Assets/Levels/Level" + number + ".asset";
        LevelData d = AssetDatabase.LoadAssetAtPath<LevelData>(path);
        if (d == null)
        {
            d = ScriptableObject.CreateInstance<LevelData>();
            AssetDatabase.CreateAsset(d, path);
        }
        d.number = number;
        d.nightLength = night;
        d.sheepToWin = win;
        d.enemySpeedMultiplier = speed;
        d.nextScene = next;
        EditorUtility.SetDirty(d);
        AssetDatabase.SaveAssets();
        return d;
    }

    static Button MakeButton(Transform parent, string name, string key, Vector2 pos)
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = new Color(0.25f, 0.3f, 0.5f);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = new Vector2(520, 110);
        Button b = go.AddComponent<Button>();

        GameObject lab = new GameObject("Label");
        lab.transform.SetParent(go.transform, false);
        Text t = lab.AddComponent<Text>();
        t.font = font;
        t.fontSize = 48;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.text = Loc.Get(key);
        RectTransform lr = lab.GetComponent<RectTransform>();
        lr.anchorMin = Vector2.zero;
        lr.anchorMax = Vector2.one;
        lr.offsetMin = Vector2.zero;
        lr.offsetMax = Vector2.zero;
        LocText lt = lab.AddComponent<LocText>();
        lt.key = key;
        return b;
    }
}
