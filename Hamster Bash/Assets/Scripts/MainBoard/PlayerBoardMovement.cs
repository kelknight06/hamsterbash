using System.Collections;
using UnityEngine;

public class PlayerBoardMovement : MonoBehaviour
{
    [SerializeField]
    private GameManager gameManager;

    [Header("Board References")]
    [SerializeField]
    private BoardManager boardManager;
    [SerializeField]
    private BoardSpace currentSpace;
    [SerializeField]
    private Transform hamsterModel;
    [SerializeField]
    private float hamsterRotationOffset = 90f;

    [Header("Movement Settings")]
    [SerializeField]
    [Tooltip("How quickly player object moves between spaces")]
    private float moveSpeed = 5f;
    [SerializeField]
    [Tooltip("Offset players height to meet board floor")]
    private float heightOffset = 1f;


    private int remainingSpaces;
    private BoardSpace selectedPath;

    private bool isMoving = false;

    public BoardSpace CurrentSpace => currentSpace;
    public bool IsMoving => isMoving;

    [Header("Movement Audio")]
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip spaceMovementSound;
    [SerializeField]
    private AudioClip startMovementSound;

    private Animator hamBounce;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hamBounce = GetComponentInChildren<Animator>();
        // Confirm player has starting position.
        if (currentSpace == null && boardManager != null)
        {
            currentSpace = boardManager.StartingSpace;
        }
        if (currentSpace == null)
        {
            Debug.LogError("Player has no starting space!", this);
            return;
        }

        // Place player at their starting space
        transform.position = currentSpace.transform.position + Vector3.up * heightOffset;

        gameManager.UpdateBoardMusic(currentSpace);
        gameManager.UpdateDifficulty(currentSpace);

    }

    // Begin moving player set number of spaces
    public void MovePlayer(int spacesToMove)
    {
        // Check if player is already moving
        if (isMoving)
        {
            Debug.LogWarning("Player is already moving!");
            return;
        }
        // Check if number of spaces to move given is greater than 0
        if (spacesToMove <= 0)
        {
            Debug.LogWarning("Movement must be greater than zero!");
            return;
        }
        // Check if player movement is missing necessary references
        if (currentSpace == null || boardManager == null)
        {
            Debug.LogError("Player movement is missing references!");
            return;
        }
        // Play dice result sound when movement begins
        if (audioSource != null && startMovementSound != null)
        {
            audioSource.PlayOneShot(startMovementSound);
        }
        // Using a coroutine to handle smooth player movement along board
        StartCoroutine(MoveAlongBoard(spacesToMove));
    }

    // Player picks a path to go down
    public void ChoosePath(BoardSpace space)
    {
        selectedPath = space;
    }

    private IEnumerator MoveAlongBoard(int spacesToMove)
    {
        isMoving = true;
        remainingSpaces = spacesToMove;
        bool endgameTriggered = false;

        gameManager.UpdateRemainingSpaces(remainingSpaces);

        if (hamBounce != null) hamBounce.SetBool("hamMove", true);

        while (remainingSpaces > 0)
        {
            // Get available space destinations
            var connections = boardManager.GetConnectedSpaces(currentSpace);
            // Check if no connections available
            if (connections.Count == 0)
            {
                Debug.Log("No more connected spaces!");
                break;
            }

            BoardSpace nextSpace;

            // If there are any branching paths, handle it here:
            if (connections.Count > 1)
            {
                Debug.Log("Reached Branching Path!");

                if (hamBounce != null) hamBounce.SetBool("hamMove", false);

                gameManager.HideRemainingSpaces();

                gameManager.RequestPathChoice(connections);

                selectedPath = null;

                while (selectedPath == null)
                {
                    yield return null;
                }

                nextSpace = selectedPath;

                gameManager.UpdateRemainingSpaces(remainingSpaces);

                if (hamBounce != null) hamBounce.SetBool("hamMove", true);
            }
            else
            {
                nextSpace = connections[0];

            }

            // Move towards next space
            Vector3 destination = nextSpace.transform.position + Vector3.up * heightOffset;
                  
            while (transform.position != destination)
            {
                // Calculate direction towards the next space
                Vector3 direction = destination - transform.position;
                direction.y = 0f;

                // Rotate hamster to face the movement direction
                if (direction.sqrMagnitude > 0.001f && hamsterModel != null)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, hamsterRotationOffset, 0f);

                    hamsterModel.rotation = Quaternion.Slerp(hamsterModel.rotation, targetRotation, 10f * Time.deltaTime);
                }

                transform.position = Vector3.MoveTowards(transform.position, destination, moveSpeed * Time.deltaTime);
                           
                yield return null;
            }
            

            // Snap to destination
            transform.position = destination;

                   
            // Update player current space
            currentSpace = nextSpace;
            gameManager.UpdateBoardMusic(currentSpace);
            gameManager.UpdateDifficulty(currentSpace);
            remainingSpaces--;

            // Play sound when reaching a space
            PlayMovementSound();

            // Update remaining spaces UI
            gameManager.UpdateRemainingSpaces(remainingSpaces);

            // Check whether the player reached an Exit Space
            if (currentSpace.spaceType == SpaceType.Exit)
            {
                Debug.Log("Player reached the Exit Space!");

                gameManager.RequestExitConfirmation();

                // Pause movement until the player makes a decision
                while (!gameManager.ExitDecisionMade)
                {
                    yield return null;
                }

                // Stop movement if the player successfully started the endgame
                if (gameManager.EndgameStarted)
                {
                    endgameTriggered = true;
                    break;
                }
            }

            Debug.Log("Player reached Space " + currentSpace.spaceID);
            Debug.Log("Remaining movement: " + remainingSpaces);
        }

        if (hamBounce != null) hamBounce.SetBool("hamMove",false);
    
        isMoving = false;

        gameManager.HideRemainingSpaces();

        Debug.Log("Movement finished. Current Space: " + currentSpace.spaceID);

        // Only process the final landing if the endgame did not already start.
        if (!endgameTriggered)
        {
            gameManager.OnPlayerLanded(currentSpace);
        }
    }

    private void PlayMovementSound()
    {
        if (audioSource != null && spaceMovementSound != null)
        {
            audioSource.PlayOneShot(spaceMovementSound);
        }
    }

    public void TeleportToSpace(BoardSpace destination)
    {
        if (isMoving)
        {
            Debug.LogWarning("Cannot teleport while player is moving!");
            return;
        }

        if (destination == null)
        {
            Debug.LogError("Teleport destination is missing!");
            return;
        }

        currentSpace = destination;
        selectedPath = null;

        transform.position = destination.transform.position + Vector3.up * heightOffset;

        gameManager.UpdateBoardMusic(currentSpace);
        gameManager.UpdateDifficulty(currentSpace);

        Debug.Log("Developer tool: Teleported to Space " + destination.spaceID);
    }
}
