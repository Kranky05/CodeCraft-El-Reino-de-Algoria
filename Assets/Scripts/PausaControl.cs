using UnityEngine;

public class PausaControlador : MonoBehaviour
{
    public GameObject menuPausaUI; // Asigna aquí el objeto del menú de pausa (Canvas)

    private bool juegoPausado = false;

    void Update()
    {
        // Detecta si el jugador presiona la tecla Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
            {
                ReanudarJuego();
            }
            else
            {
                PausarJuego();
            }
        }
    }

    void PausarJuego()
    {
        // Pausa el tiempo del juego
        Time.timeScale = 0f;
        juegoPausado = true;
        // Muestra el menú de pausa
        menuPausaUI.SetActive(true);
    }

    public void ReanudarJuego()
    {
        // Reanuda el tiempo del juego
        Time.timeScale = 1f;
        juegoPausado = false;
        // Oculta el menú de pausa
        menuPausaUI.SetActive(false);
    }

}
