using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MinigameSceneController : MonoBehaviour
{
    [SerializeField]
    private string[] minigameScenes;

    [Header("Endgame")]
    private List<string> endgameOrder = new List<string>();
    private int currentEndgameIndex;
    private int endgameDifficulty;
    private bool isEndgameSequence = false;
    private Action endgameCompleteCallback;

    [SerializeField]
    private GameObject boardUI;

    [SerializeField]
    private GameObject boardCamera;

    private Action<bool> resultCallback;

    private string currentMinigame;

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

        // Handle the endgame sequence.
        if (isEndgameSequence)
        {
            if (won)
            {
                Debug.Log("Endgame Minigame Completed: " + currentMinigame);

                currentEndgameIndex++;
            } else
            {
                Debug.Log("Endgame Minigame Failed! Retrying: " + currentMinigame);
            }

            // Check if every minigame has been beaten.
            if (currentEndgameIndex >= endgameOrder.Count)
            {
                Debug.Log("All Endgame Minigames Completed!");

                isEndgameSequence = false;

                endgameCompleteCallback?.Invoke();
                endgameCompleteCallback = null;
            } else
            {
                // Load the next minigame, or retry the current one.
                StartCoroutine(
                    LoadMinigame(
                        endgameOrder[currentEndgameIndex],
                        endgameDifficulty
                    )
                );
            }

            yield break;
        }

        // Handle regular minigame results.
        resultCallback?.Invoke(won);
        resultCallback = null;
    }

    public void StartEndgameSequence(int difficulty, Action callback)
    {
        if (minigameScenes == null || minigameScenes.Length == 0)
        {
            Debug.LogError("No Minigame Scenes Assigned!");
            return;
        }

        endgameDifficulty = difficulty;
        endgameCompleteCallback = callback;

        // Copy all available minigames into the endgame list
        endgameOrder = new List<string>(minigameScenes);

        for (int i = 0; i < endgameOrder.Count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, endgameOrder.Count);

            string temp = endgameOrder[i];
            endgameOrder[i] = endgameOrder[randomIndex];
            endgameOrder[randomIndex] = temp;
        }

        currentEndgameIndex = 0;
        isEndgameSequence = true;

        Debug.Log("Starting Endgame! First Minigame: " + endgameOrder[0]);

        StartCoroutine(LoadMinigame(endgameOrder[currentEndgameIndex], endgameDifficulty));
    }
}
