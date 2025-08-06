using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class CodeValidator : MonoBehaviour
{
    public TMP_InputField inputField;
    public Button submitButton;
    public CanvasGroup victoryCanvasGroup;
    public Button nextLevelButton;
    public TMP_Text feedbackText;

    private string correctAnswer = "Console.WriteLine(\"Intra codice magicae\");";

    void Start()
    {
        submitButton.onClick.AddListener(CheckAnswer);
        nextLevelButton.onClick.AddListener(LoadNextLevel);
        victoryCanvasGroup.alpha = 0;
        victoryCanvasGroup.interactable = false;
        victoryCanvasGroup.blocksRaycasts = false;
    }

    void CheckAnswer()
    {
        string userInput = inputField.text.Trim();

        if (!userInput.EndsWith(";"))
        {
            feedbackText.text = "Una sentencia siempre debe terminar con ;";
            return;
        }

        if (userInput != correctAnswer)
        {
            string correctFormat = correctAnswer.Replace("Console.WriteLine", "console.writeline");
            if (userInput.ToLower() == correctFormat.ToLower())
            {
                feedbackText.text = "C# respeta mayúsculas en sus instrucciones.";
                return;
            }

            feedbackText.text = "Respuesta incorrecta.";
            return;
        }

        feedbackText.text = "";
        StartCoroutine(ShowVictoryCanvas());
    }

    IEnumerator ShowVictoryCanvas()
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

    void LoadNextLevel()
    {
        // Reemplaza "NextLevelScene" con el nombre de tu siguiente escena
        SceneManager.LoadScene("Carga");
    }
}
