using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

// Menu: NightShepherd/Design Pass
// New look: grass ground, trees, bushes, rocks, flowers, fireflies, rounded buttons,
// panels, a nicer font, a vignette and the logo in the main menu.
public static class SetupDesign
{
    static Font font;
    static Sprite sButton, sPanel, sBar, sBarFill, sVignette, sLogo, sSpark;
    static Sprite[] trees, rocks, smallProps, flowers, tufts, bushes;

    [MenuItem("NightShepherd/Design Pass")]
    public static void Run()
    {
        font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/Marmelad-Regular.ttf");

        // pixels per unit (bigger number = smaller picture in the world)
        Import("tree_round", 130, 0);
        Import("tree_pine", 130, 0);
        Import("bush", 140, 0);
        Import("rock1", 150, 0);
        Import("rock2", 150, 0);
        Import("stump", 150, 0);
        Import("hay", 140, 0);
        Import("log", 140, 0);
        Import("flowers1", 150, 0);
        Import("flowers2", 150, 0);
        Import("flowers3", 150, 0);
        Import("flowers4", 150, 0);
        Import("tuft", 150, 0);
        Import("mushroom", 200, 0);
        Import("spark", 100, 0);
        Import("vignette", 100, 0);
        Import("logo", 100, 0);
        Import("ui_button", 100, 48);
        Import("ui_panel", 100, 40);
        Import("ui_bar", 100, 22);
        Import("ui_bar_fill", 100, 18);
        SetIcon();

        sButton = Load("ui_button");
        sPanel = Load("ui_panel");
        sBar = Load("ui_bar");
        sBarFill = Load("ui_bar_fill");
        sVignette = Load("vignette");
        sLogo = Load("logo");
        sSpark = Load("spark");

        trees = new Sprite[] { Load("tree_round"), Load("tree_pine") };
        bushes = new Sprite[] { Load("bush") };
        rocks = new Sprite[] { Load("rock1"), Load("rock2") };
        smallProps = new Sprite[] { Load("stump"), Load("hay"), Load("log") };
        flowers = new Sprite[] { Load("flowers1"), Load("flowers2"), Load("flowers3"), Load("flowers4") };
        tufts = new Sprite[] { Load("tuft"), Load("mushroom") };

        for (int level = 1; level <= 3; level++)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Level" + level + ".unity");
            DesignScene(level, false);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
        }

        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        DesignScene(0, true);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();

