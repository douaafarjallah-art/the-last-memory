using UnityEngine;
using UnityEngine.InputSystem;

// WASD / ZQSD / arrows. Plays Nova's sprites without needing an Animator.
public class L1PlayerMovement : MonoBehaviour
{
    public float speed = 3.6f;
    public float frameTime = 0.11f;

    public Sprite idleFront, idleBack, idleSide, interactSprite;
    public Sprite[] walkFront, walkBack, walkSide;

    private Rigidbody2D body;
    private SpriteRenderer sr;
    private Vector2 dir;
    private string facing = "Front";
    private float animTimer;
    private int frame;
    private float interactTimer;
    private float stepTimer;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if (idleFront != null)
            sr.sprite = idleFront;
    }

    void Update()
    {
        dir = Vector2.zero;
        Keyboard k = Keyboard.current;

        if (k != null && !L1Game.Locked)
        {
            if (k.upArrowKey.isPressed || k.wKey.isPressed) dir.y += 1f;
            if (k.downArrowKey.isPressed || k.sKey.isPressed) dir.y -= 1f;
            if (k.leftArrowKey.isPressed || k.aKey.isPressed) dir.x -= 1f;
            if (k.rightArrowKey.isPressed || k.dKey.isPressed) dir.x += 1f;
            dir = dir.normalized;
        }

        Animate();
    }

    void FixedUpdate()
    {
        body.linearVelocity = dir * speed;
    }

    public void PlayInteract()
    {
        interactTimer = 0.35f;
    }

    void Animate()
    {
        if (interactTimer > 0f)
        {
            interactTimer -= Time.deltaTime;
            if (interactSprite != null)
            {
                sr.sprite = interactSprite;
                return;
            }
        }

        bool moving = dir.sqrMagnitude > 0.01f;
        if (moving)
        {
            if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
                facing = dir.x > 0f ? "Right" : "Left";
            else
                facing = dir.y > 0f ? "Back" : "Front";

            animTimer += Time.deltaTime;
            if (animTimer >= frameTime)
            {
                animTimer = 0f;
                frame++;
            }

            Sprite[] set = walkFront;
            if (facing == "Back") set = walkBack;
            else if (facing == "Left" || facing == "Right") set = walkSide;

            if (set != null && set.Length > 0)
                sr.sprite = set[frame % set.Length];

            stepTimer += Time.deltaTime;
            if (stepTimer > 0.34f)
            {
                stepTimer = 0f;
                if (L1Audio.I != null)
                    L1Audio.Play(L1Audio.I.step, 0.25f);
            }
        }
        else
        {
            frame = 0;
            animTimer = 0f;
            stepTimer = 0.2f;
            if (facing == "Back") sr.sprite = idleBack;
            else if (facing == "Front") sr.sprite = idleFront;
            else sr.sprite = idleSide;
        }

        sr.flipX = facing == "Left";
    }
}
