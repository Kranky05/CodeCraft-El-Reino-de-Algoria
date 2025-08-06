using UnityEngine;
using TMPro;

public class PlayerControllerArchi : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;
    public TMP_Text healthText;
    public ArchiController archiController;
    public AudioSource audioSource;


    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        healthText.text = "Salud del Jugador: " + currentHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play(); 
        }

        if (currentHealth <= 0)
        { 
            currentHealth = 0;
            archiController.GameOver(false);
        }
        UpdateHealthUI();
    }
}
