using UnityEngine;

// Very small save system with PlayerPrefs.
// "unlocked" = the highest level the player can play, "volume" = 1 or 0.
public static class SaveData
{
    public static int Unlocked
    {
        get { return PlayerPrefs.GetInt("unlocked", 1); }
    }

    public static void Unlock(int level)
    {
        if (level > Unlocked)
        {
            PlayerPrefs.SetInt("unlocked", level);
            PlayerPrefs.Save();
        }
    }

    public static bool SoundOn
    {
        get { return PlayerPrefs.GetFloat("volume", 1f) > 0f; }
    }

    public static void SetSound(bool on)
    {
        PlayerPrefs.SetFloat("volume", on ? 1f : 0f);
        PlayerPrefs.Save();
        AudioListener.volume = on ? 1f : 0f;
    }
}
