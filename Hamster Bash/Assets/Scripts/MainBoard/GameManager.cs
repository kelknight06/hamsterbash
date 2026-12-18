using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// This is Hamster Bash's main Game Manager.
// It is in charge of handling the flow of the entire game.
public class GameManager : MonoBehaviour
{
    [Header("Game Status")]
    [SerializeField]
    private int difficulty;
    [SerializeField]
    private int maximumDifficulty;
    [SerializeField]
    private int seedPoints;

    [Header("Minigame Rewards")]
    [SerializeField] private int startingMinigameReward = 20;
    [SerializeField] private int rewardDecreasePerLoss = 5;

    private int currentMinigameReward;

    [Header("Endgame Settings")]
    [SerializeField]
    private string badEndingSceneName = "Bad Ending";

    [SerializeField]
    private string goodEndingSceneName = "Good Ending";

    [Tooltip("Minimum Seed Points required to enter the Exit.")]
    [SerializeField]
    private int requiredSeedPoints = 100;

    [Tooltip("Minimum Seed Points required to receive the Good Ending. Should be at least the Exit requirement.")]
    [SerializeField]
    private int goodEndingSeedPoints = 150;

    private bool endgameStarted = false;

    [Header("Seed Points")]
    [SerializeField]
    private TextMeshProUGUI seedPointsText;

    [SerializeField]
    private TextMeshProUGUI remainingSpacesText;

    [SerializeField]
    [Tooltip("Link Player Here")]
    private PlayerBoardMovement playerBoardMovement;

    [Header("Dice Information")]
    [SerializeField]
    [Tooltip("Link Dice Block Prefab Here")]
    private GameObject diceBlockPrefab;
    [Tooltip("Transfrom Oject Where Dice Box Spawns\nIdeally this should be attached to Camera.")]
    public Transform diceSpawnPoint;

    [Header("Path Selection")]
    [SerializeField]
    private GameObject pathChoiceButtonPrefab;
    private List<GameObject> activePathButtons = new List<GameObject>();

    [Header("Exit Confirmation")]
    [SerializeField] private GameObject exitConfirmationPanel;
    [SerializeField] private TextMeshProUGUI insufficientPointsText;

    private bool exitDecisionMade = false;

    public bool ExitDecisionMade => exitDecisionMade;
    public bool EndgameStarted => endgameStarted;


    [Header("Minigame Management")]
    [SerializeField]
    [Tooltip("Link the Minigame Scene Controller Here")]
    private MinigameSceneController minigameSceneController;

    [Header("Board Music")]
    [SerializeField]
    private BoardMusicManager boardMusicManager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        difficulty = GameDifficulty.StartingDifficulty;
        maximumDifficulty = GameDifficulty.MaximumDifficulty;

        seedPoints = 0;
        currentMinigameReward = startingMinigameReward;

        Debug.Log("Selected Mode: " + GameDifficulty.SelectedMode);
        Debug.Log("Starting Difficulty: " + difficulty);
        Debug.Log("Maximum Difficulty: " + maximumDifficulty);

