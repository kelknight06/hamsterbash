

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
public class MathGameManager : MonoBehaviour, IMinigame
{
    public static MathGameManager Instance;

    private MinigameSceneController minigameSceneController;

    // Results accessible by the main game manager.
    public static bool LastMinigameWon { get; private set; }
    public static int LastMinigameScore { get; private set; }
    public static bool HasResult { get; private set; }

    [Header("Game References")]
    public MathProblemGenerator generator;
    public MathGate leftGate;
    public MathGate rightGate;

    [Header("Score Settings")]
    public int score = 0;
    public int correctPoints = 10;
    public int wrongPenalty = 5;
    public int minimumWinningScore = 50;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text resultText;

    [Header("Difficulty")]
    public int difficulty = 1;

    private bool gateSelected = false;
    private bool gameFinished = false;

    private int nextPairID = 0;

    private HashSet<int> answeredPairs =
        new HashSet<int>();

    public bool GameFinished => gameFinished;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioSource bgmSource;

    public AudioClip correctChoiceSFX;
    public AudioClip incorrectChoiceSFX;
    public AudioClip gameWonSFX;
    public AudioClip gameLostSFX;
    public AudioClip bgm;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        StartNewPlaythrough();
        PlayBGM();
    }

    public void StartNewPlaythrough()
    {
        generator.difficulty = difficulty;

        score = 0;
        gameFinished = false;
        gateSelected = false;

        HasResult = false;

        UpdateScoreUI();

        Debug.Log("Difficulty Level: " + difficulty);
    }

    public void SetDifficulty(int newDifficulty)
    {
        difficulty = Mathf.Clamp(newDifficulty, 1, 3);

        if (generator != null)
        {
            generator.difficulty = difficulty;
        }

        Debug.Log("Math Minigame Difficulty Set To: " + difficulty);
    }


    public void GenerateNextGatePair()
    {
        if (gameFinished)
            return;

        int pairID = nextPairID++;

        // Generate a math problem.
        MathProblemGenerator.MathProblem problem =
            generator.GenerateProblem();

        // Randomly choose the correct path.
        bool leftIsCorrect = Random.value > 0.5f;

        int wrongAnswer = GenerateWrongAnswer(problem.answer);

        leftGate.Setup(
            problem.question,
            leftIsCorrect ? problem.answer : wrongAnswer,
            leftIsCorrect,
            pairID
        );

        rightGate.Setup(
            problem.question,
            leftIsCorrect ? wrongAnswer : problem.answer,
            !leftIsCorrect,
            pairID
        );
    }


    private int GenerateWrongAnswer(int correctAnswer)
    {
        int offset = Random.Range(1, 6);

        if (correctAnswer > offset && Random.value > 0.5f)
        {
            return correctAnswer - offset;
        }

        return correctAnswer + offset;
    }


    public void ChooseGate(bool correct, int pairID)
    {
        Debug.Log("ChooseGate called! Correct: " + correct + ", Pair ID: " + pairID);

        if (gameFinished || !answeredPairs.Add(pairID))
            return;

        if (correct)
        {
            score += correctPoints;
            Debug.Log("Correct! +10 points");

            if (sfxSource != null && correctChoiceSFX != null)
            {
                sfxSource.PlayOneShot(correctChoiceSFX);
            }
        } else
        {
            score -= wrongPenalty;
            Debug.Log("Incorrect! -5 points");

            if (sfxSource != null && incorrectChoiceSFX != null)
            {
                sfxSource.PlayOneShot(incorrectChoiceSFX);
            }
        }

        Debug.Log("Current Score: " + score);

        UpdateScoreUI();
    }


    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    // Call this when the player reaches the finish line.
    public void FinishMinigame()
    {
        if (gameFinished)
            return;

        gameFinished = true;

        // Determine whether the player won.
        bool won = score >= minimumWinningScore;

        // Save results for the main game manager.
        LastMinigameScore = score;
        LastMinigameWon = won;
        HasResult = true;

        // Display the result.
        if (resultText != null)
        {
            resultText.text = won ? "YOU WIN!" : "YOU LOSE!";
        }

        // Play the appropriate result sound.
        if (sfxSource != null)
        {
            if (won && gameWonSFX != null)
            {
                sfxSource.PlayOneShot(gameWonSFX);
            }
            else if (!won && gameLostSFX != null)
            {
                sfxSource.PlayOneShot(gameLostSFX);
            }
        }

        Debug.Log("Final Score: " + score);
        Debug.Log("Minigame Result: " + (won ? "WIN" : "LOSS"));

        // Wait before returning to the main board.
        StartCoroutine(ReturnToBoardAfterDelay(won));
    }
    private IEnumerator ReturnToBoardAfterDelay(bool won)
    {
        // Keep the result screen visible for 5 seconds.
        yield return new WaitForSeconds(5f);

        MinigameSceneController controller = FindFirstObjectByType<MinigameSceneController>();

        if (controller != null)
        {
            controller.FinishMinigame(won);
        } else
        {
            Debug.LogError("MinigameSceneController could not be found!");
        }
    }

    public void SetupGatePair(MathGate leftGate, MathGate rightGate)
    {
        if (gameFinished)
            return;

        int pairID = nextPairID++;

        MathProblemGenerator.MathProblem problem =
            generator.GenerateProblem();

        bool leftIsCorrect = Random.value > 0.5f;

        int wrongAnswer = GenerateWrongAnswer(problem.answer);

        leftGate.Setup(
            problem.question,
            leftIsCorrect ? problem.answer : wrongAnswer,
            leftIsCorrect,
            pairID
        );

        rightGate.Setup(
            problem.question,
            leftIsCorrect ? wrongAnswer : problem.answer,
            !leftIsCorrect,
            pairID
        );
    }

    private void PlayBGM()
    {
        if (bgmSource != null && bgm != null)
        {
            bgmSource.clip = bgm;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }
}