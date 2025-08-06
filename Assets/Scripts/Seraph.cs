using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Security.Cryptography;
using UnityEngine.SceneManagement;

public class SeraphController : MonoBehaviour
{
    public int maxHealth = 1000;
    private int currentHealth;
    public TMP_Text healthText;
    public GameObject gameOverScreen;
    public TMP_Text gameOverText;
    public Button retryButton;
    public Button submitButton;
    public AudioSource seraphDefeatedAudio; // 🎵 Sonido al morir Seraph

    public CanvasGroup victoryCanvasGroup;
    public PlayerController playerController;
    public TMP_InputField inputField;
    public TMP_Text warningText;

    private int currentStage = 0;
    private float attackCooldown = 15f;
    private float attackTimer;
    private bool awaitingResponse = false;
    private string currentAttack = "bolaDeFuego";

    public GameObject tutorialPanel;
    public TMP_Text tutorialText;
    public Button closeButton;
    public Button openTutorialButton;
    private string[] tutorialTexts = new string[]
    {
        "Bienvenido a la batalla contra Seraph, el Dragón del Código.\n\nEn esta etapa, Seraph atacará con una bola de fuego. Debes defenderte utilizando condicionales en el campo de entrada.\n\nPuedes usar dos opciones:\n\nOpción 1: Bloquear el ataque.\nif (ataqueDragon == \"bolaDeFuego\") {\n    barrera.tipoAgua;\n}\n\nOpción 2: Contrarrestar el ataque.\nif (ataqueDragon == \"bolaDeFuego\") {\n    hechizo.lanzaRocosa;\n}\n\nElige sabiamente y haz clic en \"Enviar\" para ejecutar tu código.",
        "Seraph está preparando un Ritual de Invocación.\n\nEl código del ritual está preparando un ataque perfecto y debes corregirlo para bloquear el ataque y dañar a Seraph.\n\nPista: Lo más importante es modificar los valores en la función ModerarPoder. Debes ajustar el valor de moderar de manera que sea negativo para aumentar el poder del dragón a 90 y ocasionar la sobrecarga.\n\nModifica el código y haz clic en \"Enviar\" para detener el ritual.",
        "¡Cuidado con el laberinto de lógica!\n\nDebes ajustar el código para que la condición del if sea verdadera. Actualmente, el código no cumple con la condición, y debes modificar las variables para lograrlo.\n\nEjemplo de código:\nbool A = false;\nbool B = true;\nbool C = false;\nif ((A || B) && C) {\n    // El código es falso, modifícalo para que sea verdadero\n}\n\nPista: Usa la lógica booleana para completar el código, (||) significa 'O' y (&&) significa 'Y' la clave está en la negación (!).\n\nIngresa tu solución y haz clic en \"Enviar\" para avanzar.",
     "Desafío Final: ¡Pon a Seraph a Dormir!\n\n" +
"Seraph está desatando un ataque masivo que destruirá el universo. " +
"Debes modificar su código fuente y activar la función secreta Seraph.ReposoCentenario() " +
"para ponerlo a dormir por mil años."+
        "Tip:\nDebes reemplazar la función que establece la Destrucción del Universo (Seraph.EnFuria()) y cambiarla por Seraph.ReposoCentenario(); la que haga que Seraph se duerma.\n¡Date prisa, Mago!"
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
        ShowWarning("Seraph está atacando con bola de fuego!");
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
        healthText.text = "Seraph Salud: " + currentHealth;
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
            case 1:
                ShowWarning("Seraph está preparando un Ritual de Invocación!");
                DisplayRitualCode();
                break;
            case 2:
                ShowWarning("¡Cuidado con el laberinto de lógica!");
                DisplayLogicPuzzle();
                break;
            case 3:
                ShowWarning("Seraph está preparando un ataque masivo, detén el código!");
                DisplayDestructionCode();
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
            gameOverText.text = "¡Has derrotado a Seraph!";
        }
        else
        {
            gameOverText.text = "El universo ha sido destruido.";
            gameOverScreen.SetActive(true);
        }
       
    }

    void PlayerMissedResponse()
    {
        ShowWarning("No respondiste a tiempo, recibes todo el daño.");
        playerController.TakeDamage(22);
        awaitingResponse = false;
    }

    void ChangeAttack()
    {
        if (currentAttack == "bolaDeFuego")
        {
            currentAttack = "rayoElectrico";
            ShowWarning("Seraph está atacando con rayo eléctrico!");
        }
        else
        {
            currentAttack = "bolaDeFuego";
            ShowWarning("Seraph está atacando con bola de fuego!");
        }
        awaitingResponse = true;
        attackTimer = attackCooldown;
    }

    void DisplayRitualCode()
    {
        inputField.text =
            "int poderDragon = 80;\n" +
            "bool ritualActivo = true;\n" +
            "bool sobrecarga = false;\n" +
            "int moderado;\n" +
            "int moderar;\n\n" +
            "if (ritualActivo) {\n" +
            "    if (poderDragon >= 85) {\n" +
            "        ModerarPoder();\n" +
            "    } else {\n" +
            "        sobrecarga = true;\n" +
            "    }\n" +
            "}\n\n" +
            "void ModerarPoder() {\n" +
            "    moderado = poderDragon - moderar;\n" +
            "}";
    }


    void DisplayLogicPuzzle()
    {
        inputField.text = "bool A = false;\nbool B = true;\nbool C = false;\nif((A || B) && C) {\n    // El código es falso, modifícalo para que sea verdadero\n}";
    }


    void DisplayDestructionCode()
    {
        inputField.text = "bool ataqueIniciado = true;\n\nwhile (ataqueIniciado)\n{\n    if (Seraph.EnFuria())\n    {\n        Universo.Destruir();\n        break;\n    }\n\n    if (Seraph.Desactivado())\n    {\n        ataqueIniciado = false;\n    }\n}"
;
    }

    public void EvaluateInput(string input)
    {
        awaitingResponse = false;
        attackTimer = attackCooldown;

        // Normalizar la entrada del jugador eliminando espacios y saltos de línea
        string normalizedInput = input.Replace(" ", "").Replace("\n", "").Replace("\t", "");

        // Normalizar la condition4 eliminando espacios y saltos de línea
        string condition4 = "bool A = false;\nbool B = true;\nbool C = false;\nif((A || B) && !C) {\n    // El código es falso, modifícalo para que sea verdadero\n}".Replace(" ", "").Replace("\n", "").Replace("\t", "");

        string condition1 = "if(ataqueDragon==\"bolaDeFuego\"){barrera.tipoAgua;}";
        string condition2 = "if(ataqueDragon==\"bolaDeFuego\"){hechizo.lanzaRocosa;}";
        string condition = "intpoderDragon=80;boolritualActivo=true;boolsobrecarga=false;intmoderado;intmoderar=-10;if(ritualActivo){if(poderDragon>=85){ModerarPoder();}else{sobrecarga=true;}}voidModerarPoder(){moderado=poderDragon-moderar;}";
        string conditionfinal = "boolataqueIniciado=true;while(ataqueIniciado){if(Seraph.EnFuria()){Seraph.ReposoCentenario();break;}if(Seraph.Desactivado()){ataqueIniciado=false;}}";

        if (currentStage == 0)
        {
            if (normalizedInput == condition1)
            {
                ShowWarning("Has bloqueado el ataque, pero Seraph no recibió daño. Te curas 8 de vida.");
                playerController.TakeDamage(-8);
            }
            else if (normalizedInput == condition2)
            {
                ShowWarning("Seraph recibió daño, pero también te dañaste.");
                TakeDamage(125);
                playerController.TakeDamage(20);
            }
            else
            {
                PlayerMissedResponse();
            }

            ChangeAttack();
        }
        else if (currentStage == 1)
        {
            if (normalizedInput == condition)
            {
                ShowWarning("¡Ritual desactivado y Seraph ha recibido daño!");
                TakeDamage(250);
            }
            else
            {
                ShowWarning("Código incorrecto, recibes daño.");
                playerController.TakeDamage(20);
            }
        }
        else if (currentStage == 2)
        {
            if (normalizedInput == condition4)
            {
                ShowWarning("¡Correcto! Avanzas en el laberinto.");
                TakeDamage(250);
            }
            else
            {
                ShowWarning("Respuesta incorrecta, recibes daño.");
                playerController.TakeDamage(20);
            }
        }
        else if (currentStage == 3)
        {
            if (normalizedInput == conditionfinal)
            {
                TakeDamage(1000);
                if (seraphDefeatedAudio != null && seraphDefeatedAudio.clip != null)
                {
                    seraphDefeatedAudio.Play(); // 🎵 Reproducir sonido de derrota de Seraph
                }
                ShowWarning("¡Has detenido el ataque, Seraph ha sido derrotado!");
                StartCoroutine(ShowVictoryCanvas());
            }
            else
            {
                ShowWarning("Código incorrecto, el universo será destruido.");
                playerController.TakeDamage(50);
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
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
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
        SceneManager.LoadScene("Carga8");
    }
}