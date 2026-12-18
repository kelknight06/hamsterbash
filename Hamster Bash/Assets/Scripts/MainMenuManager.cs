
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menu Canvases")]
    public GameObject howToPlayCanvas;

    [Header("Menu Buttons")]
    public GameObject mainMenuButtons;
    public GameObject difficultyButtons;

    [Header("Button Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip selectSFX;
    [SerializeField] private AudioClip backSFX;

    private void Start()
    {
        mainMenuButtons.SetActive(true);
        difficultyButtons.SetActive(false);
    }

    private void PlaySelectSFX()
    {
        if (audioSource != null && selectSFX != null)
            audioSource.PlayOneShot(selectSFX);
    }

    private void PlayBackSFX()
    {
        if (audioSource != null && backSFX != null)
            audioSource.PlayOneShot(backSFX);
    }

    public void OpenDifficultySelection()
    {
        PlaySelectSFX();
        mainMenuButtons.SetActive(false);
        difficultyButtons.SetActive(true);
    }

    public void BackToMainMenu()
    {
        PlayBackSFX();
        difficultyButtons.SetActive(false);
        mainMenuButtons.SetActive(true);
    }

    public void SelectEasy()
    {
        StartCoroutine(StartGameWithDifficulty(GameDifficulty.Mode.Easy));
    }

    public void SelectNormal()
    {
        StartCoroutine(StartGameWithDifficulty(GameDifficulty.Mode.Normal));
    }

    public void SelectHard()
    {
        StartCoroutine(StartGameWithDifficulty(GameDifficulty.Mode.Hard));
    }

    private IEnumerator StartGameWithDifficulty(GameDifficulty.Mode mode)
    {
        PlaySelectSFX();
        GameDifficulty.SelectedMode = mode;

        if (selectSFX != null)
            yield return new WaitForSeconds(selectSFX.length);

        SceneManager.LoadScene("Main Board");
    }

    public void OpenHowToPlay()
    {
        PlaySelectSFX();
        howToPlayCanvas.SetActive(true);
    }

    public void CloseHowToPlay()
    {
        PlayBackSFX();
        howToPlayCanvas.SetActive(false);
    }

    public void QuitGame()
    {
        StartCoroutine(QuitAfterSound());
    }

    private IEnumerator QuitAfterSound()
    {
        PlayBackSFX();

        if (backSFX != null)
            yield return new WaitForSeconds(backSFX.length);

        Debug.Log("Quitting Game");
        Application.Quit();
    }
}
