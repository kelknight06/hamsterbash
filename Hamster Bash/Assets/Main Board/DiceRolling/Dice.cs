using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Dice : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Place Dice Block Object Here")]
    private GameObject diceBlock;

    [SerializeField]
    [Tooltip("Place Dice Roll Button Here")]
    private Button rollDiceButton;

    [SerializeField]
    [Tooltip("Place Start Movement Button Here")]
    private Button startMovementButton;

    private GameManager gameManager;

    private Rigidbody body;

    [SerializeField]
    private float maxRandomForceValue, startRollingForce;

    private float forceX, forceY, forceZ;

    public int diceFaceNum;

    [Header("Audio")]
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip diceRollSound;

    public bool HasResult { get; private set; }
    public bool IsRolling { get; private set; }

    [SerializeField]
    private FaceDetector faceDetector;

    public void Awake()
    {
        Initialize();
    }

    private void OnEnable()
    {
        if (rollDiceButton != null)
        {
            rollDiceButton.onClick.AddListener(OnRollDice);
        }
        if (startMovementButton != null)
        {
            startMovementButton.onClick.AddListener(OnStartMovement);
        }
    }

    private void OnDisable()
    {
        if (rollDiceButton != null)
        {
            rollDiceButton.onClick.RemoveListener(OnRollDice);
        }
        if (startMovementButton != null)
        {
            startMovementButton.onClick.RemoveListener(OnStartMovement);
        }
    }

    private void OnRollDice()
    {
        if (body == null)
        {
            return;
        }

        HasResult = false;

        if (faceDetector != null)
        {
            faceDetector.ResetRecovery();
        }

        IsRolling = true;

        if (audioSource != null && diceRollSound != null)
        {
            audioSource.PlayOneShot(diceRollSound);
        }

        body.isKinematic = false;

        rollDiceButton.gameObject.SetActive(false);

        forceX = Random.Range(0, maxRandomForceValue);
        forceY = Random.Range(0, maxRandomForceValue);
        forceZ = Random.Range(0, maxRandomForceValue);

        body.AddForce(Vector3.up * startRollingForce);
        body.AddTorque(forceX, forceY, forceZ);
    }

    public void OnStartMovement()
    {
        gameManager.MovePlayer(diceFaceNum);
        Destroy(gameObject);
    }

    public void rollValue(int diceValue)
    {
        if (HasResult)
        {
            return;
        }

        diceFaceNum = diceValue;

        HasResult = true;
        IsRolling = false;

        // spawn dice roll result flyby text using diceValue here

        startMovementButton.gameObject.SetActive(true);
    }

    private void Initialize()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        body = diceBlock.GetComponent<Rigidbody>();
        body.isKinematic = true;
        diceBlock.transform.rotation = Random.rotation;
        diceFaceNum = 0;
        HasResult = false;
        IsRolling = false;
    }

    public void JostleDice()
    {
        if (body == null || HasResult)
        {
            return;
        }

        body.isKinematic = false;

        float randomX = Random.Range(-1f, 1f);
        float randomY = Random.Range(-1f, 1f);
        float randomZ = Random.Range(-1f, 1f);

        body.AddForce(Vector3.up * startRollingForce, ForceMode.Impulse);

        body.AddTorque(
            randomX * startRollingForce,
            randomY * startRollingForce,
            randomZ * startRollingForce,
            ForceMode.Impulse
        );
    }
}