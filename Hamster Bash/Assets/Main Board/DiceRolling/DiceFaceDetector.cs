using UnityEngine;

public class FaceDetector : MonoBehaviour
{
    [SerializeField]
    private GameObject diceBlock;
    [SerializeField]
    private Dice dice;

    [Header("Dice Recovery")]
    [SerializeField]
    private float recoveryDelay = 1f;

    [SerializeField]
    private int maxRecoveryAttempts = 5;

    private float stoppedTimer;
    private int recoveryAttempts;

    private void OnTriggerStay(Collider other)
    {
        if (diceBlock == null || dice == null)
        {
            return;
        }

        Rigidbody diceBody = diceBlock.GetComponent<Rigidbody>();

        if (diceBody == null)
        {
            return;
        }

        // Stop checking once a valid result has been detected
        if (dice.HasResult)
        {
            return;
        }

        // Check whether the dice has stopped moving
        bool isStopped =
            diceBody.linearVelocity.sqrMagnitude < 0.001f &&
            diceBody.angularVelocity.sqrMagnitude < 0.001f;

        if (isStopped && dice.IsRolling)
        {
            stoppedTimer += Time.deltaTime;

            // Attempt to free the dice if it remains stuck
            if (stoppedTimer >= recoveryDelay &&
                recoveryAttempts < maxRecoveryAttempts)
            {
                dice.JostleDice();

                recoveryAttempts++;
                stoppedTimer = 0f;
            }
        }
        else
        {
            stoppedTimer = 0f;
        }

        // Detect the dice face once it has stopped
        if (isStopped)
        {
            if (int.TryParse(other.name, out int faceNumber))
            {
                dice.rollValue(faceNumber);
            }
        }
    }
    public void ResetRecovery()
    {
        stoppedTimer = 0f;
        recoveryAttempts = 0;
    }
}