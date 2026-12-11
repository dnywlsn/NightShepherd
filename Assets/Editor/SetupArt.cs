using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Menu: NightShepherd/Apply Art To Levels
// Gives real sprites (drawn by tools/make_art.py) to the player, sheep, wolf, fox and oil cans,
// adds a grass ground, and puts an Eagle (a fast thief) into Level3.
public static class SetupArt
{
    [MenuItem("NightShepherd/Apply Art To Levels")]
    public static void Run()
    {
        string[] names = { "wolf", "fox", "eagle", "sheep", "player", "oilcan", "ground" };
        foreach (string n in names)
        {
            string p = "Assets/Sprites/" + n + ".png";
            AssetDatabase.ImportAsset(p);
            TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(p);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = (n == "ground") ? 64 : 170;   // 170 = animals look about 1.5 units big
            imp.wrapMode = (n == "ground") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            imp.filterMode = FilterMode.Bilinear;
            imp.mipmapEnabled = false;
            TextureImporterSettings ts = new TextureImporterSettings();
            imp.ReadTextureSettings(ts);
            ts.spriteMeshType = SpriteMeshType.FullRect;   // needed for the tiled ground
            imp.SetTextureSettings(ts);
            imp.SaveAndReimport();
        }

        EnemyData eagleData = MakeEagleData();

        for (int level = 1; level <= 3; level++)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Level" + level + ".unity");

            Set("Player", "player");
            Set("Wolf", "wolf");
            Set("Fox", "fox");
            for (int i = 1; i <= 3; i++) Set("Sheep" + i, "sheep");
            for (int i = 1; i <= 2; i++) Set("OilCan" + i, "oilcan");

            Camera cam = Camera.main;
            if (cam != null) cam.backgroundColor = new Color(0.08f, 0.16f, 0.14f);

            if (GameObject.Find("Ground") == null)
            {
                GameObject g = new GameObject("Ground");
                SpriteRenderer sr = g.AddComponent<SpriteRenderer>();
                sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ground.png");
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = new Vector2(48, 48);
                sr.sortingOrder = -10;
            }

            if (level == 3 && GameObject.Find("Eagle") == null)
            {
                GameObject fox = GameObject.Find("Fox");
                GameObject eagle = Object.Instantiate(fox);
                eagle.name = "Eagle";
                eagle.transform.position = new Vector3(-5f, 5f, 0f);
                eagle.transform.localScale = new Vector3(1.4f, 1.4f, 1f);
                eagle.GetComponent<Fox>().data = eagleData;
                eagle.GetComponent<SpriteRenderer>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/eagle.png");
                eagle.GetComponent<SpriteRenderer>().sortingOrder = 5;
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
        }
        Debug.Log("Art applied to 3 levels");
    }

    static void Set(string objName, string sprite)
    {
        GameObject go = GameObject.Find(objName);
        if (go == null) return;
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/" + sprite + ".png");
        sr.color = Color.white;
        sr.sortingOrder = 1;
    }

    static EnemyData MakeEagleData()
    {
        string path = "Assets/Data/EagleData.asset";
        EnemyData d = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
        if (d == null)
        {
            d = ScriptableObject.CreateInstance<EnemyData>();
            AssetDatabase.CreateAsset(d, path);
        }
        d.enemyName = "Eagle";
        d.patrolSpeed = 2f;
        d.chaseSpeed = 3.6f;
        d.seeRadius = 7f;
        d.attackRadius = 0.8f;
        d.attackCooldown = 2f;
        d.fearSpeed = 4f;
        EditorUtility.SetDirty(d);
        AssetDatabase.SaveAssets();
        return d;
    }
}
