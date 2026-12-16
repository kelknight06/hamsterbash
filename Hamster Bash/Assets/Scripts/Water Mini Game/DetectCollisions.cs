using Unity.VisualScripting;
using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
    public GameObject leftImage;
    public GameObject rightImage;
    public GameObject middleImage;
   
    private SpawnManager spawnManager;
    public float timeRate = 1f;
    public float speedIncrease = 10.5f;

    public AudioClip badSound;
    public AudioClip pickupSound;
    private AudioSource playerAudio;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnManager = GameObject.Find("Spawn Manager").GetComponent<SpawnManager>();

        playerAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        //Destroy(gameObject);
        
        if (other.gameObject.CompareTag("left object"))
        {
            leftImage.SetActive(true);
            PlayPickupSound();
            Destroy(other.gameObject);
        }
        else if(other.gameObject.CompareTag("right object"))
        {
            rightImage.SetActive(true);
            PlayPickupSound();
            Destroy(other.gameObject);
        }
        else if (other.gameObject.CompareTag("middle object"))
        {
            middleImage.SetActive(true);
            PlayPickupSound();
            Destroy(other.gameObject);
        }
        else if (other.gameObject.CompareTag("bad"))
        {
            PlayBadPickup();
            Destroy(other.gameObject);
            if (spawnManager != null)
            {
                spawnManager.IncreaseTimeRate(speedIncrease);
            }

        }
    }
    void PlayPickupSound()
    {
        if (playerAudio != null && pickupSound != null)
        {
            playerAudio.PlayOneShot(pickupSound, 0.7f);
        }
    }
    void PlayBadPickup()
    {
        if (playerAudio != null && badSound != null)
        {
            playerAudio.PlayOneShot(badSound, 0.7f);
        }
    }
}
