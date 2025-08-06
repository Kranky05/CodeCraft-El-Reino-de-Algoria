using System.Linq;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class BridgeChallenge : MonoBehaviour
{
    public TMP_Text questionText;
    public TMP_InputField inputField;
    public TMP_Text feedbackText;
    public Button submitButton;
    public CanvasGroup victoryCanvasGroup;

    private int currentQuestion = 0;

    // Preguntas y respuestas correctas (código esperado)
    private string[] questions = {
        "Escribe un código que imprima \"Correcto\" si 5 es mayor que 3:",
        "Escribe un código que si 10 es igual a 10, imprima \"Es verdadero\""
    };

    private string[] correctAnswers = {
        "if (5 > 3) {\n    Console.WriteLine(\"Correcto\");\n}",
        "if (10 == 10) {\n    Console.WriteLine(\"Es verdadero\");\n}"
    };

    void Start()
    {
        AskQuestion();
        submitButton.onClick.AddListener(CheckAnswer);
        victoryCanvasGroup.alpha = 0;
        victoryCanvasGroup.interactable = false;
        victoryCanvasGroup.blocksRaycasts = false;
    }

    void AskQuestion()
    {
        if (currentQuestion < questions.Length)
        {
            questionText.text = questions[currentQuestion];
            feedbackText.text = "";
        }
        else
        {
            questionText.text = "¡Has cruzado el puente!";
            inputField.gameObject.SetActive(false);
            submitButton.gameObject.SetActive(false);
            StartCoroutine(ShowVictoryCanvas());
        }
    }

    void CheckAnswer()
    {
        string playerAnswer = inputField.text.Trim();

        // Normalizar el formato del código del jugador para compararlo con la respuesta correcta
        string normalizedPlayerAnswer = NormalizeCode(playerAnswer);
        string normalizedCorrectAnswer = NormalizeCode(correctAnswers[currentQuestion]);

        // Comparar el código normalizado
        if (normalizedPlayerAnswer == normalizedCorrectAnswer)
        {
            feedbackText.text = "¡Respuesta correcta!";
            currentQuestion++;
            inputField.text = "";
            AskQuestion();
           
        }
        else
        {
            feedbackText.text = GenerateFeedback(playerAnswer);
        }
    }

    string NormalizeCode(string code)
    {
        // Eliminar espacios en blanco y líneas nuevas, y normalizar corchetes
        return new string(code.Where(c => !char.IsWhiteSpace(c)).ToArray())
            .Replace("{", "{")
            .Replace("}", "}")
            .Replace(";", ";");
    }

    string GenerateFeedback(string playerAnswer)
    {
        // Verificar si `Console.WriteLine` respeta las mayúsculas
        if (!playerAnswer.Contains("Console.WriteLine"))
        {
            return "Asegúrate de escribir `Console.WriteLine` respetando las mayúsculas.";
        }

        // Verificar si las sentencias terminan con `;`
        if (!playerAnswer.Contains(";"))
        {
            return "Recuerda poner `;` al final de las sentencias.";
        }

        // Retroalimentación general si el código es incorrecto
        return "Respuesta incorrecta. Intenta de nuevo.";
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
    public void LoadNextLevel()
    {
        // Reemplaza "NextLevelScene" con el nombre de tu siguiente escena
        SceneManager.LoadScene("Carga6");
    }
}
