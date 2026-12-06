using UnityEngine;

// Floating specks of data around Nova, to bring the dark to life.
public class L1Dust : MonoBehaviour
{
    public Transform follow;
    public Sprite sprite;
    public Material material;
    public int count = 45;
    public float radius = 9f;

    private Transform[] bits;
    private Vector2[] vel;

    void Start()
    {
        bits = new Transform[count];
        vel = new Vector2[count];
        for (int i = 0; i < count; i++)
        {
            GameObject g = new GameObject("Dust");
            g.transform.SetParent(transform, false);
            SpriteRenderer sr = g.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 700;
            sr.color = new Color(0.55f, 0.9f, 1f, Random.Range(0.15f, 0.4f));
            if (material != null)
                sr.sharedMaterial = material;
            g.transform.localScale = Vector3.one * Random.Range(0.6f, 1.5f);
            bits[i] = g.transform;
            vel[i] = new Vector2(Random.Range(-0.25f, 0.25f), Random.Range(0.05f, 0.4f));
            Respawn(i, true);
        }
    }

    void Respawn(int i, bool anywhere)
    {
        Vector2 c = follow.position;
        Vector2 p = Random.insideUnitCircle * radius;
        if (!anywhere)
            p = p.normalized * radius;
        bits[i].position = c + p;
    }

    void Update()
    {
        Vector2 c = follow.position;
        for (int i = 0; i < count; i++)
        {
            bits[i].position += (Vector3)(vel[i] * Time.deltaTime);
            if (((Vector2)bits[i].position - c).sqrMagnitude > radius * radius * 1.1f)
                Respawn(i, false);
        }
    }
}
