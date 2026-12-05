using UnityEngine;
using UnityEngine.InputSystem;

// Déplace Nova avec le clavier (ZQSD / flèches) ou la manette.
public class PlayerController : MonoBehaviour
{
    public InputActionReference moveAction; // l'action "Move" du fichier GameControls
    public float moveSpeed = 3.5f;          // vitesse en cases par seconde
    public bool fourDirections = true;      // true = pas de déplacement en diagonale

    public Vector2 moveInput;               // direction demandée par le joueur
    public Facing facing = Facing.Down;     // direction dans laquelle Nova regarde
    public bool canMove = true;             // false pendant un dialogue, une mort ou la fin du niveau

    Rigidbody2D body;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        moveAction.action.Enable();
    }

    void Update()
    {
        // 1. Lire la direction (seulement si Nova a le droit de bouger)
        Vector2 input = Vector2.zero;
        if (canMove)
        {
            input = moveAction.action.ReadValue<Vector2>();
        }

        // 2. Ignorer les tout petits mouvements du stick de la manette
        if (input.magnitude < 0.15f)
        {
            input = Vector2.zero;
        }

        // 3. Garder une seule direction (haut, bas, gauche ou droite)
        if (fourDirections && input != Vector2.zero)
        {
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            {
                input = new Vector2(Mathf.Sign(input.x), 0f);
            }
            else
            {
                input = new Vector2(0f, Mathf.Sign(input.y));
            }
        }

        moveInput = input;

        // 4. Mettre à jour la direction du regard
        if (moveInput != Vector2.zero)
        {
            FaceTowards(moveInput);
        }
    }

    void FixedUpdate()
    {
        // La physique déplace Nova : vitesse = direction x vitesse
        body.linearVelocity = moveInput * moveSpeed;
    }

    public bool IsMoving()
    {
        return moveInput != Vector2.zero;
    }

    // Tourne Nova vers une direction (utilisé aussi quand elle interagit avec un objet)
    public void FaceTowards(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            if (direction.x < 0)
            {
                facing = Facing.Left;
            }
            else
            {
                facing = Facing.Right;
            }
        }
        else if (direction.y > 0)
        {
            facing = Facing.Up;
        }
        else if (direction.y < 0)
        {
            facing = Facing.Down;
        }
    }

    // Place Nova à une position (début du niveau, retour au checkpoint)
    public void TeleportTo(Vector3 position)
    {
        body.position = position;
        transform.position = position;
        body.linearVelocity = Vector2.zero;
        moveInput = Vector2.zero;
    }
}
