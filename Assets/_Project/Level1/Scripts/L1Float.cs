using UnityEngine;

// Makes an object float up and down gently.
public class L1Float : MonoBehaviour
{
    public float amplitude = 0.08f;
    public float speed = 2f;

    private Vector3 start;
    private float phase;

    void Start()
    {
        start = transform.localPosition;
        phase = Random.value * 6f;
    }

    void Update()
    {
        transform.localPosition = start + Vector3.up * Mathf.Sin(Time.time * speed + phase) * amplitude;
    }
}
