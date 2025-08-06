using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MenuOpciones : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;


    private void Start()
    {
        // Cargar el volumen guardado si existe
        if (PlayerPrefs.HasKey("Volumen"))
        {
            float volumenGuardado = PlayerPrefs.GetFloat("Volumen");
            audioMixer.SetFloat("Volumen", volumenGuardado);
        }

        // Cargar la calidad guardada si existe
        if (PlayerPrefs.HasKey("Calidad"))
        {
            int calidadGuardada = PlayerPrefs.GetInt("Calidad");
            QualitySettings.SetQualityLevel(calidadGuardada);
        }

        // Cargar pantalla completa si se guardó
        if (PlayerPrefs.HasKey("PantallaCompleta"))
        {
            bool pantallaCompleta = PlayerPrefs.GetInt("PantallaCompleta") == 1;
            Screen.fullScreen = pantallaCompleta;
        }
    }

    public void PantallaCompleta(bool pantallaCompleta)
    {
        Screen.fullScreen = pantallaCompleta;
        // Guardar la configuración de pantalla completa
        PlayerPrefs.SetInt("PantallaCompleta", pantallaCompleta ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void CambiarVolumen(float volumen)
    {
        audioMixer.SetFloat("Volumen", volumen);
        // Guardar el volumen en PlayerPrefs
        PlayerPrefs.SetFloat("Volumen", volumen);
        PlayerPrefs.Save();
    }

    public void CambiarCalidad(int index)
    {
        QualitySettings.SetQualityLevel(index);
        // Guardar la calidad en PlayerPrefs
        PlayerPrefs.SetInt("Calidad", index);
        PlayerPrefs.Save();
    }

    public void LoadInicio()
    {
        // Reemplaza "NextLevelScene" con el nombre de tu siguiente escena
        SceneManager.LoadScene("Inicio");
    }
}
