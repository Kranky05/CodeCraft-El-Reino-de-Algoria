using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

public class SimonDice : MonoBehaviour
{
    public Button[] buttons; // Los botones del juego
    public TMP_Text instructionText; // Texto para mostrar instrucciones
    public GameObject inputPanel; // El panel con el InputField y el botón
    public TMP_InputField inputField; // Campo de entrada para el comando
    public Button submitButton; // Botón para enviar el comando
    public int initialSequenceLength = 3; // Longitud inicial de la secuencia
    private List<int> sequence; // Lista para almacenar la secuencia de botones
    private int currentStep = 0; // Paso actual en la secuencia
    private bool isPlayerTurn = false; // Indica si es el turno del jugador
    public CanvasGroup victoryCanvasGroup;

    void Start()
    {
        sequence = new List<int>();
        GenerateSequence();
        StartCoroutine(DisplaySequence());
        inputPanel.SetActive(false); // Asegurarse de que el panel de entrada esté desactivado al comienzo
        victoryCanvasGroup.alpha = 0;
        victoryCanvasGroup.interactable = false;
        victoryCanvasGroup.blocksRaycasts = false;
    }

    void GenerateSequence()
    {
        sequence.Clear();
        for (int i = 0; i < initialSequenceLength; i++)
        {
            int randomIndex = Random.Range(0, buttons.Length);
            sequence.Add(randomIndex);
        }
    }

    IEnumerator DisplaySequence()
    {
        instructionText.text = "Observa la secuencia";
        isPlayerTurn = false;
        currentStep = 0;

        foreach (int index in sequence)
        {
            buttons[index].image.color = Color.green; // Indicar que el botón está activo
            yield return new WaitForSeconds(0.5f); // Esperar
            buttons[index].image.color = Color.white; // Restaurar el color original
            yield return new WaitForSeconds(0.5f); // Esperar
        }

        instructionText.text = "Repite la secuencia";
        isPlayerTurn = true; // Ahora es el turno del jugador
    }

    public void OnButtonClick(int buttonIndex)
    {
        if (isPlayerTurn)
        {
            if (buttonIndex == sequence[currentStep])
            {
                currentStep++; // Paso correcto

                if (currentStep >= sequence.Count) // El jugador completó la secuencia
                {
                    instructionText.text = "¡Bien hecho! Ahora conjura el hechizo 'awake' para despertar al Gólem. Coloca al elemento (golem) acompañad de un punto y awake. Por ejemplo: mago.awake;";
                    inputPanel.SetActive(true); // Activar el panel de entrada
                    submitButton.onClick.AddListener(OnSubmit); // Asignar el evento al botón
                    isPlayerTurn = false; // El jugador ya no está repitiendo la secuencia
                }
            }
            else
            {
                instructionText.text = "Error. Vuelve a intentarlo.";
                GenerateSequence(); // Reiniciar la secuencia
                StartCoroutine(DisplaySequence()); // Mostrar la nueva secuencia
            }
        }
    }

    public void OnSubmit()
    {
        string userInput = inputField.text.Trim().ToLower(); // Convertir a minúsculas y eliminar espacios en blanco
        string expectedCommand = "golem.awake();"; // Asegúrate de que esta cadena esté en minúsculas

        if (userInput == expectedCommand)
        {
            instructionText.text = "¡Despertaste al Gólem protector!";
            StartCoroutine(ShowVictoryCanvas());
        }
        else
        {
            instructionText.text = "Comando incorrecto. Recuerda, llama elemento.acción();.";
        }
    }
    public void LoadNextLevel()
    {
        // Reemplaza "NextLevelScene" con el nombre de tu siguiente escena
        SceneManager.LoadScene("Carga5");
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

}
