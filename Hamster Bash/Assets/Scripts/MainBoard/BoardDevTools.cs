
using UnityEngine;
using UnityEngine.InputSystem;

public class BoardDevTools : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerBoardMovement playerMovement;
    [SerializeField] private BoardManager boardManager;

    [Header("Testing Values")]
    [SerializeField] private int seedPointsToSet = 100;
    [SerializeField] private int destinationSpaceID = 25;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // F1: Set Seed Points to the Inspector value.
        if (Keyboard.current.f1Key.wasPressedThisFrame)
        {
            gameManager.SetSeedPointsForTesting(seedPointsToSet);
        }

        // F2: Teleport to the Inspector-selected Space ID.
        if (Keyboard.current.f2Key.wasPressedThisFrame)
        {
            BoardSpace destination = boardManager.GetSpaceID(destinationSpaceID);

            if (destination != null)
            {
                playerMovement.TeleportToSpace(destination);
                playerMovement.TeleportToSpace(destination);
                gameManager.UpdateDicePosition();
            } else
            {
                Debug.LogWarning("Developer tool: Space ID " + destinationSpaceID + " was not found!");
            }
        }
    }
}
