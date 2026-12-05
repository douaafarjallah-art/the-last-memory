using UnityEngine;

// Permet à Nova de pousser les blocs : si elle marche contre un bloc
// pendant un court instant, le bloc avance d'une case.
public class PlayerPusher : MonoBehaviour
{
    public float pushDelay = 0.18f;     // temps à pousser avant que le bloc bouge
    public float probeDistance = 0.5f;  // longueur du rayon qui détecte le bloc devant Nova
    public Vector2 feetOffset = new Vector2(0f, 0.14f); // le rayon part des pieds de Nova
    public LayerMask pushableMask;      // on détecte seulement le layer "Pushable"

    PlayerController controller;
    float pushTimer;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
    }

    void FixedUpdate()
    {
        // Nova ne marche pas : on remet le compteur à zéro
        if (!controller.IsMoving())
        {
            pushTimer = 0;
            return;
        }

        // On lance un rayon devant Nova, dans la direction où elle marche
        Vector2 start = (Vector2)transform.position + feetOffset;
        RaycastHit2D hit = Physics2D.Raycast(start, controller.moveInput, probeDistance, pushableMask);
        if (hit.collider == null)
        {
            pushTimer = 0;
            return;
        }

        PushBlock block = hit.collider.GetComponent<PushBlock>();
        if (block == null)
        {
            return;
        }

        // Nova pousse le bloc : on compte le temps, puis on le déplace
        pushTimer = pushTimer + Time.fixedDeltaTime;
        if (pushTimer >= pushDelay)
        {
            block.TryPush(controller.moveInput);
            pushTimer = 0;
        }
    }
}
