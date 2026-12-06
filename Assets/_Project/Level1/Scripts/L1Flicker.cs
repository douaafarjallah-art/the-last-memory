using UnityEngine;
using UnityEngine.Rendering.Universal;

// Makes a light flicker. During the collapse every light goes crazy.
public class L1Flicker : MonoBehaviour
{
    public static bool chaos;

    public Light2D target;
    public float amount = 0.15f;
    public float speed = 3f;

    private float baseIntensity;
    private float seed;

    void Start()
    {
        baseIntensity = target.intensity;
        seed = Random.value * 100f;
    }

    void Update()
    {
        float n = Mathf.PerlinNoise(Time.time * speed, seed);
        float k = 1f - amount + amount * 2f * n;
        if (chaos)
            k = Random.value < 0.5f ? 0.05f : 1.8f;
        target.intensity = baseIntensity * k;
    }
}
