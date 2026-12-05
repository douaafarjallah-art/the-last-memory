using UnityEngine;
using UnityEngine.Rendering.Universal;

// HoloPad : il devient actif quand un bloc est posé dessus.
// Il hérite d'ActivationSignal : il a donc la variable isActive.
public class PressurePad : ActivationSignal
{
    public LayerMask blockMask;      // on cherche seulement les blocs (layer "Pushable")
    public SpriteRenderer visual;    // l'image du pad
    public Light2D glow;             // lumière allumée quand le pad est actif
    public Color idleColor = new Color(0.55f, 0.6f, 1f, 0.85f);
    public Color activeColor = new Color(0.45f, 1f, 1f, 1f);
    public float activeLightIntensity = 1.1f;

    void Start()
    {
        UpdateLook();
    }

    void FixedUpdate()
    {
        // Y a-t-il un bloc immobile sur le pad ?
        bool hasBlock = false;
        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, new Vector2(0.4f, 0.4f), 0f, blockMask);
        foreach (Collider2D hit in hits)
        {
            PushBlock block = hit.GetComponent<PushBlock>();
            if (block != null && !block.IsMoving())
            {
                hasBlock = true;
            }
        }

        // On change l'apparence seulement si l'état a changé
        if (hasBlock != isActive)
        {
            isActive = hasBlock;
            UpdateLook();
        }
    }

    void UpdateLook()
    {
        if (isActive)
        {
            visual.color = activeColor;
            glow.intensity = activeLightIntensity;
        }
        else
        {
            visual.color = idleColor;
            glow.intensity = 0f;
        }
    }
}
