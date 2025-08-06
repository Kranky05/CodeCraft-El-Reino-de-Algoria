using UnityEngine;
using TMPro;
using System.Collections;

public class Typewriter : MonoBehaviour
{
    public TMP_Text typewriterText;
    public float typingSpeed = 0.05f; // Velocidad de escritura (en segundos por letra)
    private string fullText;

    void Start()
    {
        fullText = typewriterText.text;
        typewriterText.text = ""; // Comienza con el texto vacío
        StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        foreach (char letter in fullText.ToCharArray())
        {
            typewriterText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}
