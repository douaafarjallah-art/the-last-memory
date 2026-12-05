using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Affiche les dialogues dans la boîte de dialogue, lettre par lettre (effet machine à écrire).
// E : termine la ligne en cours, puis passe à la suivante.
// Pendant un dialogue, le jeu est en pause et Nova ne peut pas bouger.
public class DialogueController : MonoBehaviour
{
    public InputActionReference advanceAction; // la touche E
    public CanvasGroup panel;                  // la boîte de dialogue (alpha 0 = cachée)
    public TMP_Text speakerLabel;              // nom de celui qui parle
    public TMP_Text bodyText;                  // texte de la réplique
    public GameObject continueHint;            // petit "E >" en bas à droite
    public PlayerController player;
    public PlayerInteractor interactor;
    public float charactersPerSecond = 48f;    // vitesse de la machine à écrire

    [Header("Couleurs des noms")]
    public Color systemColor = new Color(0.35f, 0.95f, 1f);
    public Color novaColor = new Color(1f, 1f, 1f);
    public Color memoryColor = new Color(0.75f, 0.85f, 1f);
    public Color logColor = new Color(0.8f, 0.7f, 1f);

    public bool isOpen;          // true quand un dialogue est affiché

    DialogueData current;        // le dialogue en cours
    int lineIndex;               // numéro de la réplique affichée
    float visibleCount;          // nombre de lettres déjà affichées
    int openedFrame;             // image où le dialogue s'est ouvert

    void Awake()
    {
        panel.alpha = 0f;
        advanceAction.action.Enable();
    }

    // Ouvre un dialogue (ignoré si un dialogue est déjà ouvert)
    public void Play(DialogueData data)
    {
        if (isOpen)
        {
            return;
        }

        current = data;
        lineIndex = 0;
        isOpen = true;

        Time.timeScale = 0f;        // pause : aucun virus ne bouge pendant la lecture
        player.canMove = false;
        interactor.blocked = true;
        panel.alpha = 1f;
        openedFrame = Time.frameCount;
        ShowLine();
    }

    void Update()
    {
        if (!isOpen)
        {
            return;
        }

        string text = current.lines[lineIndex].text;

        // Machine à écrire : on affiche quelques lettres de plus à chaque image.
        // unscaledDeltaTime fonctionne même quand le jeu est en pause.
        if (visibleCount < text.Length)
        {
            visibleCount = visibleCount + charactersPerSecond * Time.unscaledDeltaTime;
            bodyText.maxVisibleCharacters = (int)visibleCount;
        }

        continueHint.SetActive(visibleCount >= text.Length);

        // La touche E qui a ouvert le dialogue ne doit pas sauter la première ligne
        if (Time.frameCount == openedFrame || !advanceAction.action.WasPressedThisFrame())
        {
            return;
        }

        if (visibleCount < text.Length)
        {
            // Première pression : afficher toute la ligne d'un coup
            visibleCount = text.Length;
            bodyText.maxVisibleCharacters = text.Length;
        }
        else
        {
            // Ligne déjà complète : passer à la suivante, ou fermer
            lineIndex = lineIndex + 1;
            if (lineIndex < current.lines.Length)
            {
                ShowLine();
            }
            else
            {
                Close();
            }
        }
    }

    void ShowLine()
    {
        DialogueLine line = current.lines[lineIndex];

        // Nom et couleur selon celui qui parle
        if (line.speaker == Speaker.Nova)
        {
            speakerLabel.text = "NOVA";
            speakerLabel.color = novaColor;
        }
        else if (line.speaker == Speaker.Memory)
        {
            speakerLabel.text = "SOUVENIR";
            speakerLabel.color = memoryColor;
        }
        else if (line.speaker == Speaker.Log)
        {
            speakerLabel.text = "FICHIER";
            speakerLabel.color = logColor;
        }
        else
        {
            speakerLabel.text = "SYSTÈME";
            speakerLabel.color = systemColor;
        }

        bodyText.text = line.text;
        visibleCount = 0;
        bodyText.maxVisibleCharacters = 0; // le texte est caché, il apparaîtra lettre par lettre
        continueHint.SetActive(false);
    }

    void Close()
    {
        isOpen = false;
        Time.timeScale = 1f;   // fin de la pause
        panel.alpha = 0f;
        player.canMove = true;
        interactor.blocked = false;
    }
}
