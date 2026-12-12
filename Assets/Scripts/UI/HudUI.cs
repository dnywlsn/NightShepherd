using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Shows the timer, the sheep and the lantern oil on the screen.
// When the game is over it shows the win or lose panel.
public class HudUI : MonoBehaviour
{
    public Text timerText;
    public Text sheepText;
    public Image oilBar;        // Image with type Filled
    public GameObject endPanel;
    public Text endText;
    public GameObject nextButton;   // shown only after a win if there is a next level

    Lantern lantern;

    void Start()
    {
        lantern = FindFirstObjectByType<Lantern>();
        endPanel.SetActive(false);
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        timerText.text = Loc.Get("dawn_in") + Mathf.CeilToInt(gm.timeLeft) + Loc.Get("sec");
        sheepText.text = Loc.Get("sheep") + gm.sheepAlive;

        if (lantern != null)
        {
            float frac = lantern.oil / lantern.maxOil;
            oilBar.fillAmount = frac;

            // amber when full, red when almost empty, and it blinks
            Color c = Color.Lerp(new Color(0.9f, 0.15f, 0.1f), new Color(1f, 0.75f, 0.2f), Mathf.Clamp01(frac * 2f));
            if (frac < 0.25f) c.a = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(Time.time * 6f));
            oilBar.color = c;
        }

        if (gm.gameOver && !endPanel.activeSelf)
        {
            endPanel.SetActive(true);
            if (gm.won)
            {
                endText.text = Loc.Get("win");

                if (gm.level != null)
                {
                    int best = SaveData.GetBest(gm.level.number);
                    int stars = SaveData.GetStars(gm.level.number);

                    endText.text += "\nBest: " + best + "/3";
                    endText.text += "\n" +
                        new string('★', stars) +
                        new string('☆', 3 - stars);
                }
            }
            else
            {
                endText.text = Loc.Get("lose");
            }
            if (nextButton != null)
            {
                bool hasNext = gm.won &&
                    gm.level != null &&
                    gm.level.number < SaveData.TotalLevels &&
                    !string.IsNullOrEmpty(gm.level.nextScene) &&
                    Application.CanStreamedLevelBeLoaded(gm.level.nextScene);
                nextButton.SetActive(hasNext);
            }
        }
    }

    // called by the "watch ad" button
    public void OnWatchAd()
    {
        AudioManager.PlayClick();
        if (AdManager.Instance != null) AdManager.Instance.ShowRewarded();
    }

    // called by the Restart button
    public void OnRestart()
    {
        AudioManager.PlayClick();
        GameManager.Instance.Restart();
    }

    // called by the Next level button
    public void OnNext()
    {
        AudioManager.PlayClick();
        SceneManager.LoadScene(GameManager.Instance.level.nextScene);
    }

    // called by the Menu button
    public void OnMenu()
    {
        AudioManager.PlayClick();
        SceneManager.LoadScene("MainMenu");
    }
}
