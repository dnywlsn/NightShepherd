using UnityEngine;

public static class SaveData
{
    public const int TotalLevels = 3;
    public const int MaxStars = 9;

    public static int Unlocked
    {
        get
        {
            return Mathf.Clamp(
                PlayerPrefs.GetInt("unlocked", 1),
                1, TotalLevels);
        }
    }

    public static void Unlock(int level)
    {
        level = Mathf.Clamp(level, 1, TotalLevels);

        if (level > Unlocked)
        {
            PlayerPrefs.SetInt("unlocked", level);
            PlayerPrefs.Save();
        }
    }

    public static bool SoundOn
    {
        get
        {
            return PlayerPrefs.GetFloat("volume", 1f) > 0f;
        }
    }

    public static void SetSound(bool on)
    {
        PlayerPrefs.SetFloat("volume", on ? 1f : 0f);
        PlayerPrefs.Save();
        AudioListener.volume = on ? 1f : 0f;
    }

    public static int GetBest(int level)
    {
        return PlayerPrefs.GetInt("best" + level, 0);
    }

    public static void SetBest(int level, int sheep)
    {
        if (sheep > GetBest(level))
        {
            PlayerPrefs.SetInt("best" + level, sheep);
            PlayerPrefs.Save();
        }
    }

    // Stars for each level
    public static int GetStars(int level)
    {
        int best = GetBest(level);

        if (best >= 3) return 3;
        if (best >= 2) return 2;

        return 0;
    }

    // Total stars
    public static int GetTotalStars()
    {
        int total = 0;

        for (int i = 1; i <= TotalLevels; i++)
        {
            total += GetStars(i);
        }

        return total;
    }

    // Completed levels
    public static int GetCompletedLevels()
    {
        int completed = 0;

        for (int i = 1; i <= TotalLevels; i++)
        {
            if (GetStars(i) >= 2)
                completed++;
        }

        return completed;
    }

    // Overall progress in percent
    public static int GetProgress()
    {
        return Mathf.RoundToInt(
            GetTotalStars() * 100f / MaxStars);
    }

    // Reset only game progress
    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey("unlocked");

        for (int i = 1; i <= TotalLevels; i++)
        {
            PlayerPrefs.DeleteKey("best" + i);
        }

        PlayerPrefs.Save();
    }
}