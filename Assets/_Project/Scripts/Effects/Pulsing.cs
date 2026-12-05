using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Pulsing : MonoBehaviour
{
    public Light2D glow;                
    public float minIntensity = 0.6f;
    public float maxIntensity = 1.1f;
    public float speed = 2f;

    void Update()
    {
        float wave = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
        glow.intensity = minIntensity + (maxIntensity - minIntensity) * wave;
    }
}
