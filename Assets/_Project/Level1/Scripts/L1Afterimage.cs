using UnityEngine;

// A fading copy of a sprite: the glowing trail behind Nova's echo.
public class L1Afterimage : MonoBehaviour
{
    private SpriteRenderer sr;
    private float t;
    private Color c;
    public float life = 0.4f;

    public void Init(Sprite sprite, bool flip, Color color, Material mat)
    {
        sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.flipX = flip;
        sr.color = color;
        sr.sortingOrder = 40;
        if (mat != null)
            sr.sharedMaterial = mat;
        c = color;
    }

    void Update()
    {
        t += Time.deltaTime;
        sr.color = new Color(c.r, c.g, c.b, c.a * (1f - t / life));
        if (t >= life)
            Destroy(gameObject);
    }
}
