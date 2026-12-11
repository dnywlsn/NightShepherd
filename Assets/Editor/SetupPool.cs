using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

// Menu: NightShepherd -> Add Effect Pool To Level1
// Makes the Puff prefab and puts an EffectPool into Level1.
public class SetupPool
{
    [MenuItem("NightShepherd/Add Effect Pool To Level1")]
    public static void Build()
    {
        Directory.CreateDirectory("Assets/Prefabs");

        // Puff prefab: a small white square
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/white.png");
        GameObject puff = new GameObject("Puff");
        SpriteRenderer sr = puff.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = new Color(1f, 0.9f, 0.6f, 1f);
        sr.sortingOrder = 5;
        puff.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
        puff.AddComponent<Puff>();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(puff, "Assets/Prefabs/Puff.prefab");
        Object.DestroyImmediate(puff);

        // pool object in the scene
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Level1.unity");
        GameObject old = GameObject.Find("EffectPool");
        if (old != null) Object.DestroyImmediate(old);

        GameObject go = new GameObject("EffectPool");
        EffectPool pool = go.AddComponent<EffectPool>();
        pool.prefab = prefab;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Effect pool added to Level1.");
    }
}
