using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;

// Corbeille : un bloc poussé dedans retourne à sa position de départ.
// C'est la sortie de secours si un bloc est coincé.
public class RecycleBin : MonoBehaviour
{
    public Transform visual;        // l'image de la corbeille
    public Light2D glow;            // petit éclair de lumière
    public UnityEvent onRecycled;   // actions réglées dans l'Inspector (ici : afficher un message)

    Vector3 startScale;

    void Awake()
    {
        startScale = visual.localScale;
    }

    // Appelé par le bloc quand il arrive dans la corbeille
    public void Consume(PushBlock block)
    {
        block.ResetToStart();
        onRecycled.Invoke();
        StopAllCoroutines();
        StartCoroutine(Bounce());
    }

    // La corbeille "avale" le bloc : petit rebond + lumière
    IEnumerator Bounce()
    {
        float time = 0;
        while (time < 0.35f)
        {
            time = time + Time.deltaTime;
            float k = Mathf.Sin(time / 0.35f * Mathf.PI); // monte puis redescend (0 -> 1 -> 0)
            visual.localScale = new Vector3(startScale.x * (1f + 0.15f * k), startScale.y * (1f - 0.1f * k), 1f);
            glow.intensity = k * 1.2f;
            yield return null;
        }

        visual.localScale = startScale;
        glow.intensity = 0f;
    }
}
