using UnityEngine;
using UnityEngine.Rendering.Universal;

// HoloPad : il s'allume quand un bloc (tag "Block") est posé dessus.
public class Pad : MonoBehaviour
{
    public bool isPressed = false;   // true quand un bloc est dessus
    public SpriteRenderer visual;    // image du pad
    public Light2D glow;             // lumière du pad

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Block"))
        {
            isPressed = true;
            visual.color = new Color(0.45f, 1f, 1f, 1f);   // cyan
            glow.intensity = 1.1f;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Block"))
        {
            isPressed = false;
            visual.color = new Color(0.55f, 0.6f, 1f, 0.85f);   // bleu pâle
            glow.intensity = 0f;
        }
    }
}
