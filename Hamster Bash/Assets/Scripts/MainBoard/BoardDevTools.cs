
using UnityEngine;
using UnityEngine.InputSystem;

public class BoardDevTools : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerBoardMovement playerMovement;

    [Header("Testing Destination")]
    [SerializeField] private BoardSpace endingTestSpace;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // F1: Give the player 9999 Seed Points.
        if (Keyboard.current.f1Key.wasPressedThisFrame)
        {
            gameManager.SetSeedPointsForTesting(9999);
        }

        // F2: Move the player near the ending.
        if (Keyboard.current.f2Key.wasPressedThisFrame)
        {
            playerMovement.TeleportToSpace(endingTestSpace);
        }
    }
}
