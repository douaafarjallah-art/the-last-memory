using UnityEngine;
using UnityEngine.Rendering.Universal;

// The only light in the dark world. It flickers and grows when Nova regains memories.
public class L1PlayerLight : MonoBehaviour
{
    public Light2D glow;
    public float baseRadius = 3.2f;
    public float flicker = 0.12f;

    private float radius;
    private float target;
    private float speed = 1.5f;

    void Awake()
    {
        radius = baseRadius;
        target = baseRadius;
    }

    void Update()
    {
        radius = Mathf.MoveTowards(radius, target, speed * Time.deltaTime);
        float noise = Mathf.PerlinNoise(Time.time * 5f, 3.3f) - 0.5f;
        glow.pointLightOuterRadius = Mathf.Max(0.2f, radius + noise * flicker * 2f);
    }

    public void Grow(float amount)
    {
        target += amount;
        speed = 1.5f;
    }

    public void GrowTo(float value, float seconds)
    {
        target = value;
        speed = Mathf.Abs(value - radius) / Mathf.Max(0.1f, seconds);
    }

    public void SetRadius(float value)
    {
        radius = value;
        target = value;
    }
}
