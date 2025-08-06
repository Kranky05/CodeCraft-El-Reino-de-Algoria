using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChanger8 : MonoBehaviour
{
    public float delay = 10.0f;

    void Start()
    {
        StartCoroutine(ChangeSceneAfterDelay());
    }

    IEnumerator ChangeSceneAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene("Nivel3.1");
    }
}
