

using UnityEngine;
using TMPro;

public class MathGate : MonoBehaviour
{
    public TMP_Text questionText;
    public TMP_Text answerText;

    private bool isCorrect;
    private int pairID;

    public void Setup(
        string question,
        int answer,
        bool correct,
        int id)
    {
        questionText.text = question + " = ?";
        answerText.text = answer.ToString();

        isCorrect = correct;
        pairID = id;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something entered the gate: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered gate! Correct: " + isCorrect);

            if (MathGameManager.Instance != null)
            {
                MathGameManager.Instance.ChooseGate(
                    isCorrect,
                    pairID
                );
            }
            else
            {
                Debug.LogError("MathGameManager.Instance is NULL!");
            }
        }
        else
        {
            Debug.Log("Object does not have the Player tag.");
        }
    }
}
