using UnityEngine;

// Fichier de données : le titre, le sous-titre et l'objectif d'une zone.
[CreateAssetMenu(fileName = "Zone", menuName = "The Last Memory/Zone Data")]
public class ZoneData : ScriptableObject
{
    public string title;      // ex : "ZONE A : SECTEUR D'AMORÇAGE"
    public string subtitle;   // phrase sous le titre
    [TextArea] public string objective; // objectif affiché en haut à droite
}
