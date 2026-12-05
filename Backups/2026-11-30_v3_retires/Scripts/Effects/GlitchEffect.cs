using UnityEngine;

// Effet "glitch" numérique : de temps en temps, l'image saute de quelques pixels
// et change de couleur (cyan / magenta) pendant un court instant.
public class GlitchEffect : MonoBehaviour
{
    public SpriteRenderer target;     // l'image qui "bugue"
    public Vector2 intervalRange = new Vector2(1.5f, 4f); // temps entre deux glitchs (min, max)
    public float burstDuration = 0.18f;   // durée d'un glitch
    public float jitter = 0.06f;          // distance du saut
    public Color tintA = new Color(0.4f, 1f, 1f, 1f);   // cyan
    public Color tintB = new Color(1f, 0.35f, 0.85f, 1f); // magenta

    public Color baseColor = Color.white; // couleur normale de l'image

    Vector3 startPosition;
    float timer;        // temps avant le prochain glitch (ou fin du glitch en cours)
    bool isGlitching;

    void Start()
    {
        startPosition = target.transform.localPosition;
        timer = Random.Range(intervalRange.x, intervalRange.y);
    }

    void Update()
    {
        timer = timer - Time.deltaTime;

        if (!isGlitching)
        {
            target.color = baseColor;
            if (timer <= 0)
            {
                // Début d'un glitch
                isGlitching = true;
                timer = burstDuration;
            }

            return;
        }

        // Pendant le glitch : petit saut au hasard et couleur au hasard
        Vector2 offset = Random.insideUnitCircle * jitter;
        target.transform.localPosition = startPosition + new Vector3(offset.x, offset.y * 0.3f, 0f);
        if (Random.value > 0.5f)
        {
            target.color = baseColor * tintA;
        }
        else
        {
            target.color = baseColor * tintB;
        }

        if (timer <= 0)
        {
            // Fin du glitch : on remet tout comme avant
            isGlitching = false;
            target.transform.localPosition = startPosition;
            target.color = baseColor;
            timer = Random.Range(intervalRange.x, intervalRange.y);
        }
    }
}
