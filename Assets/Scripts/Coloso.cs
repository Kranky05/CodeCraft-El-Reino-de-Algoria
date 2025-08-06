using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class BossChallenge : MonoBehaviour
{
    public int magoVida = 100; // Vida actual del mago
    public int magoVidaMaxima = 100; // Vida máxima del mago
    public int colosoVida = 1000; // Vida actual del coloso
    public int colosoVidaMaxima = 1000; // Vida máxima del coloso
    public bool pocionCuracion = false; // Indica si la poción curativa ha sido utilizada

    public TMP_InputField codeInput; // Campo de texto para ingresar el código (TextMeshPro)
    public TMP_Text feedbackText; // Texto para mostrar mensajes de retroalimentación (TextMeshPro)
    public TMP_Text magoVidaText; // Texto para mostrar la vida del mago
    public TMP_Text colosoVidaText; // Texto para mostrar la vida del coloso

    public GameObject tutorialPanel; // Panel del tutorial
    public Button closeTutorialButton; // Botón para cerrar el tutorial
    public Button tipButton; // Botón para abrir el tutorial
    public Button validateButton; // Botón para validar el código
    public GameObject coloso; // Referencia al objeto del coloso
    public Animator colosoAnimator; // Componente Animator del coloso
    public AudioSource colosoAttackAudioSource; // Fuente de audio para el ataque del coloso
    public AudioSource colosoDeathAudioSource; // Fuente de audio para la muerte del coloso

    public GameObject gameOverPanel; // Panel de Game Over
    public Button retryButton; // Botón Retry para reiniciar el nivel

    private float attackInterval = 10f; // Intervalo de ataque del coloso
    private Coroutine attackRoutine; // Rutina de ataques del coloso
    private bool tutorialClosed = false; // Indica si el tutorial ha sido cerrado
    public CanvasGroup victoryCanvasGroup;

    void Start()
    {
        validateButton.onClick.AddListener(ValidateCode); // Asignar el método de validación al botón
        closeTutorialButton.onClick.AddListener(CloseTutorial); // Evento para cerrar el tutorial
        tipButton.onClick.AddListener(ShowTutorial); // Evento para mostrar el tutorial
        retryButton.onClick.AddListener(RetryLevel); // Asignar el botón Retry
        ShowTutorial(); // Mostrar el tutorial al inicio
        UpdateLifeTexts(); // Mostrar la vida inicial
        victoryCanvasGroup.alpha = 0;
        victoryCanvasGroup.interactable = false;
        victoryCanvasGroup.blocksRaycasts = false;

        // Desactivar el panel de Game Over al inicio
        gameOverPanel.SetActive(false);

        // Obtén el componente AudioSource para el ataque del coloso
        colosoAttackAudioSource = coloso.GetComponent<AudioSource>();
    }

    private IEnumerator ShowVictoryCanvas()
    {
        float duration = 2.0f; // Duración de la transición en segundos
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            victoryCanvasGroup.alpha = Mathf.Clamp01(elapsedTime / duration);
            yield return null;
        }

        victoryCanvasGroup.interactable = true;
        victoryCanvasGroup.blocksRaycasts = true;
    }

    IEnumerator ColosoAttack() // Rutina de ataque del coloso
    {
        while (true) // Ataque del coloso cada 10 segundos
        {
            yield return new WaitForSeconds(attackInterval);
            if (colosoVida > 0) // Solo ataca si está vivo
            {
                colosoAnimator.SetTrigger("Attack"); // Iniciar animación de ataque
                colosoAttackAudioSource.Play(); // Reproducir el sonido de ataque
                magoVida -= 10; // El mago pierde vida por el ataque
                feedbackText.text = "El coloso te ataca. Pierdes 10 de vida.";
                UpdateLifeTexts(); // Actualizar la vida
                CheckMagoHealth(); // Verificar la salud del mago
            }
        }
    }

    void ValidateCode()
    {
        string userInput = codeInput.text.Replace(" ", "").Replace("\n", "").Replace("\r", ""); // Normalizar el código

        if (userInput == "DesactivarDefensas();ReducirArmadura(10);")
        {
            colosoVida -= 100;
            feedbackText.text = "Desactivaste las defensas. El coloso pierde 100 de vida.";
        }
        else if (userInput == "CodificarArmadura();DañoCentral(300);")
        {
            colosoVida -= 300;
            feedbackText.text = "¡Ataque de codificación maestro exitoso! El coloso pierde 300 de vida.";
        }
        else if (userInput == "pocion.curacion=true;")
        {
            if (!pocionCuracion)
            {
                pocionCuracion = true;
                magoVida += 30;
                feedbackText.text = "Has usado la poción curativa. Tu vida aumenta en 30.";
            }
            else
            {
                feedbackText.text = "Poción tomada, no quedan más.";
            }
        }
        else
        {
            magoVida -= 5;
            feedbackText.text = "Código incorrecto. Pierdes 5 de vida.";
        }

        // Limpiar el campo de entrada
        codeInput.text = "";

        // Actualizar textos de vida y verificar salud
        UpdateLifeTexts();
        CheckColosoHealth();
        CheckMagoHealth();
    }

    void CheckColosoHealth()
    {
        if (colosoVida <= 0)
        {
            feedbackText.text = "¡El coloso ha sido derrotado!";
            coloso.SetActive(false);
            colosoDeathAudioSource.Play(); // Reproducir sonido de muerte del coloso
            StopCoroutine(attackRoutine);
            StartCoroutine(ShowVictoryCanvas());
        }
    }

    void CheckMagoHealth()
    {
        if (magoVida <= 0)
        {
            feedbackText.text = "Has sido derrotado. ¡Intenta de nuevo!";
            StopCoroutine(attackRoutine);

            // Mostrar el panel de Game Over
            gameOverPanel.SetActive(true);
        }
    }

    void RetryLevel()
    {
        // Recargar el nivel actual
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ShowTutorial()
    {
        tutorialPanel.SetActive(true);
    }

    void CloseTutorial()
    {
        tutorialPanel.SetActive(false);
        tutorialClosed = true;
        StartAttackRoutine();
    }

    void StartAttackRoutine()
    {
        if (tutorialClosed && attackRoutine == null)
        {
            attackRoutine = StartCoroutine(ColosoAttack());
        }
    }

    void UpdateLifeTexts()
    {
        magoVidaText.text = "Mago Vida: " + magoVida + "/" + magoVidaMaxima;
        colosoVidaText.text = "Coloso Vida: " + colosoVida + "/" + colosoVidaMaxima;
    }
    public void LoadNextLevel()
    {
        // Reemplaza "NextLevelScene" con el nombre de tu siguiente escena
        SceneManager.LoadScene("Carga4");
    }
}
