using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TipManager : MonoBehaviour
{
    public CanvasGroup instructionsCanvasGroup;
    public Button closeButton;
    public Button tipButton;

    private void Start()
    {
        closeButton.onClick.AddListener(HideInstructions);
        tipButton.onClick.AddListener(ShowInstructions);
      
        instructionsCanvasGroup.interactable = true;
        instructionsCanvasGroup.blocksRaycasts = true;

    }

    public void ShowInstructions()
    {
        StartCoroutine(FadeCanvasGroup(instructionsCanvasGroup, instructionsCanvasGroup.alpha, 1, 0.5f));
    }

    public void HideInstructions()
    {
        StartCoroutine(FadeCanvasGroup(instructionsCanvasGroup, instructionsCanvasGroup.alpha, 0, 0.5f));
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup canvasGroup, float start, float end, float duration)
    {
        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(start, end, elapsedTime / duration);
            yield return null;
        }
        canvasGroup.alpha = end;
        canvasGroup.interactable = end > 0;
        canvasGroup.blocksRaycasts = end > 0;
    }
}
