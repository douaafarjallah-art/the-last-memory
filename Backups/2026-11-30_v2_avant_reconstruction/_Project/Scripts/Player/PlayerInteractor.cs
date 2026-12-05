using UnityEngine;
using UnityEngine.InputSystem;

// Permet à Nova d'utiliser les objets proches avec la touche E.
public class PlayerInteractor : MonoBehaviour
{
    public InputActionReference interactAction;   // l'action "Interact" (touche E)
    public float radius = 1.15f;                  // distance maximale pour utiliser un objet
    public LayerMask interactableMask;            // on cherche seulement sur le layer "Interactable"
    public CharacterSpriteAnimator spriteAnimator;// pour jouer la pose "Interact"
    public SpriteRenderer interactionPanel;       // panneau holographique au-dessus de Nova
    public float panelDuration = 0.7f;

    public Interactable currentTarget;  // objet le plus proche (null = aucun). Le HUD l'utilise.
    public bool blocked;                // true pendant un dialogue ou la fin du niveau

    PlayerController controller;
    float panelTimer;
    bool wasBlockedLastFrame; // évite que le E qui ferme un dialogue rouvre aussitôt l'objet

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        interactAction.action.Enable();
        interactionPanel.enabled = false;
    }

    void Update()
    {
        // 1. Chercher l'objet le plus proche
        currentTarget = null;
        if (!blocked && controller.canMove)
        {
            currentTarget = FindNearest();
        }

        // 2. Si on appuie sur E à côté d'un objet : on l'utilise
        //    (pas sur l'image où un dialogue vient de se fermer avec ce même E)
        if (currentTarget != null && !wasBlockedLastFrame && interactAction.action.WasPressedThisFrame())
        {
            controller.FaceTowards(currentTarget.transform.position - transform.position);
            spriteAnimator.PlayInteract();
            interactionPanel.enabled = true;
            panelTimer = panelDuration;
            currentTarget.Interact();
        }

        // 3. Cacher le panneau holographique après un moment
        if (panelTimer > 0)
        {
            panelTimer = panelTimer - Time.deltaTime;
            if (panelTimer <= 0)
            {
                interactionPanel.enabled = false;
            }
        }

        wasBlockedLastFrame = blocked;
    }

    Interactable FindNearest()
    {
        // Tous les colliders du layer "Interactable" dans un cercle autour de Nova
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius, interactableMask);

        Interactable nearest = null;
        float nearestDistance = 9999f;
        foreach (Collider2D hit in hits)
        {
            Interactable item = hit.GetComponent<Interactable>();
            if (item == null || !item.CanInteract())
            {
                continue;
            }

            float distance = Vector2.Distance(transform.position, item.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = item;
            }
        }

        return nearest;
    }
}
