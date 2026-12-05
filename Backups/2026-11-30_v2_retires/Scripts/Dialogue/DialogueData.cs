using UnityEngine;

// Qui parle (détermine le nom et la couleur affichés)
public enum Speaker
{
    System,  // SYSTÈME
    Nova,    // NOVA
    Memory,  // SOUVENIR
    Log      // FICHIER
}

// Une réplique : qui parle + le texte
[System.Serializable]
public class DialogueLine
{
    public Speaker speaker;
    [TextArea(2, 4)] public string text;
}

// Fichier de données : une suite de répliques (intro, logs, révélation...)
[CreateAssetMenu(fileName = "Dialogue", menuName = "The Last Memory/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    public DialogueLine[] lines;
}
