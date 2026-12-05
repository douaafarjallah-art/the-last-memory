using UnityEngine;
using UnityEngine.Rendering.Universal;

// Fait "respirer" une lumière : elle devient plus forte puis plus faible, en boucle.
public class Pulsing : MonoBehaviour
{
    public Light2D glow;                 // la lumière à animer
    public float minIntensity = 0.6f;
    public float maxIntensity = 1.1f;
    public float speed = 2f;

    void Update()
    {
        // wave va de 0 à 1 puis revient à 0
        float wave = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
        glow.intensity = minIntensity + (maxIntensity - minIntensity) * wave;
    }
}
