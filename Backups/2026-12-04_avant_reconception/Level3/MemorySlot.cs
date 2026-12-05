using UnityEngine;
using UnityEngine.Rendering.Universal;

// ÉPREUVE 2 : SE SOUVENIR — un socle de la galerie.
// Le socle est "juste" quand le BON cristal-souvenir est posé dessus.
// Un socle juste donne son sens au souvenir suivant (nextMemory) :
// sans la chute, « je n'ai plus peur de tomber » reste gris.
public class MemorySlot : MonoBehaviour
{
    public GameObject correctMemory;     // le vrai souvenir de cette place
    public SpriteRenderer nextMemory;    // le souvenir heureux qui dépend de celui-ci (peut être vide)
    public Light2D glow;                 // lumière du socle

    public bool ok = false;              // le bon souvenir est-il posé ?

    private Color warm = new Color(1f, 0.85f, 0.5f, 1f);    // souvenir qui a du sens
    private Color grey = new Color(0.4f, 0.4f, 0.45f, 1f);  // souvenir vide de sens

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == correctMemory)
            ok = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject == correctMemory)
            ok = false;
    }

    void Update()
    {
        if (ok)
        {
            glow.color = warm;
            if (nextMemory != null)
                nextMemory.color = warm;
        }
        else
        {
            glow.color = new Color(0.5f, 0.6f, 1f, 1f);
            if (nextMemory != null)
                nextMemory.color = grey;
        }
    }
}
