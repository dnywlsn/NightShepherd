using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public Text soundLabel;

    // Level selection
    public GameObject levelsPanel;
    public Button level1Button;
    public Button level2Button;
    public Button level3Button;

    // Overall progress
    public Text progressText;

    // Reset confirmation
    public GameObject resetPanel;

    void Start()
    {
        levelsPanel.SetActive(false);
        resetPanel.SetActive(false);
    }

    void OnEnable()
    {
        RefreshSound();
        Loc.OnChanged += RefreshSound;
    }

    void OnDisable()
    {
        Loc.OnChanged -= RefreshSound;
    }

    public void Play()
    {
        AudioManager.PlayClick();
        levelsPanel.SetActive(true);
        RefreshLevels();
    }

    public void CloseLevels()
    {
        AudioManager.PlayClick();
        resetPanel.SetActive(false);
        levelsPanel.SetActive(false);
    }

    public void LoadLevel(int level)
    {
        if (level < 1 ||
            level > SaveData.TotalLevels ||
            level > SaveData.Unlocked)
            return;

        string scene = "Level" + level;

        if (Application.CanStreamedLevelBeLoaded(scene))
        {
            AudioManager.PlayClick();
            SceneManager.LoadScene(scene);
        }
    }

    public void RefreshLevels()
    {
        RefreshLevel(level1Button, 1);
        RefreshLevel(level2Button, 2);
        RefreshLevel(level3Button, 3);

        progressText.text =
            "Progress: " + SaveData.GetProgress() + "%" +
            "\nLevels: " + SaveData.GetCompletedLevels() + "/3" +
            "\nStars: " + SaveData.GetTotalStars() + "/9";
    }

    void RefreshLevel(Button button, int level)
    {
        bool unlocked = level <= SaveData.Unlocked;
        bool available =
            Application.CanStreamedLevelBeLoaded("Level" + level);

        int best = SaveData.GetBest(level);
        int stars = SaveData.GetStars(level);

        button.interactable = unlocked && available;

        Text label = button.GetComponentInChildren<Text>(true);

        if (label == null) return;

        if (unlocked && available)
        {
            label.text =
                "Level " + level + "\n" +
                new string('★', stars) +
                new string('☆', 3 - stars) +
                "\nBest: " + best + "/3";
        }
        else
        {
            label.text = "Level " + level + "\nLocked";
        }
    }

    public void OpenReset()
    {
        AudioManager.PlayClick();
        resetPanel.SetActive(true);
    }

    public void CancelReset()
    {
        AudioManager.PlayClick();
        resetPanel.SetActive(false);
    }

    public void ConfirmReset()
    {
        AudioManager.PlayClick();
        SaveData.ResetProgress();
        resetPanel.SetActive(false);
        RefreshLevels();
    }

    public void NextLanguage()
    {
        AudioManager.PlayClick();
        Loc.Next();
    }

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
            soundLabel.text = Loc.Get(
                SaveData.SoundOn ? "sound_on" : "sound_off");
        }
    }

    public void Quit()
    {
        Application.Quit();
    }
}