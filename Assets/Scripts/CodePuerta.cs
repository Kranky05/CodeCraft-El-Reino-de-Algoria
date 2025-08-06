using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class VerificarCodigoPuerta : MonoBehaviour
{
    public TMP_InputField inputCodigo; // TMP_InputField donde el jugador escribe su código
    public TextMeshProUGUI feedbackText; // TextMeshProUGUI para mostrar retroalimentación
    public CanvasGroup victoryCanvasGroup;

    void Start()
    {
        victoryCanvasGroup.alpha = 0;
        victoryCanvasGroup.interactable = false;
        victoryCanvasGroup.blocksRaycasts = false;

    
    }
    public void RevisarCodigo()
    {
        string codigoJugador = inputCodigo.text;

        // Simplificar espacios en el código del jugador
        string codigoSimplificado = codigoJugador.Replace(" ", "").Replace("\n", "").Replace("\t", "");

        // Validar las partes esenciales del código
        if (!codigoSimplificado.Contains("List<string>runas=newList<string>();"))
        {
            feedbackText.text = "Recuerda crear una lista de runas correctamente.";
            return;
        }

        if (!codigoSimplificado.Contains("runas.Add(\"Fuego\");") ||
            !codigoSimplificado.Contains("runas.Add(\"Agua\");") ||
            !codigoSimplificado.Contains("runas.Add(\"Tierra\");"))
        {
            feedbackText.text = "Debes agregar las tres runas a la lista usando `runas.Add()`.";
            return;
        }

        if (!codigoSimplificado.Contains("if(runas.Contains(\"Fuego\")&&runas.Contains(\"Agua\")&&runas.Contains(\"Tierra\"))"))
        {
            feedbackText.text = "Debes verificar si la lista contiene las tres runas usando `Contains`.";
            return;
        }

        if (!codigoSimplificado.Contains("Puerta.Abrir();"))
        {
            feedbackText.text = "Recuerda abrir la puerta con `Puerta.Abrir()` cuando las condiciones se cumplan.";
            return;
        }

        if (!codigoSimplificado.Contains("Puerta.Cerrada();"))
        {
            feedbackText.text = "Recuerda usar `Puerta.Cerrada()` en el caso contrario.";
            return;
        }

        // Si todo está correcto
        feedbackText.text = "¡Código correcto! La puerta se ha abierto.";
        Debug.Log("¡Victoria! La puerta se ha abierto.");
    }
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
    public void LoadNextLevel()
    {
        // Reemplaza "NextLevelScene" con el nombre de tu siguiente escena
        SceneManager.LoadScene("Carga10");
    }
}
