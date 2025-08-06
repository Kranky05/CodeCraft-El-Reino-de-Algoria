using UnityEngine;
using System.Text.RegularExpressions;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class SwitchChallengeValidator : MonoBehaviour
{
    public TMP_InputField textField; // Referencia al InputField donde el usuario ingresa el código
    public TMP_Text feedbackText; // Referencia al texto de feedback
    public Button submitButton; // Referencia al botón de enviar
    public CanvasGroup victoryCanvasGroup;
    public GameObject gameOverScreen; // Referencia al GameObject de Game Over
    private int attemptCount = 0; // Contador de intentos

    void Start()
    {
        submitButton.onClick.AddListener(ValidateCode); // Asignar la función de validación al botón de enviar

        victoryCanvasGroup.alpha = 0;
        victoryCanvasGroup.interactable = false;
        victoryCanvasGroup.blocksRaycasts = false;

        gameOverScreen.SetActive(false); // Ocultar la pantalla de Game Over al inicio
    }

    // Método llamado cuando se presiona el botón de enviar para validar el código
    public void ValidateCode()
    {
        // Obtener el texto ingresado por el usuario y eliminar los espacios
        string userInput = textField.text;
        userInput = Regex.Replace(userInput, @"\s+", ""); // Eliminar todos los espacios

        // Definir las expresiones esperadas y eliminar los espacios
        string expectedCode = "switch(tipoDeElemento){case\"fuego\":AtacarConAgua()" +
            ";break;case\"agua\":AtacarConElectricidad();break;case\"tierra\":AtacarConViento();" +
            "break;case\"aire\":AtacarConTierra();break;default:AtacarConHechizoNeutro();break;}";
        expectedCode = Regex.Replace(expectedCode, @"\s+", ""); // Eliminar todos los espacios

        // Verificar si hay errores en el código
        bool hasSemicolonError = !userInput.Contains(";");
        bool hasBracesError = !userInput.Contains("{") || !userInput.Contains("}");
        bool hasErrors = hasSemicolonError || hasBracesError;

        // Mostrar mensajes de error en el feedbackText
        if (hasErrors)
        {
            attemptCount++; // Incrementar el contador de intentos
            if (attemptCount >= 2)
            {
                // Mostrar pantalla de Game Over si hay dos intentos fallidos
                ShowGameOverScreen();
                return;
            }

            if (hasSemicolonError && hasBracesError)
            {
                feedbackText.text = "Recuerda que en C Sharp cerramos con ; y verifica las aperturas y cierres de {}.";
            }
            else if (hasSemicolonError)
            {
                feedbackText.text = "Recuerda que en C Sharp cerramos con ;.";
            }
            else if (hasBracesError)
            {
                feedbackText.text = "Verifica tus aperturas y cierres de {}.";
            }
        }
        else
        {
            feedbackText.text = "¡Correcto! El código es válido.";
            StartCoroutine(ShowVictoryCanvas());
        }

        // Mostrar el feedback solo con texto
        StartCoroutine(ShowFeedback());
    }

    // Reiniciar nivel
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Mostrar la pantalla de Game Over
    private void ShowGameOverScreen()
    {
        gameOverScreen.SetActive(true); // Mostrar el GameObject de Game Over
    }

    // Mostrar la pantalla de victoria
    private IEnumerator ShowVictoryCanvas()
    {
        float duration = 2.0f; // Duración de la transición en segundos
        float elapsedTime = 0;

        // Asegurarte de que el CanvasGroup no interactúe mientras es invisible
        victoryCanvasGroup.interactable = false;
        victoryCanvasGroup.blocksRaycasts = false;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            victoryCanvasGroup.alpha = Mathf.Clamp01(elapsedTime / duration);
            yield return null;
        }

        // Cuando el CanvasGroup es completamente visible, lo haces interactivo
        victoryCanvasGroup.interactable = true;
        victoryCanvasGroup.blocksRaycasts = true;
    }

    private IEnumerator ShowFeedback()
    {
        feedbackText.gameObject.SetActive(true); // Asegurarse de que el texto de feedback esté visible
        yield return new WaitForSeconds(5); // Esperar 5 segundos
        feedbackText.gameObject.SetActive(false); // Ocultar el texto de feedback
    }
    public void LoadNextLevel()
    {
        // Reemplaza "NextLevelScene" con el nombre de tu siguiente escena
        SceneManager.LoadScene("Carga9");
    }
}
