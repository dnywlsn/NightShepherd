using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

// Menu: NightShepherd -> Build Level1 Scene
// Builds a simple test scene so we do not have to place everything by hand.
public class SetupLevel1
{
    [MenuItem("NightShepherd/Build Level1 Scene")]
    public static void Build()
    {
        Directory.CreateDirectory("Assets/Art");
        Directory.CreateDirectory("Assets/Data");
        Directory.CreateDirectory("Assets/Scenes");

        // white square sprite
        string spritePath = "Assets/Art/white.png";
        if (!File.Exists(spritePath))
        {
            Texture2D tex = new Texture2D(32, 32);
            Color[] pixels = new Color[32 * 32];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            tex.SetPixels(pixels);
            File.WriteAllBytes(spritePath, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(spritePath);
            TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(spritePath);
            imp.textureType = TextureImporterType.Sprite;
            imp.spritePixelsPerUnit = 32;
            imp.SaveAndReimport();
        }
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);

        // enemy data assets
        EnemyData wolfData = MakeData("Assets/Data/WolfData.asset", "Wolf", 1.5f, 3f, 6f, 0.7f, 1.5f, 3.5f);
        EnemyData foxData = MakeData("Assets/Data/FoxData.asset", "Fox", 2f, 4.5f, 5f, 0.6f, 2f, 5f);

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // camera
        GameObject camObj = new GameObject("Main Camera");
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.backgroundColor = new Color(0.05f, 0.07f, 0.15f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        camObj.AddComponent<AudioListener>();
        camObj.tag = "MainCamera";
        camObj.transform.position = new Vector3(0, 0, -10);

        // game manager
        GameObject gm = new GameObject("GameManager");
        gm.AddComponent<GameManager>();

        // player
        GameObject player = Square("Player", sprite, new Color(0.9f, 0.8f, 0.3f), new Vector3(0, -3, 0), 1f);
        Rigidbody2D prb = player.AddComponent<Rigidbody2D>();
        prb.freezeRotation = true;
        player.AddComponent<CircleCollider2D>().radius = 0.5f;
        player.AddComponent<PlayerController>();
        player.AddComponent<Lantern>();

        // sheep
        for (int i = 0; i < 3; i++)
        {
            GameObject s = Square("Sheep" + (i + 1), sprite, Color.white, new Vector3(-2 + i * 2, 0, 0), 0.8f);
            s.AddComponent<CircleCollider2D>().radius = 0.4f;
            s.AddComponent<Sheep>();
        }

        // oil cans
        Vector3[] cans = { new Vector3(-5, -3, 0), new Vector3(5, 2, 0) };
        for (int i = 0; i < cans.Length; i++)
        {
            GameObject c = Square("OilCan" + (i + 1), sprite, new Color(0.9f, 0.5f, 0.1f), cans[i], 0.5f);
            CircleCollider2D col = c.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.5f;
            c.AddComponent<OilCan>();
        }

        // wolf
        GameObject wolf = Square("Wolf", sprite, new Color(0.5f, 0.5f, 0.55f), new Vector3(-6, 4, 0), 1f);
        SetupEnemy(wolf);
        Wolf w = wolf.AddComponent<Wolf>();
        w.data = wolfData;
        w.patrolPoints = MakePoints("WolfPoint", new Vector3(-6, 4, 0), new Vector3(6, 4, 0));

        // fox
        GameObject fox = Square("Fox", sprite, new Color(0.9f, 0.4f, 0.1f), new Vector3(6, -5, 0), 0.8f);
        SetupEnemy(fox);
        Fox f = fox.AddComponent<Fox>();
        f.data = foxData;
        f.patrolPoints = MakePoints("FoxPoint", new Vector3(6, -5, 0), new Vector3(-6, -5, 0));

        string scenePath = "Assets/Scenes/Level1.unity";
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), scenePath);
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[] { new EditorBuildSettingsScene(scenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Level1 scene built");
    }

    static GameObject Square(string name, Sprite sprite, Color color, Vector3 pos, float size)
    {
        GameObject g = new GameObject(name);
        SpriteRenderer sr = g.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        g.transform.position = pos;
        g.transform.localScale = new Vector3(size, size, 1);
        return g;
    }

    static void SetupEnemy(GameObject g)
    {
        Rigidbody2D rb = g.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        g.AddComponent<CircleCollider2D>().radius = 0.5f;
    }

    static Transform[] MakePoints(string name, Vector3 a, Vector3 b)
    {
        GameObject p1 = new GameObject(name + "1");
        p1.transform.position = a;
        GameObject p2 = new GameObject(name + "2");
        p2.transform.position = b;
        return new Transform[] { p1.transform, p2.transform };
    }

    static EnemyData MakeData(string path, string n, float patrol, float chase, float see, float attackR, float cooldown, float fear)
    {
        EnemyData d = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
        if (d == null)
        {
            d = ScriptableObject.CreateInstance<EnemyData>();
            AssetDatabase.CreateAsset(d, path);
        }
        d.enemyName = n;
        d.patrolSpeed = patrol;
        d.chaseSpeed = chase;
        d.seeRadius = see;
        d.attackRadius = attackR;
        d.attackCooldown = cooldown;
        d.fearSpeed = fear;
        EditorUtility.SetDirty(d);
        return d;
    }
}
