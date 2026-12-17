using UnityEngine;
using TMPro;
using UnityEngine.InputSystem.LowLevel;
using System.Collections;

// This is how the mini game will tell what state it is currently in
public enum GamePhase
{
    TutorialGoodTarget,
    TutorialBadTarget,
    WaitingToStart,
    Playing,
    Finished
}
// CarnivalShooter will act as the Mini Game's GameManager
public class CarnivalShooter : MonoBehaviour, IMinigame
{
    private MinigameSceneController minigameSceneController;
    public static CarnivalShooter Instance;
    public TargetSpawner targetSpawner;
    public Timer gameTimer;

    [SerializeField]
    public GamePhase currentPhase;
    private int score; // Player's score
    public int difficulty ; // 1 - easy; 2 - normal; 3 - hard;
    public int targetScore = 3000;
    public float timeLimit = 90f; // Time to reach target score in mini game
    private bool minigameWon;

    [SerializeField]
    private TextMeshProUGUI scoreText;
    [SerializeField]
    private GameObject gameOverText;
    [SerializeField]
    private GameObject victoryText;
    [SerializeField]
    private GameObject targetScoreObject;
    private TextMeshProUGUI targetScoreText;

    [Header("Tutorial UI Text")]
    [SerializeField]
    private GameObject tutorialText1;
    [SerializeField]
    private GameObject tutorialText2;
    [SerializeField]
    private GameObject tutorialText3;


    [Header("Audio Sources")]
    [SerializeField]
    private AudioSource musicSource;
    [SerializeField]
    private AudioSource sfxSource;

    [Header("Audio Clips")]
    [SerializeField]
    private AudioClip backgroundMusic;
    [SerializeField]
    private AudioClip goodTargetSFX;
    [SerializeField]
    private AudioClip badTargetSFX;
    [SerializeField]
    private AudioClip startGameSFX;
    [SerializeField]
    private AudioClip winSFX;
    [SerializeField]
    private AudioClip loseSFX;
    [SerializeField]
    private AudioClip gunSFX;

    void Awake()
    {
        Instance = this;
        minigameWon = false;
        minigameSceneController = FindFirstObjectByType<MinigameSceneController>();
        if (minigameSceneController == null)
        {
            Debug.LogError("Minigame Scene Controller Not Found");
        }
    }
    public void SetDifficulty(int newDifficulty)
    {
        difficulty = Mathf.Clamp(newDifficulty, 1, 3);

        SetDifficultyTargetScore();
    }

    private void SetDifficultyTargetScore()
    {
        switch (difficulty)
        {
            case 1:
                targetScore = 4000;
                break;

            case 2:
                targetScore = 2850;
                break;

            case 3:
                targetScore = 2000;
                break;

            default:
                targetScore = 3000;
                break;
        }

        timeLimit = 90f;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() // Treating this almost like a StartPhase1 method for now
    {
        // Call on main GameManager here to figure out difficulty, then adjust targetScore and timeLimit accordingly
        score = 0;
        targetScoreText = targetScoreObject.GetComponent<TextMeshProUGUI>();
        targetScoreObject.SetActive(false);
        UpdateScore(0);
        currentPhase = GamePhase.TutorialGoodTarget;
        PlayBackgroundMusic();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateScore(int points)
    {
        score += points;
        if (score <= 0) { score = 0; }

        scoreText.text = "Score " + score;
    }

    public void UpdateTargetScore(int points)
    {
        targetScore = points;

        if (targetScoreObject.activeInHierarchy)
        {
            targetScoreText.text = "Target Score:\n" + targetScore;
        }
    }

    // Remove tutorial good target and spawn tutorial bad target
    public void StartPhase2()
    {
        currentPhase = GamePhase.TutorialBadTarget;
        tutorialText1.SetActive(false);
        tutorialText2.SetActive(true);
        targetSpawner.BadTutorialTarget();
    }
    // Remove tutorial bad target and spawn start game target
    public void StartPhase3()
    {
        currentPhase = GamePhase.WaitingToStart;
        tutorialText2.SetActive(false);
        tutorialText3.SetActive(true);
        targetSpawner.StartGameTarget();

        targetScoreObject.SetActive(true); // Putting this here for now so the player is aware of the goal before the game starts
        UpdateTargetScore(targetScore);
        //UpdateTargetScore(4000);
    }
    // Remove start game target and start game. Begin spawning targets and start timer
    public void StartPhase4()
    {
        currentPhase = GamePhase.Playing;
        tutorialText3.SetActive(false);

        gameTimer.StartTimer(timeLimit);

        targetSpawner.BeginSpawning(difficulty);
    }
    // End game. Targets stop spawning and end result is displayed

    public void StartPhase5()
    {
        currentPhase = GamePhase.Finished;
        targetSpawner.StopSpawningTargets();

        if (score >= targetScore)
        {
            victoryText.SetActive(true); // Player Wins
            minigameWon = true;
            PlayWinSFX();
        }
        else
        {
            gameOverText.SetActive(true); // Player Loses
            minigameWon = false;
            PlayLoseSFX();
        }

        StartCoroutine(EndCarnivalShooter());
    }


    private IEnumerator EndCarnivalShooter()
    {
        yield return new WaitForSeconds(5f);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        minigameSceneController.FinishMinigame(minigameWon);
    }


    // ------ Sound and Music ---------
    private void PlayBackgroundMusic()
    {
        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
    public void PlayGoodTargetSFX()
    {
        PlaySFX(goodTargetSFX);
    }
    public void PlayBadTargetSFX()
    {
        PlaySFX(badTargetSFX);
    }
    public void PlayStartGameSFX()
    {
        PlaySFX(startGameSFX);
    }
    public void PlayWinSFX()
    {
        PlaySFX(winSFX);
    }
    public void PlayLoseSFX()
    {
        PlaySFX(loseSFX);
    }

    public void PlayGunSFX()
    {
        PlaySFX(gunSFX);
    }

}
