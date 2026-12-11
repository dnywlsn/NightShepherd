using UnityEngine;
using UnityEngine.SceneManagement;

// Main menu buttons. Buttons call these methods.
public class MainMenu : MonoBehaviour
{
    public void Play()
    {
        AudioManager.PlayClick();
        SceneManager.LoadScene("Level1");
    }

    // language button: English -> Russian -> Kazakh
    public void NextLanguage()
    {
        AudioManager.PlayClick();
        Loc.Next();
    }

    public void Quit()
    {
        Application.Quit();
    }
}
