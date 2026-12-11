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
            oilBar.fillAmount = lantern.oil / lantern.maxOil;
        }

        if (gm.gameOver && !endPanel.activeSelf)
        {
            endPanel.SetActive(true);
            if (gm.won) endText.text = Loc.Get("win");
            else endText.text = Loc.Get("lose");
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

    // called by the Menu button
    public void OnMenu()
    {
        AudioManager.PlayClick();
        SceneManager.LoadScene("MainMenu");
    }
}
