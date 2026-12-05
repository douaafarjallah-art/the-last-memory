using TMPro;
using UnityEngine;

// L'interface du jeu : fragments, indices, objectif, titre de zone, messages et invite [E].
public class GameHUD : MonoBehaviour
{
    public TMP_Text fragmentsText;
    public TMP_Text cluesText;
    public TMP_Text objectiveText;
    public GameObject zoneObject;       // titre de zone (au centre en haut)
    public TMP_Text zoneTitleText;
    public TMP_Text zoneSubtitleText;
    public GameObject messageObject;    // message court
    public TMP_Text messageText;
    public GameObject promptObject;     // invite "[E] ..."
    public TMP_Text promptText;

    public string currentZone = "";     // titre de la zone actuelle

    private int clues = 0;              // indices lus
    private float zoneTimer = 0f;       // temps restant avant de cacher le titre
    private float messageTimer = 0f;    // temps restant avant de cacher le message

    void Start()
    {
        SetFragments(PlayerPrefs.GetInt("fragments", 1));
        cluesText.text = "INDICES  0/3";
        zoneObject.SetActive(false);
        messageObject.SetActive(false);
        promptObject.SetActive(false);
    }

    void Update()
    {
        // On cache le titre et le message après quelques secondes.
        // unscaledDeltaTime : le temps avance même quand le jeu est en pause (dialogue).
        if (zoneTimer > 0)
        {
            zoneTimer = zoneTimer - Time.unscaledDeltaTime;
            if (zoneTimer <= 0)
                zoneObject.SetActive(false);
        }

        if (messageTimer > 0)
        {
            messageTimer = messageTimer - Time.unscaledDeltaTime;
            if (messageTimer <= 0)
                messageObject.SetActive(false);
        }
    }

    public void ShowZone(string title, string subtitle, string objective)
    {
        currentZone = title;
        zoneTitleText.text = title;
        zoneSubtitleText.text = subtitle;
        objectiveText.text = "> " + objective;
        zoneObject.SetActive(true);
        zoneTimer = 3.5f;
    }

    public void ShowMessage(string text)
    {
        messageText.text = text;
        messageObject.SetActive(true);
        messageTimer = 2.6f;
    }

    public void ShowPrompt(string text)
    {
        promptText.text = "[E]  " + text;
        promptObject.SetActive(true);
    }

    public void HidePrompt()
    {
        // Au changement de scène, l'interface peut déjà être détruite :
        // on vérifie qu'elle existe encore avant de la cacher.
        if (promptObject != null)
            promptObject.SetActive(false);
    }

    public void AddClue()
    {
        clues = clues + 1;
        cluesText.text = "INDICES  " + clues + "/3";
    }

    public void SetFragments(int fragments)
    {
        fragmentsText.text = "FRAGMENTS  " + fragments + "/3";
    }
}
