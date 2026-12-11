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

        timerText.text = "Dawn in: " + Mathf.CeilToInt(gm.timeLeft) + " s";
        sheepText.text = "Sheep: " + gm.sheepAlive;

        if (lantern != null)
        {
            oilBar.fillAmount = lantern.oil / lantern.maxOil;
        }

        if (gm.gameOver && !endPanel.activeSelf)
        {
            endPanel.SetActive(true);
            if (gm.won) endText.text = "Dawn! You saved the flock";
            else endText.text = "The flock is lost";
        }
    }

    // called by the Restart button
    public void OnRestart()
    {
        GameManager.Instance.Restart();
    }

    // called by the Menu button
    public void OnMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
