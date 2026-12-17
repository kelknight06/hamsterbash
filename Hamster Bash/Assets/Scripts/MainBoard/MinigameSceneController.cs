using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MinigameSceneController : MonoBehaviour
{
    [SerializeField]
    private string[] minigameScenes;

    [SerializeField]
    private GameObject boardUI;

    [SerializeField]
    private GameObject boardCamera;

    private Action<bool> resultCallback;

    private string currentMinigame;

    [SerializeField]
    private GameManager gameManager;

    public void StartRandomMinigame(int difficulty, Action<bool> callback)
    {
        if (minigameScenes.Length == 0)
        {
            Debug.LogError("No Minigame Scenes Assigned!");
            return;
        }

        resultCallback = callback;

        int randomIndex = UnityEngine.Random.Range(0, minigameScenes.Length);

        currentMinigame = minigameScenes[randomIndex];

        StartCoroutine(LoadMinigame(currentMinigame, difficulty));
    }


    private IEnumerator LoadMinigame(string sceneName, int difficulty)
    {
        // Stop the board music before loading the minigame.
        if (gameManager != null)
            gameManager.StopBoardMusic();

        boardUI.SetActive(false);
        boardCamera.SetActive(false);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        yield return operation;

        Scene minigameScene = SceneManager.GetSceneByName(sceneName);

        SceneManager.SetActiveScene(minigameScene);

        // Find the minigame interface in the newly loaded scene
        IMinigame minigame = null;

        foreach (GameObject rootObject in minigameScene.GetRootGameObjects())
        {
            minigame = rootObject.GetComponentInChildren<MonoBehaviour>(true) as IMinigame;

            if (minigame != null)
            {
                break;
            }
        }

        if (minigame != null)
        {
            minigame.SetDifficulty(difficulty);
        } else
        {
            Debug.LogError("No IMinigame implementation found in scene: " + sceneName);
        }

        Debug.Log("Loaded Minigame: " + sceneName);
        Debug.Log("Loaded Difficulty: " + difficulty);
    }


    public void FinishMinigame(bool won)
    {
        StartCoroutine(UnloadMinigame(won));
    }

    private IEnumerator UnloadMinigame(bool won)
    {
        AsyncOperation operation = SceneManager.UnloadSceneAsync(currentMinigame);

        yield return operation;

        Scene boardScene = SceneManager.GetSceneByName("Main Board");
        SceneManager.SetActiveScene(boardScene);

        boardUI.SetActive(true);
        boardCamera.SetActive(true);
        // Resume board music after returning from a regular minigame.
        if (gameManager != null)
            gameManager.ResumeBoardMusic();

        // Handle regular minigame results.
        resultCallback?.Invoke(won);
        resultCallback = null;
    }
}