        EditorSceneManager.OpenScene("Assets/Scenes/Level1.unity");
        Debug.Log("Design pass done");
    }

    // the app icon on the phone
    static void SetIcon()
    {
        string p = "Assets/Sprites/app_icon.png";
        AssetDatabase.ImportAsset(p);
        TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(p);
        imp.textureType = TextureImporterType.Default;
        imp.isReadable = false;
        imp.mipmapEnabled = false;
        imp.SaveAndReimport();

        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
        UnityEditor.Build.NamedBuildTarget target = UnityEditor.Build.NamedBuildTarget.Android;
        int count = PlayerSettings.GetIcons(target, IconKind.Application).Length;
        Texture2D[] icons = new Texture2D[count];
        for (int i = 0; i < count; i++) icons[i] = icon;
        PlayerSettings.SetIcons(target, icons, IconKind.Application);
        PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new Texture2D[] { icon }, IconKind.Application);
    }

    static Sprite Load(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/" + name + ".png");
    }

    static void Import(string name, float ppu, float border)
    {
        string p = "Assets/Sprites/" + name + ".png";
        AssetDatabase.ImportAsset(p);
        TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(p);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = ppu;
        imp.wrapMode = TextureWrapMode.Clamp;
        imp.filterMode = FilterMode.Bilinear;
        imp.mipmapEnabled = false;
        imp.spriteBorder = new Vector4(border, border, border, border);
        imp.SaveAndReimport();
    }

    // ---------------------------------------------------------------- scene

    static void DesignScene(int level, bool menu)
    {
        RemoveByName("Decor");
        RemoveByName("Fireflies");

        Random.InitState(100 + level);

        GameObject decor = new GameObject("Decor");
        Scatter(decor.transform, menu);

        GameObject ff = new GameObject("Fireflies");
        Fireflies f = ff.AddComponent<Fireflies>();
        f.sprite = sSpark;
        f.count = menu ? 22 : 16;

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.backgroundColor = new Color(0.1f, 0.22f, 0.12f);
            if (!menu && cam.GetComponent<CameraShake>() == null) cam.gameObject.AddComponent<CameraShake>();
        }

        // oil cans breathe, so they are easy to see
        foreach (OilCan oc in Object.FindObjectsByType<OilCan>(FindObjectsSortMode.None))
        {
            if (oc.GetComponent<Sway>() == null)
            {
                Sway w = oc.gameObject.AddComponent<Sway>();
                w.angle = 8f;
                w.speed = 2.5f;
                w.breathe = 0.08f;
            }
        }

        GameObject canvasObj = GameObject.Find("Canvas");
        if (canvasObj == null) return;
        Transform canvas = canvasObj.transform;

        // font everywhere
        foreach (Text t in canvas.GetComponentsInChildren<Text>(true))
        {
            t.font = font;
        }

        // buttons
        foreach (Button b in canvas.GetComponentsInChildren<Button>(true))
        {
            Image img = b.GetComponent<Image>();
            if (img == null) continue;
            img.sprite = sButton;
            img.type = Image.Type.Sliced;
            img.color = ButtonColor(b.gameObject.name);
            img.raycastTarget = true;

            if (b.GetComponent<ButtonFx>() == null)
            {
                ButtonFx fx = b.gameObject.AddComponent<ButtonFx>();
                fx.pulse = b.gameObject.name == "PlayButton" || b.gameObject.name == "NextButton" || b.gameObject.name == "AdButton";
            }
        }

        // windows jump in when they appear
        foreach (Transform t in canvas.GetComponentsInChildren<Transform>(true))
        {
            string n = t.gameObject.name;
            if (n == "EndPanel" || n == "LevelsPanel" || n == "ResetPanel" || n == "HintPanel")
            {
                if (t.GetComponent<PopIn>() == null) t.gameObject.AddComponent<PopIn>();
            }
            if (n == "SheepIcon" || n == "OilIcon")
            {
                if (t.GetComponent<Bob>() == null)
                {
                    Bob bob = t.gameObject.AddComponent<Bob>();
                    bob.height = 3f;
                    bob.speed = 2.5f;
                    bob.pulse = 0.06f;
                }
            }
        }

        // lantern flicker
        GameObject night = GameObject.Find("NightOverlay");
        if (night != null && night.GetComponent<LanternFlicker>() == null)
        {
            LanternFlicker lf = night.AddComponent<LanternFlicker>();
            Transform gl = night.transform.Find("Glow");
            if (gl != null) lf.glow = gl.GetComponent<SpriteRenderer>();
        }

        // panels
        foreach (Image img in canvas.GetComponentsInChildren<Image>(true))
        {
            string n = img.gameObject.name;
            if (n == "HudPanelLeft" || n == "HudPanelRight" || n == "HintPanel" || n == "LevelsPanel" || n == "ResetPanel")
            {
                img.sprite = sPanel;
                img.type = Image.Type.Sliced;
                img.color = Color.white;
            }
            if (n == "OilBack")
            {
                img.sprite = sBar;
                img.type = Image.Type.Sliced;
                img.color = Color.white;
            }
            if (n == "OilFill")
            {
                img.sprite = sBarFill;
                img.type = Image.Type.Filled;
                img.fillMethod = Image.FillMethod.Horizontal;
                img.fillOrigin = 0;
            }
        }

        // dark card behind the win / lose buttons
        Transform endPanel = canvas.Find("EndPanel");
        if (endPanel != null)
        {
            RemoveChild(endPanel, "Card");
            GameObject card = new GameObject("Card");
            card.transform.SetParent(endPanel, false);
            Image ci = card.AddComponent<Image>();
            ci.sprite = sPanel;
            ci.type = Image.Type.Sliced;
            ci.raycastTarget = false;
            RectTransform cr = card.GetComponent<RectTransform>();
            cr.anchorMin = new Vector2(0.5f, 0.5f);
            cr.anchorMax = new Vector2(0.5f, 0.5f);
            cr.pivot = new Vector2(0.5f, 0.5f);
            cr.anchoredPosition = new Vector2(0, -40);
            cr.sizeDelta = new Vector2(760, 700);
            card.transform.SetAsFirstSibling();
        }

        if (!menu) AddFunStuff(canvas);

        // vignette: dark edges, the touch goes through it
        RemoveChild(canvas, "Vignette");
        GameObject v = new GameObject("Vignette");
        v.transform.SetParent(canvas, false);
        Image vi = v.AddComponent<Image>();
        vi.sprite = sVignette;
        vi.raycastTarget = false;
        RectTransform vr = v.GetComponent<RectTransform>();
        vr.anchorMin = Vector2.zero;
        vr.anchorMax = Vector2.one;
        vr.offsetMin = Vector2.zero;
        vr.offsetMax = Vector2.zero;
        v.transform.SetSiblingIndex(menu ? 0 : 1);

        // red / yellow flash layer (the last child, but touches go through it)
        if (!menu)
        {
            RemoveChild(canvas, "ScreenFlash");
            GameObject sf = new GameObject("ScreenFlash");
            sf.transform.SetParent(canvas, false);
            Image sfi = sf.AddComponent<Image>();
            sfi.color = new Color(1f, 0.1f, 0.1f, 0f);
            sf.AddComponent<ScreenFlash>();
            RectTransform sr = sf.GetComponent<RectTransform>();
            sr.anchorMin = Vector2.zero;
            sr.anchorMax = Vector2.one;
            sr.offsetMin = Vector2.zero;
            sr.offsetMax = Vector2.zero;
            sf.transform.SetSiblingIndex(2);
        }

        if (menu) LogoForMenu(canvas);

        if (!menu) LevelTheme(level, canvas);
    }

    // Each level has its own look: meadow (1), fog (2), storm (3)
    static void LevelTheme(int level, Transform canvas)
    {
        Color ground = Color.white;
        Color dark = Color.black;
        if (level == 2) { ground = new Color(0.7f, 0.85f, 1f); dark = new Color(0.02f, 0.08f, 0.15f); }
        if (level == 3) { ground = new Color(0.75f, 0.6f, 0.9f); dark = new Color(0.1f, 0f, 0.18f); }

        GameObject g = GameObject.Find("Ground");
        if (g != null)
        {
            SpriteRenderer gr = g.GetComponent<SpriteRenderer>();
            if (gr != null) gr.color = ground;
        }

        GameObject night = GameObject.Find("NightOverlay");
        if (night != null)
        {
            NightOverlay no = night.GetComponent<NightOverlay>();
            if (no != null && no.darkness != null)
            {
                Color c = dark;
                c.a = no.darkness.color.a;
                no.darkness.color = c;
            }
        }

        RemoveChild(canvas, "Mist");
        RemoveByName("StormLightning");
        if (level == 2)
        {
            GameObject m = new GameObject("Mist");
            m.transform.SetParent(canvas, false);
            Image mi = m.AddComponent<Image>();
            mi.color = new Color(0.8f, 0.9f, 1f, 0.2f);
            mi.raycastTarget = false;
            RectTransform mr = m.GetComponent<RectTransform>();
            mr.anchorMin = Vector2.zero;
            mr.anchorMax = Vector2.one;
            mr.offsetMin = Vector2.zero;
            mr.offsetMax = Vector2.zero;
            m.transform.SetSiblingIndex(2);
        }
        if (level == 3)
        {
            GameObject l = new GameObject("StormLightning");
            l.AddComponent<Lightning>();
        }
    }

    // Flash button, extra wolves and new oil cans (only in the levels)
    static void AddFunStuff(Transform canvas)
    {
        RemoveChild(canvas, "FlashButton");
        GameObject fb = new GameObject("FlashButton");
        fb.transform.SetParent(canvas, false);
        Image fi = fb.AddComponent<Image>();
        fi.sprite = sButton;
        fi.type = Image.Type.Sliced;
        fi.color = new Color(0.75f, 0.6f, 1f);
        Button btn = fb.AddComponent<Button>();
        fb.AddComponent<ButtonFx>();
        RectTransform fr = fb.GetComponent<RectTransform>();
        fr.anchorMin = new Vector2(1f, 0f);
        fr.anchorMax = new Vector2(1f, 0f);
        fr.pivot = new Vector2(1f, 0f);
        fr.anchoredPosition = new Vector2(-40, 50);
        fr.sizeDelta = new Vector2(340, 150);

        GameObject lb = new GameObject("Label");
        lb.transform.SetParent(fb.transform, false);
        Text lt = lb.AddComponent<Text>();
        lt.font = font;
        lt.fontSize = 48;
        lt.alignment = TextAnchor.MiddleCenter;
        lt.color = Color.white;
        lt.raycastTarget = false;
        Outline o = lb.AddComponent<Outline>();
        o.effectColor = new Color(0, 0, 0, 0.85f);
        o.effectDistance = new Vector2(2, -2);
        RectTransform lr = lb.GetComponent<RectTransform>();
        lr.anchorMin = Vector2.zero;
        lr.anchorMax = Vector2.one;
        lr.offsetMin = new Vector2(0, 10);
        lr.offsetMax = Vector2.zero;

        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            LanternFlash old = player.GetComponent<LanternFlash>();
            if (old != null) Object.DestroyImmediate(old);
            LanternFlash lf = player.AddComponent<LanternFlash>();
            lf.button = btn;
            lf.label = lt;
            lf.ringSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ring.png");
        }

        GameObject gm = GameObject.Find("GameManager");
        if (gm != null)
        {
            if (gm.GetComponent<WolfWave>() == null) gm.AddComponent<WolfWave>();
            if (gm.GetComponent<OilSpawner>() == null) gm.AddComponent<OilSpawner>();
        }

        // the hint has one more line now
        Transform hint = canvas.Find("HintPanel");
        if (hint != null) hint.GetComponent<RectTransform>().sizeDelta = new Vector2(1500, 300);
    }

    static Color ButtonColor(string n)
    {
        if (n == "PlayButton" || n == "NextButton" || n == "YesButton") return new Color(0.45f, 0.9f, 0.5f);
        if (n == "AdButton") return new Color(1f, 0.8f, 0.3f);
        if (n == "RestartButton") return new Color(0.5f, 0.7f, 1f);
        if (n == "QuitButton" || n == "NoButton" || n == "ResetButton") return new Color(1f, 0.55f, 0.5f);
        if (n.StartsWith("Level")) return new Color(0.55f, 0.75f, 1f);
        return new Color(0.75f, 0.8f, 0.95f);
    }

    static void LogoForMenu(Transform canvas)
    {
        GameObject title = GameObject.Find("Title");
        if (title != null) title.SetActive(false);

        RemoveChild(canvas, "Logo");
        GameObject go = new GameObject("Logo");
        go.transform.SetParent(canvas, false);
        Image img = go.AddComponent<Image>();
        img.sprite = sLogo;
        img.preserveAspect = true;
        img.raycastTarget = false;
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 1f);
        r.anchorMax = new Vector2(0.5f, 1f);
        r.pivot = new Vector2(0.5f, 1f);
        r.anchoredPosition = new Vector2(0, -30);
        r.sizeDelta = new Vector2(760, 228);
        go.transform.SetSiblingIndex(1);   // behind the windows and buttons
        Bob b = go.AddComponent<Bob>();
        b.height = 10f;
        b.speed = 1.6f;
        b.pulse = 0.015f;
    }

    // ---------------------------------------------------------------- decor

    static void Scatter(Transform root, bool menu)
    {
        // trees only at the edges, so they never hide the animals
        for (float x = -14f; x <= 14f; x += 2.7f)
        {
            Prop(root, trees, x + Random.Range(-0.5f, 0.5f), 6.6f + Random.Range(-0.4f, 0.6f), 4, 0.9f, 1.3f);
            Prop(root, trees, x + Random.Range(-0.5f, 0.5f), -6.7f + Random.Range(-0.6f, 0.4f), 4, 0.9f, 1.3f);
        }
        for (float y = -4.2f; y <= 4.2f; y += 3.0f)
        {
            Prop(root, trees, -11.8f + Random.Range(-0.6f, 0.6f), y + Random.Range(-0.4f, 0.4f), 4, 0.9f, 1.3f);
            Prop(root, trees, 11.8f + Random.Range(-0.6f, 0.6f), y + Random.Range(-0.4f, 0.4f), 4, 0.9f, 1.3f);
        }

        // bushes, rocks, stump, hay, log near the edges
        for (int i = 0; i < 7; i++) Prop(root, bushes, EdgeX(), EdgeY(), 3, 0.9f, 1.2f);
        for (int i = 0; i < 5; i++) Prop(root, rocks, EdgeX(), EdgeY(), -6, 0.8f, 1.2f);
        for (int i = 0; i < 4; i++) Prop(root, smallProps, EdgeX(), EdgeY(), -6, 0.9f, 1.1f);

        // flowers, grass tufts and mushrooms all over the grass
        for (int i = 0; i < 26; i++) Prop(root, flowers, Random.Range(-12f, 12f), Random.Range(-6.5f, 6.5f), -8, 0.8f, 1.2f);
        for (int i = 0; i < 40; i++) Prop(root, tufts, Random.Range(-12f, 12f), Random.Range(-6.5f, 6.5f), -8, 0.8f, 1.3f);
    }

    static float EdgeX()
    {
        float x = Random.Range(7.5f, 12.5f);
        return Random.value < 0.5f ? -x : x;
    }

    static float EdgeY()
    {
        float y = Random.Range(3.8f, 6f);
        return Random.value < 0.5f ? -y : y;
    }

    static void Prop(Transform root, Sprite[] list, float x, float y, int order, float minScale, float maxScale)
    {
        Sprite s = list[Random.Range(0, list.Length)];
        GameObject go = new GameObject(s.name);
        go.transform.SetParent(root, false);
        go.transform.position = new Vector3(x, y, 0f);
        float sc = Random.Range(minScale, maxScale);
        go.transform.localScale = new Vector3(sc, sc, 1f);
        if (order < 0) go.transform.rotation = Quaternion.Euler(0, 0, Random.Range(-20f, 20f));
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = order;

        string n = s.name;
        if (n.StartsWith("tree")) { Sway w = go.AddComponent<Sway>(); w.angle = 2f; w.speed = 0.8f; w.breathe = 0.015f; }
        else if (n == "bush") { Sway w = go.AddComponent<Sway>(); w.angle = 3f; w.speed = 1.1f; w.breathe = 0.02f; }
        else if (n == "tuft" || n.StartsWith("flowers")) { Sway w = go.AddComponent<Sway>(); w.angle = 6f; w.speed = 1.6f; w.breathe = 0.04f; }
    }

    // ---------------------------------------------------------------- small helpers

    static void RemoveByName(string name)
    {
        GameObject go = GameObject.Find(name);
        while (go != null)
        {
            Object.DestroyImmediate(go);
            go = GameObject.Find(name);
        }
    }

    static void RemoveChild(Transform parent, string name)
    {
        Transform c = parent.Find(name);
        while (c != null)
        {
            Object.DestroyImmediate(c.gameObject);
            c = parent.Find(name);
        }
    }
}
