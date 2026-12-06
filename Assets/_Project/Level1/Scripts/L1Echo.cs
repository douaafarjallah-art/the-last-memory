using UnityEngine;

// The ghost copy of Nova. It replays a recording in a loop.
public class L1Echo : MonoBehaviour
{
    private Vector3[] pos;
    private Sprite[] spr;
    private bool[] flip;
    private float interval;
    private float hold;
    private float t;
    private float holdTimer;
    private float trailTimer;
    private SpriteRenderer sr;
    private Material trailMat;
    private Vector3 lastPos;

    public void Init(Vector3[] p, Sprite[] s, bool[] f, float sampleInterval, float holdSeconds, Material unlit)
    {
        pos = p;
        spr = s;
        flip = f;
        interval = sampleInterval;
        hold = holdSeconds;
        trailMat = unlit;
        sr = GetComponent<SpriteRenderer>();
        transform.position = pos[0];
        lastPos = pos[0];
    }

    void Update()
    {
        if (pos == null || pos.Length < 2)
            return;

        t += Time.deltaTime;
        float f = t / interval;
        int a = (int)f;
        if (a >= pos.Length - 1)
        {
            a = pos.Length - 1;
            f = a;
            holdTimer += Time.deltaTime;
            if (holdTimer >= hold)
            {
                t = 0f;
                holdTimer = 0f;
            }
        }

        int b = Mathf.Min(a + 1, pos.Length - 1);
        transform.position = Vector3.Lerp(pos[a], pos[b], f - a);
        sr.sprite = spr[a];
        sr.flipX = flip[a];

        float flick = 0.55f + Mathf.PerlinNoise(Time.time * 9f, 1.7f) * 0.25f;
        if (Random.value < 0.02f)
            flick = 0.15f;
        sr.color = new Color(0.45f, 0.92f, 1f, flick);

        trailTimer += Time.deltaTime;
        if (trailTimer > 0.07f)
        {
            trailTimer = 0f;
            if ((transform.position - lastPos).sqrMagnitude > 0.0004f)
            {
                GameObject g = new GameObject("Trail");
                g.transform.position = transform.position;
                g.AddComponent<L1Afterimage>().Init(sr.sprite, sr.flipX, new Color(0.3f, 0.85f, 1f, 0.35f), trailMat);
            }
            lastPos = transform.position;
        }
    }
}
