using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Main menu buttons. Buttons call these methods.
public class MainMenu : MonoBehaviour
{
    public Text soundLabel;

    void OnEnable()
    {
        RefreshSound();
        Loc.OnChanged += RefreshSound;
    }

    void OnDisable()
    {
        Loc.OnChanged -= RefreshSound;
    }

    // Play continues from the highest unlocked level
    public void Play()
    {
        AudioManager.PlayClick();

        int level = SaveData.Unlocked;

        while (level > 1 &&
               !Application.CanStreamedLevelBeLoaded("Level" + level))
        {
            level--;
        }

        SceneManager.LoadScene("Level" + level);
    }

    // language button: English -> Russian -> Kazakh
    public void NextLanguage()
    {
        AudioManager.PlayClick();
        Loc.Next();
    }

    // sound on / off, saved
    public void ToggleSound()
    {
        SaveData.SetSound(!SaveData.SoundOn);
        AudioManager.PlayClick();
        RefreshSound();
    }

    void RefreshSound()
    {
        if (soundLabel != null)
        {
            soundLabel.text = Loc.Get(SaveData.SoundOn ? "sound_on" : "sound_off");
        }
    }

    public void Quit()
    {
        Application.Quit();
    }
}
