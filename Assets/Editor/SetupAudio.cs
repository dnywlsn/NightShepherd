using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Menu: NightShepherd -> Add Audio To Scenes
// Puts an AudioManager into MainMenu and Level1 and connects the sound files from Assets/Audio.
public class SetupAudio
{
    [MenuItem("NightShepherd/Add Audio To Scenes")]
    public static void Build()
    {
        AddTo("Assets/Scenes/MainMenu.unity");
        AddTo("Assets/Scenes/Level1.unity");
        Debug.Log("Audio added to the scenes.");
    }

    static void AddTo(string scenePath)
    {
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(scenePath);

        // the camera needs an AudioListener, otherwise nothing can be heard
        Camera cam = Object.FindFirstObjectByType<Camera>();
        if (cam != null && cam.GetComponent<AudioListener>() == null)
        {
            cam.gameObject.AddComponent<AudioListener>();
        }

        GameObject old = GameObject.Find("AudioManager");
        if (old != null) Object.DestroyImmediate(old);

        GameObject go = new GameObject("AudioManager");
        AudioManager am = go.AddComponent<AudioManager>();
        am.sheepLost = Load("sheep_lost");
        am.oilPickup = Load("oil_pickup");
        am.click = Load("click");
        am.win = Load("win");
        am.lose = Load("lose");
        am.nightMusic = Load("night_music");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static AudioClip Load(string name)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/" + name + ".wav");
    }
}
