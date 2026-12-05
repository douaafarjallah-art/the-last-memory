using System.Collections;
using TheLastMemory.Level;
using UnityEngine;

namespace TheLastMemory.Player
{
    /// <summary>Animations de disparition / réapparition de Nova (chute, infection, restauration).</summary>
    public sealed class PlayerVisualFx : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField, Min(0.05f)] private float vanishDuration = 0.45f;
        [SerializeField, Min(0.05f)] private float appearDuration = 0.4f;
        [SerializeField] private Color infectedColor = new Color(1f, 0.25f, 0.3f, 1f);
        [SerializeField] private Color restoreColor = new Color(0.4f, 1f, 1f, 1f);

        public IEnumerator Vanish(DeathCause cause)
        {
            Transform visual = spriteRenderer.transform;
            Vector3 baseScale = Vector3.one;
            for (float t = 0f; t < vanishDuration; t += Time.deltaTime)
            {
                float k = t / vanishDuration;
                if (cause == DeathCause.Fall)
                {
                    // Aspirée par le vide : rétrécit et s'assombrit.
                    visual.localScale = baseScale * Mathf.Lerp(1f, 0.15f, k);
                    spriteRenderer.color = Color.Lerp(Color.white, new Color(0.2f, 0.1f, 0.4f, 0f), k);
                }
                else
                {
                    // Infection : clignotement rouge et tremblement.
                    spriteRenderer.color = (int)(t * 24f) % 2 == 0 ? infectedColor : Color.white;
                    visual.localScale = baseScale * (1f + Random.Range(-0.06f, 0.06f));
                }

                yield return null;
            }

            spriteRenderer.color = new Color(1f, 1f, 1f, 0f);
            visual.localScale = baseScale;
        }

        public IEnumerator Appear()
        {
            for (float t = 0f; t < appearDuration; t += Time.deltaTime)
            {
                bool on = (int)(t * 20f) % 2 == 0;
                spriteRenderer.color = on ? restoreColor : new Color(1f, 1f, 1f, 0.3f);
                yield return null;
            }

            spriteRenderer.color = Color.white;
        }
    }
}
