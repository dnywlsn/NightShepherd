using UnityEngine;
using UnityEngine.SceneManagement;

// Controls the state of one level: night timer, sheep count, win and lose.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float nightLength = 90f;   // seconds until dawn (will come from LevelData)
    public int sheepToWin = 1;        // how many sheep must survive

    public int sheepAlive;
    public float timeLeft;
    public bool gameOver;
    public bool won;          // true if the player won (used by the UI)

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        sheepAlive = FindObjectsByType<Sheep>(FindObjectsSortMode.None).Length;
        timeLeft = nightLength;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (gameOver) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            if (sheepAlive >= sheepToWin) Win();
            else Lose();
        }
    }

    public void SheepLost()
    {
        sheepAlive--;
        if (sheepAlive < sheepToWin && !gameOver) Lose();
    }

    public void Win()
    {
        gameOver = true;
        won = true;
        AudioManager.PlayWin();
        Debug.Log("Dawn! You win.");
    }

    public void Lose()
    {
        gameOver = true;
        won = false;
        AudioManager.PlayLose();
        Debug.Log("You lost the flock.");
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
