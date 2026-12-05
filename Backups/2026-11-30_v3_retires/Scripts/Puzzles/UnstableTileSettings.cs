using UnityEngine;

// Réglages partagés par toutes les dalles instables (un seul fichier pour les 8 dalles).
[CreateAssetMenu(fileName = "UnstableTileSettings", menuName = "The Last Memory/Unstable Tile Settings")]
public class UnstableTileSettings : ScriptableObject
{
    public float crackDuration = 0.9f;  // temps entre le premier pas et la disparition
    public float goneDuration = 2.4f;   // temps pendant lequel la dalle a disparu
    public float reformDuration = 0.5f; // temps de réapparition (clignotement)
    public float shakeAmplitude = 0.05f;// force du tremblement
}
