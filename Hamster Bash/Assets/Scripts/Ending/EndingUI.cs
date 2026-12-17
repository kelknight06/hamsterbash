
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingSceneUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI seedPointsText;


    [Header("Scene Settings")]
    [SerializeField]
    private string titleSceneName = "Title";

    private void Start()
    {
        if (seedPointsText != null)
            seedPointsText.text =
                "Final Seed Points: " + EndingData.FinalSeedPoints;
    }

    public void ReturnToTitle()
    {
        SceneManager.LoadScene(titleSceneName);
    }

    public void EndGame()
    {
        Debug.Log("Player chose to end the game.");

        Application.Quit();
    }
}
