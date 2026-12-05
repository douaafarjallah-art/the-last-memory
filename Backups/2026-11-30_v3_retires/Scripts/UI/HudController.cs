using TMPro;
using UnityEngine;

// L'interface du niveau : fragments, indices, objectif, titre de zone, messages et invite [E].
public class HudController : MonoBehaviour
{
    [Header("Compteurs")]
    public TMP_Text fragmentsLabel;
    public TMP_Text cluesLabel;
    public TMP_Text objectiveLabel;

    [Header("Titre de zone")]
    public CanvasGroup zoneGroup;      // alpha 0 = caché, 1 = visible
    public TMP_Text zoneTitle;
    public TMP_Text zoneSubtitle;
    public float zoneDisplayTime = 3.5f;

    [Header("Message court")]
    public CanvasGroup toastGroup;
    public TMP_Text toastLabel;
    public float toastDisplayTime = 2.6f;

    [Header("Invite d'interaction")]
    public CanvasGroup promptGroup;
    public TMP_Text promptLabel;

    [Header("Sources")]
    public PlayerInteractor interactor;  // pour savoir quel objet est à portée
    public ClueJournal journal;          // pour compter les indices

    public ZoneData currentZone;   // dernière zone affichée

    const float FadeTime = 0.35f;  // durée des fondus d'apparition / disparition

    int shownFragments = -1;   // valeurs déjà affichées : on ne réécrit le texte que si elles changent
    int shownClues = -1;
    string shownPrompt = "";
    float zoneTimer;           // temps restant d'affichage du titre de zone
    float toastTimer;          // temps restant d'affichage du message

    void Start()
    {
        zoneGroup.alpha = 0f;
        toastGroup.alpha = 0f;
        promptGroup.alpha = 0f;
    }

    void Update()
    {
        // 1. Compteur de fragments
        int fragments = GameManager.Instance.fragments;
        if (fragments != shownFragments)
        {
            shownFragments = fragments;
            fragmentsLabel.text = "FRAGMENTS  " + fragments + "/" + GameManager.TotalFragments;
        }

        // 2. Compteur d'indices
        int clues = journal.clues.Count;
        if (clues != shownClues)
        {
            shownClues = clues;
            cluesLabel.text = "INDICES  " + clues + "/" + journal.totalClues;
        }

        // 3. Invite [E] quand un objet est à portée
        if (interactor.currentTarget == null)
        {
            promptGroup.alpha = 0f;
            shownPrompt = "";
        }
        else
        {
            promptGroup.alpha = 1f;
            string prompt = interactor.currentTarget.GetPrompt();
            if (prompt != shownPrompt)
            {
                shownPrompt = prompt;
                promptLabel.text = "[E]  " + prompt;
            }
        }

        // 4. Fondus du titre de zone et du message (fonctionnent aussi pendant la pause)
        zoneTimer = zoneTimer - Time.unscaledDeltaTime;
        zoneGroup.alpha = GetFadeAlpha(zoneTimer, zoneDisplayTime);

        toastTimer = toastTimer - Time.unscaledDeltaTime;
        toastGroup.alpha = GetFadeAlpha(toastTimer, toastDisplayTime);
    }

    // Affiche le titre d'une zone et son objectif
    public void ShowZone(ZoneData zone)
    {
        currentZone = zone;
        zoneTitle.text = zone.title;
        zoneSubtitle.text = zone.subtitle;
        SetObjective(zone.objective);
        zoneTimer = zoneDisplayTime + FadeTime * 2;
    }

    public void SetObjective(string objective)
    {
        if (objective == "")
        {
            objectiveLabel.text = "";
        }
        else
        {
            objectiveLabel.text = "> " + objective;
        }
    }

    // Affiche un message court (appelé aussi depuis les UnityEvent de l'Inspector)
    public void ShowToast(string message)
    {
        toastLabel.text = message;
        toastTimer = toastDisplayTime + FadeTime * 2;
    }

    // Transparence d'un élément qui apparaît, reste affiché, puis disparaît
    float GetFadeAlpha(float timeLeft, float holdTime)
    {
        float totalTime = holdTime + FadeTime * 2;
        if (timeLeft <= 0)
        {
            return 0f;                                   // terminé : caché
        }

        if (timeLeft > totalTime - FadeTime)
        {
            return (totalTime - timeLeft) / FadeTime;    // apparition
        }

        if (timeLeft < FadeTime)
        {
            return timeLeft / FadeTime;                  // disparition
        }

        return 1f;                                       // bien visible
    }
}
