
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("How to Play")]
    public GameObject howToPlayCanvas;

    // Loads the Main Board scene
    public void PlayGame()
    {
        SceneManager.LoadScene("Main Board");
    }

    // Opens the How to Play canvas
    public void OpenHowToPlay()
    {
        howToPlayCanvas.SetActive(true);
    }

    // Closes the How to Play canvas
    public void CloseHowToPlay()
    {
        howToPlayCanvas.SetActive(false);
    }

    // Exits the game
    public void QuitGame()
    {
        Debug.Log("Quitting Game");
        Application.Quit();
    }
}

