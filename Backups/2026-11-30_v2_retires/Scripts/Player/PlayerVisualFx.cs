using System.Collections;
using UnityEngine;

// Petites animations de Nova quand elle meurt et quand elle réapparaît.
// Ce sont des coroutines : des fonctions qui durent plusieurs images.
public class PlayerVisualFx : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public float vanishDuration = 0.45f;
    public float appearDuration = 0.4f;
    public Color infectedColor = new Color(1f, 0.25f, 0.3f, 1f);  // rouge (virus)
    public Color restoreColor = new Color(0.4f, 1f, 1f, 1f);      // cyan (réapparition)

    // Disparition : "fell" = true si Nova est tombée, false si un virus l'a touchée
    public IEnumerator Vanish(bool fell)
    {
        float time = 0;
        while (time < vanishDuration)
        {
            time = time + Time.deltaTime;
            float progress = time / vanishDuration; // de 0 à 1

            if (fell)
            {
                // Aspirée par le vide : Nova rétrécit et devient transparente
                transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.15f, progress);
                spriteRenderer.color = new Color(1f, 1f, 1f, 1f - progress);
            }
            else
            {
                // Infection : Nova clignote en rouge
                if ((int)(time * 24) % 2 == 0)
                {
                    spriteRenderer.color = infectedColor;
                }
                else
                {
                    spriteRenderer.color = Color.white;
                }
            }

            yield return null; // attendre l'image suivante
        }

        spriteRenderer.color = new Color(1f, 1f, 1f, 0f); // invisible
        transform.localScale = Vector3.one;
    }

    // Réapparition : Nova clignote en cyan
    public IEnumerator Appear()
    {
        float time = 0;
        while (time < appearDuration)
        {
            time = time + Time.deltaTime;
            if ((int)(time * 20) % 2 == 0)
            {
                spriteRenderer.color = restoreColor;
            }
            else
            {
                spriteRenderer.color = new Color(1f, 1f, 1f, 0.3f);
            }

            yield return null;
        }

        spriteRenderer.color = Color.white;
    }
}
