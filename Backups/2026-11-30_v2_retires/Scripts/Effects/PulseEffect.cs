using UnityEngine;
using UnityEngine.Rendering.Universal;

// Pulsation douce : la taille et/ou la lumière grandissent et diminuent en boucle.
// Utilisé par le fragment, les terminaux, les checkpoints et le scanner.
public class PulseEffect : MonoBehaviour
{
    public Transform scaleTarget;   // objet qui grossit (peut être vide)
    public float scaleAmount = 0.04f;
    public Light2D lightTarget;     // lumière qui pulse (peut être vide)
    public Vector2 lightIntensityRange = new Vector2(0.6f, 1.1f); // intensité min et max
    public float speed = 2f;

    public float strength = 1f;     // 1 = normal, 0 = éteint (réglé par le checkpoint)

    Vector3 startScale;
    float phase; // décalage au hasard pour que tout ne pulse pas en même temps

    void Start()
    {
        phase = Random.Range(0f, 6.28f);
        if (scaleTarget != null)
        {
            startScale = scaleTarget.localScale;
        }
    }

    void Update()
    {
        // Sinus : valeur qui va de 0 à 1 puis revient à 0, en boucle
        float wave = (Mathf.Sin(Time.time * speed + phase) + 1f) / 2f;

        if (scaleTarget != null)
        {
            scaleTarget.localScale = startScale * (1f + scaleAmount * wave * strength);
        }

        if (lightTarget != null)
        {
            lightTarget.intensity = Mathf.Lerp(lightIntensityRange.x, lightIntensityRange.y, wave) * strength;
        }
    }
}
