using UnityEngine;
using UnityEngine.InputSystem;

// On Nova: finds the closest usable object and reacts to the E key.
public class L1Interactor : MonoBehaviour
{
    private L1PlayerMovement movement;

    void Start()
    {
        movement = GetComponent<L1PlayerMovement>();
    }

    void Update()
    {
        L1Game g = L1Game.I;
        if (g == null || g.hud == null)
            return;

        if (L1Game.Locked)
        {
            g.hud.SetPrompt("");
            return;
        }

        L1Interactable best = null;
        float bestDistance = 999f;
        Vector2 me = transform.position;
        for (int i = 0; i < L1Interactable.All.Count; i++)
        {
            L1Interactable it = L1Interactable.All[i];
            if (!it.isActiveAndEnabled || !it.CanInteract)
                continue;
            float d = Vector2.Distance(me, it.transform.position);
            if (d < it.range && d < bestDistance)
            {
                bestDistance = d;
                best = it;
            }
        }

        g.hud.SetPrompt(best != null ? "[E]  " + best.Prompt : "");

        Keyboard k = Keyboard.current;
        if (best != null && k != null && k.eKey.wasPressedThisFrame)
        {
            movement.PlayInteract();
            best.Interact();
        }
    }
}
