using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;

namespace TheLastMemory.Puzzles
{
    /// <summary>
    /// Corbeille système : un bloc poussé dedans est « supprimé » puis restauré à sa position d'origine.
    /// C'est la sortie de secours qui empêche toute impasse dans les puzzles de blocs.
    /// </summary>
    public sealed class RecycleBin : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [SerializeField] private Light2D glow;
        [SerializeField] private UnityEvent onRecycled = new UnityEvent();

        private Vector3 baseScale;

        private void Awake()
        {
            baseScale = visual.localScale;
        }

        public void Consume(PushBlock block)
        {
            block.ResetToStart();
            onRecycled.Invoke();
            StopAllCoroutines();
            StartCoroutine(Gulp());
        }

        // Petit « rebond » de la corbeille et éclair lumineux.
        private IEnumerator Gulp()
        {
            for (float t = 0f; t < 0.35f; t += Time.deltaTime)
            {
                float k = Mathf.Sin(t / 0.35f * Mathf.PI);
                visual.localScale = new Vector3(baseScale.x * (1f + 0.15f * k), baseScale.y * (1f - 0.1f * k), 1f);
                if (glow != null)
                {
                    glow.intensity = k * 1.2f;
                }

                yield return null;
            }

            visual.localScale = baseScale;
            if (glow != null)
            {
                glow.intensity = 0f;
            }
        }
    }
}
