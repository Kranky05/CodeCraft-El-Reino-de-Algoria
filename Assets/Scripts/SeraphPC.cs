using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;
    public TMP_Text healthText;
    public SeraphController seraphController;
    public TMP_InputField inputField;

    public AudioSource audioSource; // 🎵 Referencia al AudioSource

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        healthText.text = "Mago Salud: " + currentHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play(); // 🎵 Reproduce el audio al recibir daño
        }

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            seraphController.GameOver(false);
        }

        UpdateHealthUI();
    }
}