        AddSeedPoints(0);
        CreateDice();
    }

    public void UpdateDifficulty(BoardSpace space)
    {
        if (space == null)
            return;

        int areaProgression;

        if (space.spaceID < 14)
        {
            areaProgression = 0;
        } else if (space.spaceID <= 23)
        {
            areaProgression = 1;
        } else
        {
            areaProgression = 2;
        }

        int newDifficulty = Mathf.Min(
            GameDifficulty.StartingDifficulty + areaProgression,
            maximumDifficulty
        );

        if (newDifficulty > difficulty)
        {
            difficulty = newDifficulty;

            Debug.Log("Difficulty increased to: " + difficulty);
        }
    }

    public void UpdateBoardMusic(BoardSpace space)
    {
        if (boardMusicManager != null)
            boardMusicManager.UpdateMusicForSpace(space);
    }
    public void StopBoardMusic()
    {
        if (boardMusicManager != null)
            boardMusicManager.StopMusic();
    }

    public void ResumeBoardMusic()
    {
        if (playerBoardMovement != null)
            UpdateBoardMusic(playerBoardMovement.CurrentSpace);
    }

    // --------UI Updating---------
    private void AddSeedPoints(int points)
    {
        seedPoints += points;
        seedPointsText.text = "Seed Points: " + seedPoints;
    }
    public void SetSeedPointsForTesting(int amount)
    {
        seedPoints = Mathf.Max(0, amount);

        if (seedPointsText != null)
        {
            seedPointsText.text = "Seed Points: " + seedPoints;
        }

        Debug.Log("Developer tool: Seed Points set to " + seedPoints);
    }

    public void UpdateRemainingSpaces(int spaces)
    {
        if (remainingSpacesText == null)
        {
            return;
        }

        if (spaces <= 0)
        {
            HideRemainingSpaces();
            return;
        }

        remainingSpacesText.gameObject.SetActive(true);
        remainingSpacesText.text = "" + spaces;
    }

    public void HideRemainingSpaces()
    {
        if (remainingSpacesText != null)
        {
            remainingSpacesText.gameObject.SetActive(false);
        }
    }


    // --------Dice Rolling--------
    [ContextMenu("SpawnDice")]
    private void CreateDice()
    {
        StartCoroutine(SpawnDice());
    }
    private IEnumerator SpawnDice()
    {
        yield return new WaitForSeconds(2);

        GameObject diceObject = Instantiate(diceBlockPrefab, diceSpawnPoint.position, diceSpawnPoint.rotation);
    }

    public void MovePlayer(int spacesToMove)
    {
        playerBoardMovement.MovePlayer(spacesToMove);

    }

    public void UpdateDicePosition()
    {
        Dice dice = FindFirstObjectByType<Dice>();

        if (dice != null && diceSpawnPoint != null)
        {
            dice.transform.position = diceSpawnPoint.position;
            dice.transform.rotation = diceSpawnPoint.rotation;
        }
    }


    public void RequestPathChoice(IReadOnlyList<BoardSpace> options)
    {
        ClearPathButtons();

        if (pathChoiceButtonPrefab == null)
        {
            Debug.LogError("Path Choice Button Prefab is missing!");
            return;
        }

        foreach (BoardSpace space in options)
        {
            if (space == null)
            {
                Debug.LogWarning("A path choice contains a null BoardSpace!");
                continue;
            }

            // Position button above destination
            Vector3 buttonPosition =
                space.transform.position + Vector3.up * 2f;

            // Create button
            GameObject buttonObject = Instantiate(
                pathChoiceButtonPrefab,
                buttonPosition,
                Quaternion.identity
            );

            // Find PathChoiceButton in the prefab's children
            PathChoiceButton pathButton =
                buttonObject.GetComponentInChildren<PathChoiceButton>(true);

            if (pathButton == null)
            {
                Debug.LogError(
                    "PathChoiceButton script not found in prefab!",
                    buttonObject
                );

                Destroy(buttonObject);
                continue;
            }

            // Configure button
            pathButton.Setup(this, space);

            activePathButtons.Add(buttonObject);

            Debug.Log("Created path button for Space " + space.spaceID);
        }
    }

    public void SelectPath(BoardSpace selectedSpace)
    {
        Debug.Log("Selected Space: " + selectedSpace.spaceID);

        ClearPathButtons();

        playerBoardMovement.ChoosePath(selectedSpace);
    }

    private void ClearPathButtons()
    {
        foreach (GameObject button in activePathButtons)
        {
            if (button != null)
            {
                Destroy(button);
            }
        }

        activePathButtons.Clear();
    }

    public bool TryStartEndgameAtExit(BoardSpace space)
    {
        if (space == null || space.spaceType != SpaceType.Exit)
        {
            return false;
        }

        Debug.Log("Player reached the Exit Space!");

        if (seedPoints >= requiredSeedPoints)
        {
            StartEndgame();
            return true;
        }

        Debug.Log("Not enough Seed Points to exit! You need " + (requiredSeedPoints - seedPoints) + " more.");

        return false;
    }

    public void RequestExitConfirmation()
    {
        Debug.Log("Exit confirmation requested!");

        exitDecisionMade = false;

        if (insufficientPointsText != null)
        {
            insufficientPointsText.gameObject.SetActive(false);
        }
        
        exitConfirmationPanel.SetActive(true);

        Transform promptText = exitConfirmationPanel.transform.Find("PromptText");

        if (promptText != null)
        {
            promptText.gameObject.SetActive(true);
        } else
        {
            Debug.LogWarning("PromptText was not found!");
        }
            
    }

    public void ConfirmExit()
    {
        exitConfirmationPanel.SetActive(false);

        if (seedPoints >= requiredSeedPoints)
        {
            Debug.Log("Player has enough Seed Points to escape!");

            exitDecisionMade = true;
            StartEndgame();
        } else
        {
            StartCoroutine(ShowInsufficientPointsMessage());
        }
    }

    public void DeclineExit()
    {
        exitConfirmationPanel.SetActive(false);
        exitDecisionMade = true;

        Debug.Log("Player chose to keep playing.");
    }

    private IEnumerator ShowInsufficientPointsMessage()
    {
        if (insufficientPointsText != null)
        {
            int pointsNeeded = requiredSeedPoints - seedPoints;

            insufficientPointsText.text =
                "You need " + pointsNeeded + " more Seed Points to escape!";

            insufficientPointsText.gameObject.SetActive(true);
        }

        yield return new WaitForSeconds(3f);

        if (insufficientPointsText != null)
        {
            insufficientPointsText.gameObject.SetActive(false);
        }

        exitDecisionMade = true;
    }

    public void OnPlayerLanded(BoardSpace landedSpace)
    {
        switch (landedSpace.spaceType)
        {
            case SpaceType.Normal:
                Debug.Log("Landed on Normal Space");
                // Handle normal space behavior
                break;

            case SpaceType.Minigame:
                Debug.Log("Landed on Minigame Space");

                // Start a fresh reward progression for this minigame encounter
                currentMinigameReward = startingMinigameReward;

                PlayMinigame();
                break;

            case SpaceType.Special:
                Debug.Log("Landed on Special Space");
                // Handle special space behavior
                break;

            case SpaceType.Exit:
                Debug.Log("Finished movement on Exit Space.");
                CreateDice();
                break;
        }
    }


    // ------Minigame Management--------
    [ContextMenu("Test Play Minigame")]
    public void PlayMinigame()
    {
        StartCoroutine(LoadMiniGame());
    }
    private IEnumerator LoadMiniGame()
    {
        yield return new WaitForSeconds(3f);

        minigameSceneController.StartRandomMinigame(difficulty, OnMinigameFinished);
    }

    private void OnMinigameFinished(bool won)
    {
        Debug.Log("GameManager received minigame result: " + won);

        if (won)
        {
            Debug.Log("Player earned " + currentMinigameReward + " Seed Points!");

            AddSeedPoints(currentMinigameReward);

            CreateDice();
        }
        else
        {
            // Reduce the reward for the next attempt.
            currentMinigameReward = Mathf.Max(0, currentMinigameReward - rewardDecreasePerLoss);

            Debug.Log("Minigame lost! Next reward: " + currentMinigameReward);

            PlayMinigame();
        }
    }

    private void StartEndgame()
    {
        if (endgameStarted)
            return;

        endgameStarted = true;

        string endingScene;

        if (seedPoints >= goodEndingSeedPoints)
        {
            endingScene = goodEndingSceneName;
            Debug.Log("Player earned the GOOD ENDING!");
        }
        else
        {
            endingScene = badEndingSceneName;
            Debug.Log("Player earned the BAD ENDING!");
        }
        EndingData.FinalSeedPoints = seedPoints;

        UnityEngine.SceneManagement.SceneManager.LoadScene(endingScene);
    }

}