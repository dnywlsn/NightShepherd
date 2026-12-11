using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using System.IO;

// Menu: NightShepherd -> Build Main Menu and HUD
// Makes the MainMenu scene and adds the HUD (timer, sheep, oil, win/lose panel) to Level1.
public class SetupUI
{
    static Font font;
    static Sprite white;

    [MenuItem("NightShepherd/Build Main Menu and HUD")]
    public static void Build()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        white = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/white.png");
        Directory.CreateDirectory("Assets/Scenes");

        BuildMenuScene();
        BuildHud();

        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level1.unity", true)
        };
        Debug.Log("Main menu and HUD are built.");
    }

    static void BuildMenuScene()
    {
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camObj = new GameObject("Main Camera");
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.backgroundColor = new Color(0.05f, 0.07f, 0.15f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        camObj.AddComponent<AudioListener>();
        camObj.tag = "MainCamera";
        camObj.transform.position = new Vector3(0, 0, -10);

        GameObject canvas = MakeCanvas();
        MakeEventSystem();

        MakeText(canvas.transform, "Title", "Night Shepherd", 110, new Vector2(0.5f, 0.5f),
                 new Vector2(0, 250), new Vector2(1400, 160), TextAnchor.MiddleCenter);
        Button play = MakeButton(canvas.transform, "PlayButton", "play", new Vector2(0, 20));
        Button quit = MakeButton(canvas.transform, "QuitButton", "quit", new Vector2(0, -140));

        GameObject menuObj = new GameObject("MainMenu");
        MainMenu menu = menuObj.AddComponent<MainMenu>();
        UnityEventTools.AddPersistentListener(play.onClick, menu.Play);
        UnityEventTools.AddPersistentListener(quit.onClick, menu.Quit);

        Button lang = MakeButton(canvas.transform, "LangButton", "lang_name", new Vector2(0, -300));
        UnityEventTools.AddPersistentListener(lang.onClick, menu.NextLanguage);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
    }

    static void BuildHud()
    {
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Level1.unity");

        // remove an old HUD if we run the menu item twice
        GameObject oldCanvas = GameObject.Find("Canvas");
        if (oldCanvas != null) Object.DestroyImmediate(oldCanvas);
        GameObject oldEvents = GameObject.Find("EventSystem");
        if (oldEvents != null) Object.DestroyImmediate(oldEvents);

        GameObject canvas = MakeCanvas();
        MakeEventSystem();
        HudUI hud = canvas.AddComponent<HudUI>();

        // top left: timer and sheep
        hud.timerText = MakeText(canvas.transform, "TimerText", "", 44, new Vector2(0, 1),
                                 new Vector2(40, -30), new Vector2(700, 70), TextAnchor.UpperLeft);
        hud.sheepText = MakeText(canvas.transform, "SheepText", "", 44, new Vector2(0, 1),
                                 new Vector2(40, -100), new Vector2(700, 70), TextAnchor.UpperLeft);

        // top right: oil bar
        Image back = MakeImage(canvas.transform, "OilBack", new Color(0, 0, 0, 0.6f), new Vector2(1, 1),
                               new Vector2(-40, -40), new Vector2(420, 40));
        Image fill = MakeImage(back.transform, "OilFill", new Color(1f, 0.75f, 0.2f), new Vector2(0.5f, 0.5f),
                               Vector2.zero, Vector2.zero);
        RectTransform fr = fill.GetComponent<RectTransform>();
        fr.anchorMin = Vector2.zero;
        fr.anchorMax = Vector2.one;
        fr.offsetMin = new Vector2(4, 4);
        fr.offsetMax = new Vector2(-4, -4);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = 0;
        hud.oilBar = fill;
        MakeLocText(canvas.transform, "OilLabel", "lantern_oil", 32, new Vector2(1, 1),
                 new Vector2(-40, -90), new Vector2(420, 50), TextAnchor.UpperRight);

        // win / lose panel (hidden at the start)
        Image panel = MakeImage(canvas.transform, "EndPanel", new Color(0, 0, 0, 0.75f), new Vector2(0.5f, 0.5f),
                                Vector2.zero, Vector2.zero);
        RectTransform pr = panel.GetComponent<RectTransform>();
        pr.anchorMin = Vector2.zero;
        pr.anchorMax = Vector2.one;
        pr.offsetMin = Vector2.zero;
        pr.offsetMax = Vector2.zero;
        hud.endPanel = panel.gameObject;
        hud.endText = MakeText(panel.transform, "EndText", "", 80, new Vector2(0.5f, 0.5f),
                               new Vector2(0, 200), new Vector2(1500, 150), TextAnchor.MiddleCenter);
        Button restart = MakeButton(panel.transform, "RestartButton", "restart", new Vector2(0, 20));
        Button menuBtn = MakeButton(panel.transform, "MenuButton", "menu", new Vector2(0, -140));
        UnityEventTools.AddPersistentListener(restart.onClick, hud.OnRestart);
        UnityEventTools.AddPersistentListener(menuBtn.onClick, hud.OnMenu);
        panel.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static GameObject MakeCanvas()
    {
        GameObject go = new GameObject("Canvas");
        Canvas c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler s = go.AddComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920, 1080);
        s.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return go;
    }

    static void MakeEventSystem()
    {
        GameObject go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
    }

    static Text MakeText(Transform parent, string name, string content, int size, Vector2 anchor,
                         Vector2 pos, Vector2 box, TextAnchor align)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Text t = go.AddComponent<Text>();
        t.font = font;
        t.text = content;
        t.fontSize = size;
        t.alignment = align;
        t.color = Color.white;
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = anchor;
        r.anchorMax = anchor;
        r.pivot = anchor;
        r.anchoredPosition = pos;
        r.sizeDelta = box;
        return t;
    }

    // Text that is translated by LocText
    static Text MakeLocText(Transform parent, string name, string key, int size, Vector2 anchor,
                            Vector2 pos, Vector2 box, TextAnchor align)
    {
        Text t = MakeText(parent, name, Loc.Get(key), size, anchor, pos, box, align);
        LocText lt = t.gameObject.AddComponent<LocText>();
        lt.key = key;
        return t;
    }

    static Image MakeImage(Transform parent, string name, Color color, Vector2 anchor, Vector2 pos, Vector2 box)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.sprite = white;
        img.color = color;
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = anchor;
        r.anchorMax = anchor;
        r.pivot = anchor;
        r.anchoredPosition = pos;
        r.sizeDelta = box;
        return img;
    }

    static Button MakeButton(Transform parent, string name, string label, Vector2 pos)
    {
        Image img = MakeImage(parent, name, new Color(0.25f, 0.3f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(420, 110));
        Button b = img.gameObject.AddComponent<Button>();
        MakeLocText(img.transform, "Label", label, 52, new Vector2(0.5f, 0.5f), Vector2.zero,
                 new Vector2(420, 110), TextAnchor.MiddleCenter);
        return b;
    }
}
