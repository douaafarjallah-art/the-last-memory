using UnityEngine;

// Fichier de données (ScriptableObject) qui contient toutes les images de Nova.
// On le remplit dans l'Inspector ; le script CharacterSpriteAnimator l'utilise.
// Les images de profil regardent vers la droite : pour la gauche, on retourne l'image.
[CreateAssetMenu(fileName = "CharacterSpriteSet", menuName = "The Last Memory/Character Sprite Set")]
public class CharacterSpriteSet : ScriptableObject
{
    [Header("Repos")]
    public Sprite idleDown;      // face caméra
    public Sprite idleUp;        // de dos
    public Sprite idleSide;      // de profil
    public Sprite idleFidget;    // pose de trois-quarts quand Nova attend

    [Header("Marche")]
    public Sprite[] walkDown;    // images de marche vers le bas
    public Sprite[] walkUp;      // images de marche vers le haut
    public Sprite[] walkSide;    // images de marche de profil
    public float walkFrameDuration = 0.12f; // temps d'affichage d'une image de marche

    [Header("Interaction")]
    public Sprite interact;          // pose quand Nova appuie sur E
    public Sprite interactionPanel;  // panneau holographique au-dessus de Nova
    public float interactDuration = 0.35f;

    [Header("Attente")]
    public float fidgetDelay = 4f;     // temps d'attente avant la pose de trois-quarts
    public float fidgetPeriod = 3f;    // la pose revient toutes les 3 secondes
    public float fidgetDuration = 0.6f; // durée de la pose
}
