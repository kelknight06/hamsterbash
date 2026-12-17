using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchingManager : MonoBehaviour, IMinigame
{
    public MatchingBlock[] blocks;
    public GameTimer1 gameTimer;
    public TMPro.TMP_Text roundText;
    public TMPro.TMP_Text scoreText;

    private MatchingBlock firstBlock;
    private MatchingBlock secondBlock;

    private bool isCheckingMatch = false;
    private bool allBlocksMatched = false;
    public bool AllBlocksMatched => allBlocksMatched;

    private int matchedPairs = 0;
    public int totalRounds = 1;
    private int currentRound = 1;
    public int matchingScore = 0;

    private bool minigameFinished = false;

    [SerializeField]
    private float finishDelay = 1.5f;

    public bool FinalRoundCompleted => currentRound >= totalRounds && allBlocksMatched;

    void Start()
    {
        RandomizeSymbols();
        UpdateRoundText();
    }

    public void SetDifficulty(int newDifficulty)
    {
        int difficulty = Mathf.Clamp(newDifficulty, 1, 3);

        switch (difficulty)
        {
            case 1:
                gameTimer.timeRemaining = 90f;
                gameTimer.extraTimePerRound = 20f;
                break;

            case 2:
                gameTimer.timeRemaining = 60f;
                gameTimer.extraTimePerRound = 15f;
                break;

            case 3:
                gameTimer.timeRemaining = 45f;
                gameTimer.extraTimePerRound = 10f;
                break;
        }

        Debug.Log("Matching Minigame Difficulty Set To: " + difficulty);
    }

    void UpdateRoundText()
    {
        roundText.text = currentRound + "/" + totalRounds;
    }

    void RandomizeSymbols()
    {
        List<int> symbols = new List<int>();

        for (int i = 1; i <= 8; i++)
        {
            symbols.Add(i);
            symbols.Add(i);
        }

        
        for (int i = 0; i < symbols.Count; i++)
        {
            int randomIndex = Random.Range(i, symbols.Count);

            int temp = symbols[i];
            symbols[i] = symbols[randomIndex];
            symbols[randomIndex] = temp;
        }

        
        for (int i = 0; i < blocks.Length; i++)
        {
            blocks[i].symbolNumber = symbols[i];
        }
    }

    public void SelectBlock(MatchingBlock block)
    {
        if (isCheckingMatch || block.IsMatched)
            return;

        if (block == firstBlock)
            return;

        block.RevealSymbol();

        if (firstBlock == null)
        {
            firstBlock = block;
            return;
        }

        secondBlock = block;

        if (firstBlock.symbolNumber == secondBlock.symbolNumber)
        {
            firstBlock.SetMatched();
            secondBlock.SetMatched();
            matchedPairs = matchedPairs + 1;
            if (matchedPairs == blocks.Length / 2)
                {
                    allBlocksMatched = true;
                    CompleteRound();
                }

            ResetSelection();
        }
        else
        {
            StartCoroutine(HideMismatchedBlocks());
        }
    }

    IEnumerator HideMismatchedBlocks()
    {
        isCheckingMatch = true;

        yield return new WaitForSeconds(1.5f);

        firstBlock.HideSymbol();
        secondBlock.HideSymbol();

        ResetSelection();

        isCheckingMatch = false;
    }
    

    void ResetSelection()
    {
        firstBlock = null;
        secondBlock = null;
    }

    public void ResetBoard()
    {
        for (int i = 0; i < blocks.Length; i++)
        {
            blocks[i].ResetBlock();
        }
        matchedPairs = 0;
        allBlocksMatched = false;
        RandomizeSymbols();
    }

    void AwardScore()
    {
        matchingScore = matchingScore + (10 + (totalRounds - 1) * 5);
        scoreText.text = "Score: " + matchingScore;
    }

    public void CompleteRound()
    {
        if (currentRound >= totalRounds)
        {
            AwardScore();
            FinishMinigame(true);
            return;
        }

        currentRound++;
        UpdateRoundText();
        gameTimer.AddRoundTime();
        ResetBoard();
    }

    public void FinishMinigame(bool won)
    {
        if (minigameFinished)
        {
            return;
        }

        minigameFinished = true;

        StartCoroutine(ReportResult(won));
    }

    private IEnumerator ReportResult(bool won)
    {
        yield return new WaitForSeconds(finishDelay);

        MinigameSceneController controller =
            FindFirstObjectByType<MinigameSceneController>();

        if (controller != null)
        {
            controller.FinishMinigame(won);
        } else
        {
            Debug.LogError("MinigameSceneController could not be found!");
        }
    }
}
