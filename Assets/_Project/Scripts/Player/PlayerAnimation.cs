using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimation : MonoBehaviour
{
    public PlayerMovement player;
    public SpriteRenderer spriteRenderer;
    public GameObject interactionPanel;   

    public Sprite idleDown, idleUp, idleSide, interactSprite;
    public Sprite[] walkDown, walkUp, walkSide;   
    public float frameTime = 0.12f;               

    private string facing = "down";    
    private float walkTimer = 0f;
    private float interactTimer = 0f;

    void Update()
    {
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

        if (player.direction == Vector2.up) facing = "up";
        if (player.direction == Vector2.down) facing = "down";
        if (player.direction == Vector2.left) facing = "left";
        if (player.direction == Vector2.right) facing = "right";

        spriteRenderer.flipX = (facing == "left");

        if (player.direction == Vector2.zero)
        {
            walkTimer = 0f;
            if (facing == "up") spriteRenderer.sprite = idleUp;
            else if (facing == "down") spriteRenderer.sprite = idleDown;
            else spriteRenderer.sprite = idleSide;
        }
        else
        {
            walkTimer = walkTimer + Time.deltaTime;
            int frame = (int)(walkTimer / frameTime);
            if (facing == "up") spriteRenderer.sprite = walkUp[frame % walkUp.Length];
            else if (facing == "down") spriteRenderer.sprite = walkDown[frame % walkDown.Length];
            else spriteRenderer.sprite = walkSide[frame % walkSide.Length];
        }
    }
}
