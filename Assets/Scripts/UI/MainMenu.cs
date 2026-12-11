using UnityEngine;
using UnityEngine.SceneManagement;

// Main menu buttons. Buttons call these methods.
public class MainMenu : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("Level1");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
