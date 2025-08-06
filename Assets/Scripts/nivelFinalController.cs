using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class ArchiController : MonoBehaviour
{
    public int maxHealth = 1000;
    private int currentHealth;
    public TMP_Text healthText;
    public GameObject gameOverScreen;
    public TMP_Text gameOverText;
    public Button retryButton;
    public Button submitButton;
    public AudioSource damageSound;
    public AudioSource ArchimagoDead;

    public CanvasGroup victoryCanvasGroup;
    public PlayerControllerArchi playerController;
    public TMP_InputField inputField;
    public TMP_Text warningText;

    private int currentStage = 0;
    private float attackCooldown = 15f;
    private float attackTimer;
    private bool awaitingResponse = false;
    private string currentAttack = "";

    public GameObject tutorialPanel;
    public TMP_Text tutorialText;
    public Button closeButton;
    public Button openTutorialButton;

    private string[] tutorialTexts = new string[]
    {
        "Fase 1: Refactorización del Código\n\n" +
        "En esta fase, te enfrentas a código repetitivo que debes refactorizar.\n\n" +
        "Código a refactorizar:\n" +
        "if (barreraFuego.Activa) {\n" +
        "    ApagarFuego();\n" +
        "}\n" +
        "if (barreraAgua.Activa) {\n" +
        "    DesactivarAgua();\n" +
        "}\n" +
        "if (barreraViento.Activa) {\n" +
        "    CalmarViento();\n" +
        "}\n\n" +
        "Escribe la versión refactorizada (Pista: todas so barreras, úsalo como variable y utiliza el siguiente código: foreach(var *variable* in barreras){*variable*.Desactivar();}) del código en el campo de entrada y presiona 'Enviar'.",

        "Fase 2: switch para Ataques Elementales\n\n" +
        "El Archimago lanza ataques elementales y debes usar un 'switch' para contrarrestarlos.\n\n" +
        "Atento al ataque y escribe el contraataque correcto en el campo de entrada.\n\n"+
        "Por ejemplo si tacase con tierra, tu hechizo debe ser: switch(ataqueActual){case\"tierra\":ContraTierra();break;}"
        ,

        "Fase 3: Modularización de Hechizos\n\n" +
        "Debes modularizar un hechizo para que el código sea más eficiente.\n\n" +
        "Código inicial:\n" +
        "void HechizoMaestro() {\n" +
        "    CargarFuerza();\n" +
        "    LanzarRayos();\n" +
        "    ActivarEscudo();\n" +
        "}\n\n" +
        "Modulariza el código correctamente y escribe tu respuesta.\n"+
        "Por ejemplo, para modular el primer hechizo, escribe por debajo voidCargarFuerza(); y continua así con los restantes\n",

        "Fase 4: Sobrecargar el Hechizo Final\n\n" +
        "El Archimago está preparando su hechizo final.\n\n" +
        "Código inicial:\n" +
        "int poderArchimago = 80;\n\n" +
        "if (poderArchimago > 50) {\n" +
        "    RefuerzaAtaque();\n" +
        "} else if (poderArchimago > 20) {\n" +
        "    ActivaDefensas();\n" +
        "} else {\n" +
        "    SobrecargaActiva();\n" +
        "}\n\n" +
        "Modifica el valor de 'poderArchimago' para activar la sobrecarga. Pista: (Haya un número múñtiplo de 10 que haga que la condición no se cumpla)"
    };

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
        gameOverScreen.SetActive(false);
        retryButton.onClick.AddListener(RestartLevel);
        submitButton.onClick.AddListener(SubmitCode);
        closeButton.onClick.AddListener(CloseTutorial);
        openTutorialButton.onClick.AddListener(() => ShowTutorial(currentStage));

        ShowTutorial(currentStage);  // Mostrar tutorial al iniciar la escena
        attackTimer = attackCooldown;

        // Asegúrate de que el Canvas de Victoria esté desactivado al inicio
        victoryCanvasGroup.alpha = 0;
        victoryCanvasGroup.interactable = false;
        victoryCanvasGroup.blocksRaycasts = false;
    }

    void Update()
    {
        if (awaitingResponse)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0)
            {
                PlayerMissedResponse();
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (damageSound != null)
        {
            damageSound.Play();
        }

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            GameOver(true);
        }
        else
        {
            UpdateHealthUI();
            CheckStageProgression();
        }
    }

    void UpdateHealthUI()
    {
        healthText.text = "Salud del Archimago: " + currentHealth;
    }

    void CheckStageProgression()
    {
        if (currentHealth <= 750 && currentStage == 0)
        {
            AdvanceToStage(1);
        }
        else if (currentHealth <= 500 && currentStage == 1)
        {
            AdvanceToStage(2);
        }
        else if (currentHealth <= 250 && currentStage == 2)
        {
            AdvanceToStage(3);
        }
    }

    void AdvanceToStage(int stageIndex)
    {
        currentStage = stageIndex;
        ShowTutorial(stageIndex);  // Mostrar tutorial correspondiente a la etapa

        switch (stageIndex)
        {
            case 0:
                ShowWarning("¡El Archimago te reta a refactorizar su código!");
                DisplayRefactoringCode();
                break;
            case 1:
                ShowWarning("¡El Archimago lanza ataques elementales!");
                DisplaySwitchAttack();
                ChangeAttack();  // Inicia los ataques elementales
                break;
            case 2:
                ShowWarning("¡Es hora de modularizar tus hechizos!");
                DisplayModularizationCode();
                break;
            case 3:
                ShowWarning("¡El Archimago está preparando su hechizo final!");
                DisplayOverchargeSpellCode();
                break;
        }
    }

    void ShowWarning(string message)
    {
        warningText.text = message;
    }

    public void GameOver(bool playerWon)
    {
        if (playerWon)
        {
            gameOverText.text = "¡Has derrotado al Archimago!";
            StartCoroutine(ShowVictoryCanvas());
        }
        else
        {
            gameOverText.text = "Has sido derrotado por el Archimago.";
            gameOverScreen.SetActive(true);
        }
    }

    void PlayerMissedResponse()
    {
        ShowWarning("No respondiste a tiempo, recibes daño.");
        playerController.TakeDamage(12);
        awaitingResponse = false;
    }

    void ChangeAttack()
    {
        string[] attacks = { "fuego", "agua", "viento" };
        int index = Random.Range(0, attacks.Length);
        currentAttack = attacks[index];
        ShowWarning("El Archimago lanza un ataque de " + currentAttack + "!");
        awaitingResponse = true;
        attackTimer = attackCooldown;
    }

    void DisplayRefactoringCode()
    {
        inputField.text =
            "if (barreraFuego.Activa) {\n" +
            "    ApagarFuego();\n" +
            "}\n" +
            "if (barreraAgua.Activa) {\n" +
            "    DesactivarAgua();\n" +
            "}\n" +
            "if (barreraViento.Activa) {\n" +
            "    CalmarViento();\n" +
            "}\n";
    }

    void DisplaySwitchAttack()
    {
        inputField.text = ""; // Clear the input field for the player to respond
    }

    void DisplayModularizationCode()
    {
        inputField.text =
            "void HechizoMaestro() {\n" +
            "    CargarFuerza();\n" +
            "    LanzarRayos();\n" +
            "    ActivarEscudo();\n" +
            "}\n";
    }

    void DisplayOverchargeSpellCode()
    {
        inputField.text =
            "int poderArchimago = 80;\n\n" +
            "if (poderArchimago > 50) {\n" +
            "    RefuerzaAtaque();\n" +
            "} else if (poderArchimago > 20) {\n" +
            "    ActivaDefensas();\n" +
            "} else {\n" +
            "    SobrecargaActiva();\n" +
            "}\n";
    }

    public void EvaluateInput(string input)
    {
        awaitingResponse = false;
        attackTimer = attackCooldown;

        // Normalizar la entrada del jugador eliminando espacios y saltos de línea
        string normalizedInput = input.Replace(" ", "").Replace("\n", "").Replace("\t", "");

        string conditinOvercharge = "int poderArchimago = 10;\n\n" +
"if (poderArchimago > 50) {\n" +
"    RefuerzaAtaque();\n" +
"} else if (poderArchimago > 20) {\n" +
"    ActivaDefensas();\n" +
"} else {\n" +
"    SobrecargaActiva();\n" +
"}";

        if (currentStage == 0)
        {
            string correctCode = "foreach(varbarrerainbarreras){barrera.Desactivar();}";

            if (normalizedInput == correctCode)
            {
                ShowWarning("¡Correcto! El código ha sido refactorizado.");
                TakeDamage(250);
            }
            else
            {
                ShowWarning("¡Incorrecto! Recibes daño del Archimago.");
                playerController.TakeDamage(20);
            }
        }
        else if (currentStage == 1)
        {
            string correctResponse = "";

            switch (currentAttack)
            {
                case "fuego":
                    correctResponse = "switch(ataqueActual){case\"fuego\":ContraFuego();break;}";
                    break;
                case "agua":
                    correctResponse = "switch(ataqueActual){case\"agua\":ContraAgua();break;}";
                    break;
                case "viento":
                    correctResponse = "switch(ataqueActual){case\"viento\":ContraViento();break;}";
                    break;
            }

            if (normalizedInput == correctResponse)
            {
                ShowWarning("¡Correcto! Contraatacaste exitosamente.");
                TakeDamage(125);
            }
            else
            {
                ShowWarning("¡Incorrecto! Recibes daño del Archimago.");
                playerController.TakeDamage(20);
            }

            ChangeAttack();  // Prepare the next attack
        }
        else if (currentStage == 2)
        {
            string correctCode =
                "voidHechizoMaestro(){\n" +
                "CargarFuerza();\n" +
                "LanzarRayos();\n" +
                "ActivarEscudo();\n" +
                "}\n" +
                "voidCargarFuerza();\n" +
                "voidLanzarRayos();\n" +
                "voidActivarEscudo();";

            if (normalizedInput == correctCode.Replace(" ", "").Replace("\n", "").Replace("\t", ""))
            {
                ShowWarning("¡Correcto! El hechizo ha sido modularizado.");
                TakeDamage(250);
            }
            else
            {
                ShowWarning("¡Incorrecto! Recibes daño del Archimago.");
                playerController.TakeDamage(20);
            }
        }
        else if (currentStage == 3)
        {
            if (normalizedInput==conditinOvercharge.Replace(" ", "").Replace("\n", "").Replace("\t", ""))
            {
                TakeDamage(1000);
                if (ArchimagoDead != null && ArchimagoDead.clip != null)
                {
                    ArchimagoDead.Play(); // 🎵 Reproducir sonido de derrota de Seraph
                }
                ShowWarning("¡Correcto! Activaste la sobrecarga.");
                StartCoroutine(ShowVictoryCanvas());
            }
            else
            {
                ShowWarning("¡Incorrecto! No has modificado el 'poderArchimago'.");
                playerController.TakeDamage(20);
            }
        }
    }

    public void SubmitCode()
    {
        string input = inputField.text;
        EvaluateInput(input);
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ShowTutorial(int stageIndex)
    {
        tutorialText.text = tutorialTexts[stageIndex];
        tutorialPanel.SetActive(true);
    }

    void CloseTutorial()
    {
        tutorialPanel.SetActive(false);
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

    // Para asegurar que no cause conflicto cuando está invisible:
    void HideVictoryCanvas()
    {
        victoryCanvasGroup.alpha = 0;
        victoryCanvasGroup.interactable = false;
        victoryCanvasGroup.blocksRaycasts = false;
    }

    public void LoadNextLevel()
    {
        // Reemplaza "NextLevelScene" con el nombre de tu siguiente escena
        SceneManager.LoadScene("Gracias");
    }
}
