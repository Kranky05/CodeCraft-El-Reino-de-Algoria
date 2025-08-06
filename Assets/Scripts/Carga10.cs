using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChanger10 : MonoBehaviour
{
    public float delay = 10.0f;

    void Start()
    {
        StartCoroutine(ChangeSceneAfterDelay());
    }

    IEnumerator ChangeSceneAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene("BossFinal");
    }
}
