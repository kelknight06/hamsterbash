using UnityEngine;
using TMPro;

public class MatchingBlock : MonoBehaviour, IInteractable
{
    [SerializeField] private AudioClip boxFlip;
    [SerializeField] private AudioClip boxMatch;
    public int blockID;
    public int symbolNumber;

    private AudioSource audioSource;

    public TextMeshPro symbolText;

    public Renderer blockRenderer;
    public Color matchedColor = Color.green;

    private bool isRevealed = false;
    private bool isMatched = false;
    private Color originalColor;

    public bool IsMatched => isMatched;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (blockRenderer != null)
        {
            originalColor = blockRenderer.material.color;
        }

        if (symbolText != null)
        {
            symbolText.gameObject.SetActive(false);
        }
    }

    public void Interact()
    {
        if (isMatched)
        {
            return;
        }

        FindAnyObjectByType<MatchingManager>().SelectBlock(this);

        Debug.Log("block " + blockID + " revealed the symbol" + symbolNumber);
        Debug.Log("Block " + blockID + " interacted with!");
        Debug.Log("Symbol number: " + symbolNumber);
    }

    public void SetMatched()
    {
        isMatched = true;
        isRevealed = true;

        if (symbolText != null)
        {
            symbolText.text = symbolNumber.ToString();
            symbolText.gameObject.SetActive(true);
            audioSource.clip = boxMatch;
            audioSource.Play();
        }

        if (blockRenderer != null)
        {
            blockRenderer.material.color = matchedColor;
        }
        Debug.Log("Block " + blockID + " is matched!!!!");
    }

    public void RevealSymbol()
    {
        isRevealed = true;
        
        if (symbolText != null)
        {
            symbolText.text = symbolNumber.ToString();
            symbolText.gameObject.SetActive(true);
            audioSource.clip = boxFlip;
            audioSource.Play();
        }
    }

    public void HideSymbol()
    {
        if (isMatched)
        {
            return;
        }
        
        isRevealed = false;

        if (symbolText != null)
        {
            symbolText.gameObject.SetActive(false);
        }
    }

    public void ResetBlock()
    {
        isMatched = false;
        isRevealed = false;
        if (blockRenderer != null)
        {
        blockRenderer.material.color = originalColor;
        }
        if (symbolText != null)
        {
            symbolText.gameObject.SetActive(false);
        }
    }
}
