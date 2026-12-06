using UnityEngine;

public class L1Particle : MonoBehaviour
{
    public Vector2 velocity;
    public float life = 1f;

    private float t;
    private SpriteRenderer sr;
    private Color baseColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
    }

    void Update()
    {
        t += Time.deltaTime;
        transform.position += (Vector3)(velocity * Time.deltaTime);
        velocity *= (1f - 2.2f * Time.deltaTime);
        sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * (1f - t / life));
        if (t >= life)
            Destroy(gameObject);
    }
}
