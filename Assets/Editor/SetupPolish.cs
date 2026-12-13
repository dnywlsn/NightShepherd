using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

// Menu: NightShepherd/Polish Look
// Adds to Level1-3 and to the main menu: night + lantern light, shadows, animal animations,
// a touch joystick, a nicer HUD and the "how to play" hint.
public static class SetupPolish
{
    static Font font;
    static Sprite white, circle, ring, darkSp, glowSp, sheepSp, oilSp, wolfSp, foxSp, playerSp;

    [MenuItem("NightShepherd/Polish Look")]
    public static void Run()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        ImportSprite("darkness", 100);
        ImportSprite("glow", 100);
        ImportSprite("circle", 85);
        ImportSprite("ring", 85);

        white = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/white.png");
        circle = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/circle.png");
        ring = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ring.png");
        darkSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/darkness.png");
        glowSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/glow.png");
        sheepSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/sheep.png");
        oilSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/oilcan.png");
        wolfSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/wolf.png");
        foxSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/fox.png");
        playerSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/player.png");

        for (int level = 1; level <= 3; level++)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Level" + level + ".unity");
            PolishLevel();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
        }

        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        PolishMenu();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();

        EditorSceneManager.OpenScene("Assets/Scenes/Level1.unity");
        Debug.Log("Polish applied to 3 levels and the menu");
    }

    static void ImportSprite(string name, float ppu)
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
        imp.SaveAndReimport();
    }

    // ---------------------------------------------------------------- levels

    static void PolishLevel()
    {
        RemoveByName("NightOverlay");

        MakeNightOverlay(null, 3f);

        // shadows and animations
        AnimalSetup("Player", false, true, 0f);
        AnimalSetup("Wolf", true, true, 0f);
        AnimalSetup("Fox", true, true, 0f);
        AnimalSetup("Eagle", true, true, 0f);
        for (int i = 1; i <= 3; i++) AnimalSetup("Sheep" + i, false, true, 0.03f);
        for (int i = 1; i <= 2; i++) AnimalSetup("OilCan" + i, false, false, 0.06f);

        GameObject canvasObj = GameObject.Find("Canvas");
        if (canvasObj == null) return;
        Transform canvas = canvasObj.transform;

        RemoveChild(canvas, "JoystickArea");
        RemoveChild(canvas, "HudPanelLeft");
        RemoveChild(canvas, "HudPanelRight");
        RemoveChild(canvas, "SheepIcon");
        RemoveChild(canvas, "OilIcon");
        RemoveChild(canvas, "HintPanel");

        // HUD panels behind the texts
        Image left = MakeImage(canvas, "HudPanelLeft", new Color(0.03f, 0.05f, 0.12f, 0.6f), new Vector2(0, 1),
                               new Vector2(20, -20), new Vector2(620, 190));
        Image right = MakeImage(canvas, "HudPanelRight", new Color(0.03f, 0.05f, 0.12f, 0.6f), new Vector2(1, 1),
                                new Vector2(-20, -20), new Vector2(620, 150));

        // icons
        Image sheepIcon = MakeImage(canvas, "SheepIcon", Color.white, new Vector2(0, 1), new Vector2(40, -100), new Vector2(80, 80));
        sheepIcon.sprite = sheepSp;
        sheepIcon.preserveAspect = true;
        Image oilIcon = MakeImage(canvas, "OilIcon", Color.white, new Vector2(1, 1), new Vector2(-480, -26), new Vector2(80, 80));
        oilIcon.sprite = oilSp;
        oilIcon.preserveAspect = true;

        Transform sheepText = canvas.Find("SheepText");
        if (sheepText != null) sheepText.GetComponent<RectTransform>().anchoredPosition = new Vector2(140, -108);

        // joystick: first child of the Canvas, so every button is above it
        GameObject area = new GameObject("JoystickArea");
        area.transform.SetParent(canvas, false);
        Image areaImg = area.AddComponent<Image>();
        areaImg.color = new Color(1, 1, 1, 0f);
        RectTransform ar = area.GetComponent<RectTransform>();
        ar.anchorMin = Vector2.zero;
        ar.anchorMax = Vector2.one;
        ar.offsetMin = Vector2.zero;
        ar.offsetMax = Vector2.zero;

        Image joyBase = MakeImage(area.transform, "Base", new Color(1, 1, 1, 0.55f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(280, 280));
        joyBase.sprite = ring;
        joyBase.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        Image joyFill = MakeImage(joyBase.transform, "Fill", new Color(1, 1, 1, 0.10f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(260, 260));
        joyFill.sprite = circle;
        joyFill.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        Image knob = MakeImage(area.transform, "Knob", new Color(1f, 0.85f, 0.45f, 0.8f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(120, 120));
        knob.sprite = circle;
        knob.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        joyBase.transform.SetParent(area.transform, false);
        joyBase.rectTransform.anchoredPosition = Vector2.zero;

        VirtualJoystick joy = area.AddComponent<VirtualJoystick>();
        joy.baseImage = joyBase.rectTransform;
        joy.knob = knob.rectTransform;
        joy.radius = 130f;
        joyBase.gameObject.SetActive(false);
        knob.gameObject.SetActive(false);
        area.transform.SetAsFirstSibling();

        // the hint at the start of the level
        Image hint = MakeImage(canvas, "HintPanel", new Color(0.03f, 0.05f, 0.12f, 0.75f), new Vector2(0.5f, 1f),
                               new Vector2(0, -230), new Vector2(1500, 230));
        hint.rectTransform.pivot = new Vector2(0.5f, 1f);
        hint.gameObject.AddComponent<CanvasGroup>();
        hint.gameObject.AddComponent<HintUI>();
        Text hintText = MakeText(hint.transform, "HintText", "", 40, TextAnchor.MiddleCenter);
        RectTransform hr = hintText.rectTransform;
        hr.anchorMin = Vector2.zero;
        hr.anchorMax = Vector2.one;
        hr.offsetMin = new Vector2(30, 20);
        hr.offsetMax = new Vector2(-30, -20);
        LocText lt = hintText.gameObject.AddComponent<LocText>();
        lt.key = "hint";
        hintText.text = Loc.Get("hint");

        // text outlines, and the touch must go through everything that is not a button
        foreach (Text t in canvas.GetComponentsInChildren<Text>(true))
        {
            if (t.GetComponent<Outline>() == null)
            {
                Outline o = t.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(0, 0, 0, 0.85f);
                o.effectDistance = new Vector2(2, -2);
            }
        }
        foreach (Graphic g in canvas.GetComponentsInChildren<Graphic>(true))
        {
            if (g.gameObject == area) continue;
            if (g.GetComponentInParent<Button>(true) != null) continue;
            g.raycastTarget = false;
        }

        // order inside the Canvas: joystick, panels, icons, then the rest
        area.transform.SetAsFirstSibling();
        left.transform.SetSiblingIndex(1);
        right.transform.SetSiblingIndex(2);
    }

    static void MakeNightOverlay(Transform follow, float radius)
    {
        GameObject root = new GameObject("NightOverlay");
        NightOverlay n = root.AddComponent<NightOverlay>();

        GameObject g = new GameObject("Glow");
        g.transform.SetParent(root.transform, false);
        SpriteRenderer gs = g.AddComponent<SpriteRenderer>();
        gs.sprite = glowSp;
        gs.sortingOrder = -5;

        GameObject d = new GameObject("Darkness");
        d.transform.SetParent(root.transform, false);
        SpriteRenderer ds = d.AddComponent<SpriteRenderer>();
        ds.sprite = darkSp;
        ds.sortingOrder = 50;
        ds.color = new Color(1f, 1f, 1f, 0.8f);   // a bit lighter, so enemies can still be seen

        n.glow = gs;
        n.darkness = ds;
        n.follow = follow;
        n.fixedRadius = radius;
    }

    static void AnimalSetup(string objName, bool rotate, bool wobble, float pulse)
    {
        GameObject go = GameObject.Find(objName);
        if (go == null) return;

        RemoveChild(go.transform, "Shadow");
        WalkAnim old = go.GetComponent<WalkAnim>();
        if (old != null) Object.DestroyImmediate(old);

        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        GameObject sh = new GameObject("Shadow");
        sh.transform.SetParent(go.transform, false);
        sh.transform.localPosition = new Vector3(0.07f, -0.1f, 0f);
        sh.transform.localScale = new Vector3(0.8f, 0.55f, 1f);
        SpriteRenderer ss = sh.AddComponent<SpriteRenderer>();
        ss.sprite = circle;
        ss.color = new Color(0, 0, 0, 0.35f);
        ss.sortingOrder = (sr != null ? sr.sortingOrder : 1) - 1;

        WalkAnim w = go.AddComponent<WalkAnim>();
        w.rotateToMove = rotate;
        w.wobble = wobble;
        w.idlePulse = pulse;
    }

    // ---------------------------------------------------------------- main menu

    static void PolishMenu()
    {
        RemoveByName("Scenery");
        RemoveByName("NightOverlay");

        GameObject root = new GameObject("Scenery");

        GameObject g = new GameObject("Ground");
        g.transform.SetParent(root.transform, false);
        SpriteRenderer gr = g.AddComponent<SpriteRenderer>();
        gr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ground.png");
        gr.drawMode = SpriteDrawMode.Tiled;
        gr.size = new Vector2(48, 48);
        gr.sortingOrder = -10;

        Vector3 shepherdPos = new Vector3(-5f, -1.4f, 0f);
        Transform shepherd = Put(root.transform, "Shepherd", playerSp, shepherdPos, 0f, 1.2f, 0f);
        Put(root.transform, "Sheep1", sheepSp, new Vector3(-6.3f, -2.3f, 0f), 15f, 1.1f, 0.03f);
        Put(root.transform, "Sheep2", sheepSp, new Vector3(-3.7f, -2.4f, 0f), -10f, 1.1f, 0.03f);
        Put(root.transform, "Sheep3", sheepSp, new Vector3(-5.2f, -3.2f, 0f), 5f, 1.1f, 0.03f);
        Put(root.transform, "Wolf", wolfSp, new Vector3(5.3f, -1.2f, 0f), 90f, 1.3f, 0.03f);
        Put(root.transform, "Fox", foxSp, new Vector3(6.6f, -3.1f, 0f), 80f, 1.1f, 0.03f);

        MakeNightOverlay(shepherd, 3.4f);

        GameObject title = GameObject.Find("Title");
        if (title != null)
        {
            Text t = title.GetComponent<Text>();
            t.color = new Color(1f, 0.82f, 0.35f);
            t.fontStyle = FontStyle.Bold;
            if (title.GetComponent<Outline>() == null)
            {
                Outline o = title.AddComponent<Outline>();
                o.effectColor = new Color(0.1f, 0.05f, 0, 0.9f);
                o.effectDistance = new Vector2(4, -4);
            }
        }

        GameObject canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            foreach (Text t in canvas.GetComponentsInChildren<Text>(true))
            {
                if (t.GetComponent<Outline>() == null)
                {
                    Outline o = t.gameObject.AddComponent<Outline>();
                    o.effectColor = new Color(0, 0, 0, 0.85f);
                    o.effectDistance = new Vector2(2, -2);
                }
            }
            foreach (Image img in canvas.GetComponentsInChildren<Image>(true))
            {
                if (img.GetComponent<Button>() != null) img.color = new Color(0.17f, 0.22f, 0.42f, 0.95f);
            }
        }

        Camera cam = Camera.main;
        if (cam != null) cam.backgroundColor = new Color(0.08f, 0.16f, 0.14f);
    }

    static Transform Put(Transform parent, string name, Sprite sprite, Vector3 pos, float angle, float scale, float pulse)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(0, 0, angle);
        go.transform.localScale = new Vector3(scale, scale, 1f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 1;

        GameObject sh = new GameObject("Shadow");
        sh.transform.SetParent(go.transform, false);
        sh.transform.localPosition = new Vector3(0.07f, -0.1f, 0f);
        sh.transform.localScale = new Vector3(0.8f, 0.55f, 1f);
        SpriteRenderer ss = sh.AddComponent<SpriteRenderer>();
        ss.sprite = circle;
        ss.color = new Color(0, 0, 0, 0.35f);
        ss.sortingOrder = 0;

        WalkAnim w = go.AddComponent<WalkAnim>();
        w.rotateToMove = false;
        w.wobble = false;
        w.idlePulse = pulse == 0f ? 0.02f : pulse;
        return go.transform;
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

    static Text MakeText(Transform parent, string name, string content, int size, TextAnchor align)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Text t = go.AddComponent<Text>();
        t.font = font;
        t.text = content;
        t.fontSize = size;
        t.alignment = align;
        t.color = Color.white;
        return t;
    }
}
