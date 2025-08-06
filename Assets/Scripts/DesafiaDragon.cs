using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Text.RegularExpressions;

public class DragonBattle2D : MonoBehaviour
{
    public CanvasGroup victoryCanvasGroup;
    public TMP_InputField codeInputField;
    public TMP_InputField codeInputField2;
    public Image pergamino;
    public TMP_Text dialogText;
    public Button actionButton;
    public Image runesImage; // Añadir referencia a la imagen de runas
    public Image ingredientImage; // Añadir referencia a la imagen de ingredientes

    private bool hechizoCreado = false;

    void Start()
    {
        // Inicializar diálogos y botones
        dialogText.text = "Bienvenido a la batalla contra el Dragón del Caos.\n\n1. Haz clic en el botón para comenzar.\n2. Sigue las instrucciones paso a paso.";
        actionButton.onClick.AddListener(() => AccionInicial());
        // Configurar CanvasGroup de victoria para que no sea interactivo al inicio
        victoryCanvasGroup.alpha = 0; // Totalmente transparente
        victoryCanvasGroup.interactable = false; // No interactuable
        victoryCanvasGroup.blocksRaycasts = false; // No bloquea raycasts
        // Desactivar los campos de entrada y sus imágenes al inicio
        codeInputField.gameObject.SetActive(false);
        runesImage.gameObject.SetActive(false);
        pergamino.gameObject.SetActive(false);
        ingredientImage.gameObject.SetActive(false);
    }

    void AccionInicial()
    {
        dialogText.text = "El Dragón del Caos es vulnerable al hielo. Necesitamos un hechizo que también proteja a nuestros aliados.\n\nHaz clic en el botón para continuar.";
        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(() => Planificacion());
    }

    void Planificacion()
    {
        dialogText.text = "Planificación:\n\nRequisitos: Hielo, Protección Aliada.\n\nHaz clic en el botón para diseñar el hechizo.";
        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(() => Diseno());
    }

    void Diseno()
    {
        dialogText.text = "Diseño:\n\nIntroduce el código para definir las runas y los ingredientes del hechizo.\nEjemplo:\nint runaFuerza = 10;\nint runaDuracion = 5;\nstring ingredientePrincipal = \"Hielo\";\n\nHaz clic en el botón para verificar.";
        codeInputField.gameObject.SetActive(true); // Activar el input field
        pergamino.gameObject.SetActive(true);
        runesImage.gameObject.SetActive(true); // Activar imagen de runas
        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(() => VerificarDiseno());
    }

    void VerificarDiseno()
    {
        // Obtener el texto del input
        string inputCode = Regex.Replace(codeInputField.text, @"\s+", " ").Trim();

        // Crear patrones para validar las partes clave del código
        string patternFuerza = @"int\s+runaFuerza\s*=\s*10\s*;";
        string patternDuracion = @"int\s+runaDuracion\s*=\s*5\s*;";
        string patternIngrediente = @"string\s+ingredientePrincipal\s*=\s*\""Hielo\""\s*;";

        // Verificar cada declaración de forma independiente
        bool fuerzaValida = Regex.IsMatch(inputCode, patternFuerza);
        bool duracionValida = Regex.IsMatch(inputCode, patternDuracion);
        bool ingredienteValido = Regex.IsMatch(inputCode, patternIngrediente);

        if (fuerzaValida && duracionValida && ingredienteValido)
        {
            dialogText.text = "Código correcto. Has definido las runas y el ingrediente principal.\n\nHaz clic en el botón para proceder a la implementación.";
            codeInputField.gameObject.SetActive(false);
            pergamino.gameObject.SetActive(false);
            runesImage.gameObject.SetActive(false); // Desactivar imagen de runas
            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(() => Implementacion());
        }
        else
        {
            dialogText.text = "Código incorrecto. Asegúrate de usar la sintaxis correcta y los valores correctos.\n\nEjemplo esperado:\nint runaFuerza = 10;\nint runaDuracion = 5;\nstring ingredientePrincipal = \"Hielo\";\n\nHaz clic en el botón para verificar.";
        }
    }


    void Implementacion()
    {
        dialogText.text = "Implementación:\n\nIntroduce los ingredientes en el caldero en el campo de entrada y haz clic en el botón.\n\nIngredientes requeridos: string ingredientePrincipal = Hielo y string ingredienteAdicional = Proteccion";
        codeInputField.gameObject.SetActive(true); // Activar el input field
        pergamino.gameObject.SetActive(true);
        ingredientImage.gameObject.SetActive(true); // Activar imagen de ingredientes
        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(() => {
            // Verificar el código de implementación
            VerificarImplementacion();
        });
    }

    void VerificarImplementacion()
    {
        // Obtener el texto del input y eliminar espacios innecesarios
        string inputCode = Regex.Replace(codeInputField2.text, @"\s+", " ").Trim();
        string expectedCodeIP = "@\"string\\s+ingredientePrincipal\\s*=\\s*\\\"\"Hielo\\\"\"\\s*;\"";
        string IngredienteAd = @"string\s+ingredienteAdicional\s*=\s*\""Proteccion\""\s*;";

        bool ingPrincipal = Regex.IsMatch(inputCode, expectedCodeIP);
        bool ingAdicional = Regex.IsMatch(inputCode, IngredienteAd);

        if (ingPrincipal && ingAdicional)
        {
            dialogText.text = "Implementación correcta. Has creado el hechizo correctamente.\n\nHaz clic en el botón para proceder a las pruebas.";
            codeInputField.gameObject.SetActive(false);
            pergamino.gameObject.SetActive(false);
            ingredientImage.gameObject.SetActive(false); // Desactivar imagen de ingredientes
            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(() => Pruebas());
        }
        else
        {
            dialogText.text = "Código incorrecto. Asegúrate de usar la sintaxis correcta y los valores correctos (string ingredientePrincipal= //recuerda el \"Hielo\")";
        }
    }

    void Pruebas()
    {
        dialogText.text = "Pruebas:\n\nProbando el hechizo contra una simulación del dragón.\n\nHaz clic en el botón para continuar.";
        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(() => {
            // Aquí puedes añadir lógica de simulación para las pruebas
            bool exito = true; // Simulación de éxito en pruebas
            if (exito)
            {
                dialogText.text = "Pruebas exitosas.\n\nHaz clic en el botón para proceder al despliegue.";
                actionButton.onClick.RemoveAllListeners();
                actionButton.onClick.AddListener(() => Despliegue());
            }
            else
            {
                dialogText.text = "Pruebas fallidas. Ajusta el hechizo y prueba de nuevo.";
            }
        });
    }

    void Despliegue()
    {
        dialogText.text = "Despliegue:\n\nEnfrentando al Dragón del Caos con el hechizo creado.\n\nHaz clic en el botón para continuar.";
        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(() => {
            // Lógica de batalla contra el dragón
            bool victoria = true; // Simulación de victoria
            if (victoria)
            {
                dialogText.text = "¡Has derrotado al Dragón del Caos! ¡Felicidades!";
                StartCoroutine(ShowVictoryCanvas());
            }
            else
            {
                dialogText.text = "El dragón te ha derrotado. Intenta de nuevo.";
            }
        });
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

    public void LoadNextLevel()
    {
        // Reemplaza "NextLevelScene" con el nombre de tu siguiente escena
        SceneManager.LoadScene("Carga7");
    }
}
