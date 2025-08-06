using UnityEngine;
using System.Text.RegularExpressions;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class TextFieldValidator : MonoBehaviour
{
    public TMP_InputField textField; // Referencia al InputField donde el usuario ingresa el código
    public TMP_Text feedbackText; // Referencia al texto de feedback
    public Image feedbackImage; // Referencia a la imagen de feedback
    public Button submitButton; // Referencia al botón de enviar
    public CanvasGroup victoryCanvasGroup;

        
    
    void Start()
    {
        feedbackImage.gameObject.SetActive(false); // Asegúrate de que la imagen de feedback esté oculta al inicio
        submitButton.onClick.AddListener(ValidateCode); // Asignar la función de validación al evento Click del botón de enviar
        victoryCanvasGroup.alpha = 0;
        victoryCanvasGroup.interactable = false;
        victoryCanvasGroup.blocksRaycasts = false;
    }

    // Método llamado cuando se presiona el botón de enviar para validar el código
    public void ValidateCode()
    {
        // Obtener el texto ingresado por el usuario y eliminar los espacios
        string userInput = textField.text;
        userInput = Regex.Replace(userInput, @"\s+", ""); // Eliminar todos los espacios

        // Definir las expresiones esperadas y eliminar los espacios
        string expectedCode = "intmagiaPura=1000;intmagiaOscura=2000;intpoderNecesario=magiaOscura- magiaPura;Console.WriteLine(poderNecesario);";
        expectedCode = Regex.Replace(expectedCode, @"\s+", ""); // Eliminar todos los espacios

        // Verificar si hay errores en el código
        bool hasCapitalizationError = !userInput.Contains("Console.WriteLine");
        bool hasSemicolonError = !userInput.EndsWith(";");
        bool hasErrors = hasCapitalizationError || hasSemicolonError;

        // Mostrar mensajes de error en el feedbackText
        if (hasErrors)
        {
            if (hasCapitalizationError && hasSemicolonError)
            {
                feedbackText.text = "El código es incorrecto. Verifica el Tip e intenta nuevamente";
            }
            else if (hasCapitalizationError)
            {
                feedbackText.text = "Recuerda que C# distingue mayúsculas y minúsculas en los nombres de las funciones.";
            }
            else if (hasSemicolonError)
            {
                feedbackText.text = "Recuerda que toda sentencia en C# debe terminar con un punto y coma (;).";
            }
        }
        else
        {
            feedbackText.text = "¡Correcto! El código es válido.";
            StartCoroutine(ShowVictoryCanvas());
        }

        // Mostrar el feedback con la imagen
        StartCoroutine(ShowFeedback());
    }
    public void LoadNextLevel()
    {
        // Reemplaza "NextLevelScene" con el nombre de tu siguiente escena
        SceneManager.LoadScene("Carga3");
    }

    private IEnumerator ShowFeedback()
    {
        feedbackImage.gameObject.SetActive(true); // Mostrar la imagen de feedback
        feedbackText.gameObject.SetActive(true); // Asegurarse de que el texto de feedback también esté visible
        yield return new WaitForSeconds(5); // Esperar 5 segundos
        feedbackImage.gameObject.SetActive(false); // Ocultar la imagen de feedback
        feedbackText.gameObject.SetActive(false); // Ocultar el texto de feedback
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
