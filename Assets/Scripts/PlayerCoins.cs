using UnityEngine;
using TMPro;

public class PlayerCoins : MonoBehaviour
{
    public int coins = 0;
    public AudioClip coinSound;
    [Range(0f, 1f)] public float coinVolume = 0.5f;
    public TextMeshProUGUI coinText;

    AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        UpdateUI();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            coins++;
            if (coinSound != null) audioSource.PlayOneShot(coinSound, coinVolume);
            UpdateUI();
            Destroy(other.gameObject);
        }
    }

    void UpdateUI()
    {
        if (coinText != null) coinText.text = "Pièces : " + coins;
    }
}