
using UnityEngine;

public class BoardMusicManager : MonoBehaviour
{
    [Header("Music Settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip area1Music;
    [SerializeField] private AudioClip area2Music;
    [SerializeField] private AudioClip area3Music;

    private int currentArea = -1;

    public void UpdateMusicForSpace(BoardSpace space)
    {
        if (space == null)
            return;

        int newArea;

        if (space.spaceID < 14)
        {
            newArea = 1;
        } else if (space.spaceID <= 23)
        {
            newArea = 2;
        } else
        {
            newArea = 3;
        }

        // Don't restart music if we're already in this area.
        if (newArea == currentArea)
            return;

        AudioClip newTrack = null;

        switch (newArea)
        {
            case 1:
                newTrack = area1Music;
                break;

            case 2:
                newTrack = area2Music;
                break;

            case 3:
                newTrack = area3Music;
                break;
        }

        if (audioSource == null)
        {
            Debug.LogError("Board Music Manager is missing its AudioSource!");
            return;
        }

        if (newTrack == null)
        {
            Debug.LogWarning("No music assigned for Area " + newArea);
            currentArea = newArea;
            return;
        }

        audioSource.Stop();
        audioSource.clip = newTrack;
        audioSource.Play();

        currentArea = newArea;

        Debug.Log("Entered Area " + newArea + ". Changing background music.");
    }

    public void StopMusic()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }

        // Reset this so the correct track can start again when we return.
        currentArea = -1;
    }
}
