using UnityEngine;
using TMPro;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class PathChoiceButton : MonoBehaviour
{
    private Button button;
    private GameManager gameManager;
    private BoardSpace targetSpace;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void Setup(GameManager manager, BoardSpace space)
    {
        gameManager = manager;
        targetSpace = space;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        if (gameManager != null && targetSpace != null)
        {
            gameManager.SelectPath(targetSpace);
        }
    }
}
