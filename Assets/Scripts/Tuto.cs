using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TutorialController : MonoBehaviour
{
    public CanvasGroup tutorialCanvasGroup;
    public Button closeButton; // Referencia al botón en el texto interactivo
    public float buttonDelay = 5.0f; // Tiempo de espera antes de mostrar el botón

    void Start()
    {
        closeButton.gameObject.SetActive(false); // Oculta el botón al inicio
        tutorialCanvasGroup.alpha = 1; // Asegúrate de que el Canvas Group sea visible al inicio
        tutorialCanvasGroup.interactable = true;
        tutorialCanvasGroup.blocksRaycasts = true;

        StartCoroutine(ShowButtonAfterDelay(buttonDelay));
    }

    IEnumerator ShowButtonAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        closeButton.gameObject.SetActive(true); // Muestra el botón después del retraso
        closeButton.onClick.AddListener(HideTutorial);
    }

    void HideTutorial()
    {
        StartCoroutine(FadeOutTutorial());
    }

    IEnumerator FadeOutTutorial()
    {
        float duration = 1.0f; // Duración de la transición en segundos
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            tutorialCanvasGroup.alpha = 1 - Mathf.Clamp01(elapsedTime / duration);
            yield return null;
        }

        tutorialCanvasGroup.interactable = false;
        tutorialCanvasGroup.blocksRaycasts = false;
    }
}
