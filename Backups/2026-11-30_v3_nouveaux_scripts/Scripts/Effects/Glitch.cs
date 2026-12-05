using UnityEngine;

// Effet "bug" numérique : de temps en temps, l'image tremble et change de couleur.
public class Glitch : MonoBehaviour
{
    public SpriteRenderer target;       // l'image qui "bugue"

    private float waitTimer = 2f;       // temps avant le prochain bug
    private float glitchTimer = 0f;     // temps restant du bug en cours
    private Vector3 startPosition;
    private Color normalColor;

    void Start()
    {
        startPosition = target.transform.localPosition;
    }

    void Update()
    {
        if (glitchTimer > 0)
        {
            // Pendant le bug : petit saut et couleur cyan ou magenta au hasard
            glitchTimer = glitchTimer - Time.deltaTime;
            target.transform.localPosition = startPosition + new Vector3(Random.Range(-0.06f, 0.06f), 0f, 0f);
            if (Random.value > 0.5f)
                target.color = Color.cyan;
            else
                target.color = Color.magenta;

            if (glitchTimer <= 0)
            {
                // Fin du bug : tout redevient normal
                target.transform.localPosition = startPosition;
                target.color = normalColor;
                waitTimer = Random.Range(1.5f, 4f);
            }
        }
        else
        {
            waitTimer = waitTimer - Time.deltaTime;
            if (waitTimer <= 0)
            {
                normalColor = target.color;   // on retient la couleur normale
                glitchTimer = 0.18f;
            }
        }
    }
}
