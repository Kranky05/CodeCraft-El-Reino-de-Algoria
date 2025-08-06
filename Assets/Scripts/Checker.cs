using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class OrderChecker : MonoBehaviour
{
    public Transform[] slots; // Las casillas
    public string[] correctOrder; // El orden correcto de los nombres de los elementos
    public GameObject successImage;
    public GameObject failureImage;
    public CanvasGroup victoryCanvasGroup;

    private void Start()
    {
        victoryCanvasGroup.alpha = 0;
        victoryCanvasGroup.interactable = false;
        victoryCanvasGroup.blocksRaycasts = false;
    }

    public void CheckOrder()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].childCount == 0 || slots[i].GetChild(0).name != correctOrder[i])
            {
                failureImage.SetActive(true);
                successImage.SetActive(false);
                StartCoroutine(HideFailureImageAfterDelay(4.0f)); // Inicia la corrutina para ocultar la imagen de fallo
                return;
            }
        }
        successImage.SetActive(true);
        failureImage.SetActive(false);
        StartCoroutine(ShowVictoryCanvas()); // Inicia la corrutina para mostrar el canvas de victoria
    }
    public void LoadNextLevel()
    {
        // Reemplaza "NextLevelScene" con el nombre de tu siguiente escena
        SceneManager.LoadScene("Carga2");
    }

    private IEnumerator HideFailureImageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        failureImage.SetActive(false);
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
