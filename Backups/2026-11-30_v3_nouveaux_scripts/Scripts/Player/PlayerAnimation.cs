using UnityEngine;
using UnityEngine.InputSystem;

// Change l'image de Nova selon sa direction (repos ou marche) et quand on appuie sur E.
public class PlayerAnimation : MonoBehaviour
{
    public PlayerMovement player;
    public SpriteRenderer spriteRenderer;
    public GameObject interactionPanel;   // panneau holographique au-dessus de Nova

    public Sprite idleDown, idleUp, idleSide, interactSprite;
    public Sprite[] walkDown, walkUp, walkSide;   // images de marche
    public float frameTime = 0.12f;               // durée d'une image de marche

    private string facing = "down";    // "down", "up", "left" ou "right"
    private float walkTimer = 0f;
    private float interactTimer = 0f;

    void Update()
    {
        // Touche E : pose d'interaction et panneau holographique
        if (Keyboard.current.eKey.wasPressedThisFrame && player.canMove)
        {
            interactTimer = 0.4f;
            interactionPanel.SetActive(true);
        }

        if (interactTimer > 0)
        {
            interactTimer = interactTimer - Time.deltaTime;
            spriteRenderer.sprite = interactSprite;
            if (interactTimer <= 0)
                interactionPanel.SetActive(false);
            return;
        }

        // On retient la dernière direction
        if (player.direction == Vector2.up) facing = "up";
        if (player.direction == Vector2.down) facing = "down";
        if (player.direction == Vector2.left) facing = "left";
        if (player.direction == Vector2.right) facing = "right";

        // L'image de profil regarde à droite : on la retourne pour la gauche
        spriteRenderer.flipX = (facing == "left");

        if (player.direction == Vector2.zero)
        {
            // Repos
            walkTimer = 0f;
            if (facing == "up") spriteRenderer.sprite = idleUp;
            else if (facing == "down") spriteRenderer.sprite = idleDown;
            else spriteRenderer.sprite = idleSide;
        }
        else
        {
            // Marche : on change d'image toutes les "frameTime" secondes
            walkTimer = walkTimer + Time.deltaTime;
            int frame = (int)(walkTimer / frameTime);
            if (facing == "up") spriteRenderer.sprite = walkUp[frame % walkUp.Length];
            else if (facing == "down") spriteRenderer.sprite = walkDown[frame % walkDown.Length];
            else spriteRenderer.sprite = walkSide[frame % walkSide.Length];
        }
    }
}
