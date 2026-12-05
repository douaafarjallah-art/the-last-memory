using UnityEngine;

// Anime Nova en changeant son image (sprite) selon ce qu'elle fait :
// interaction, marche dans 4 directions, ou repos.
public class CharacterSpriteAnimator : MonoBehaviour
{
    public CharacterSpriteSet spriteSet;  // toutes les images de Nova
    public PlayerController controller;   // pour savoir si Nova marche et où elle regarde

    SpriteRenderer spriteRenderer;
    float walkTimer;      // temps passé à marcher (pour choisir l'image de marche)
    float idleTimer;      // temps passé immobile
    float interactTimer;  // temps restant de la pose "Interact"

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Appelé par PlayerInteractor quand Nova appuie sur E
    public void PlayInteract()
    {
        interactTimer = spriteSet.interactDuration;
    }

    void Update()
    {
        // Pour regarder à gauche, on retourne l'image de profil (qui regarde à droite)
        spriteRenderer.flipX = controller.facing == Facing.Left;

        // 1. Pose d'interaction (prioritaire)
        if (interactTimer > 0)
        {
            interactTimer = interactTimer - Time.deltaTime;
            spriteRenderer.sprite = spriteSet.interact;
            return;
        }

        // 2. Marche
        if (controller.IsMoving())
        {
            idleTimer = 0;
            walkTimer = walkTimer + Time.deltaTime;

            Sprite[] frames;
            if (controller.facing == Facing.Up)
            {
                frames = spriteSet.walkUp;
            }
            else if (controller.facing == Facing.Down)
            {
                frames = spriteSet.walkDown;
            }
            else
            {
                frames = spriteSet.walkSide;
            }

            // Numéro de l'image : change toutes les "walkFrameDuration" secondes, puis recommence
            int frame = (int)(walkTimer / spriteSet.walkFrameDuration) % frames.Length;
            spriteRenderer.sprite = frames[frame];
            return;
        }

        // 3. Repos
        walkTimer = 0;
        idleTimer = idleTimer + Time.deltaTime;

        if (controller.facing == Facing.Up)
        {
            spriteRenderer.sprite = spriteSet.idleUp;
        }
        else if (controller.facing == Facing.Left || controller.facing == Facing.Right)
        {
            spriteRenderer.sprite = spriteSet.idleSide;
        }
        else
        {
            // Face caméra : de temps en temps, une petite pose de trois-quarts pour paraître vivante
            bool waitedLongEnough = idleTimer > spriteSet.fidgetDelay;
            bool isFidgetMoment = (idleTimer - spriteSet.fidgetDelay) % spriteSet.fidgetPeriod < spriteSet.fidgetDuration;
            if (waitedLongEnough && isFidgetMoment)
            {
                spriteRenderer.sprite = spriteSet.idleFidget;
            }
            else
            {
                spriteRenderer.sprite = spriteSet.idleDown;
            }
        }
    }
}
