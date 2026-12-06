using UnityEngine;

// A pressure plate. Pressed by Nova OR by her recorded echo.
public class L1Plate : MonoBehaviour
{
    public SpriteRenderer sr;
    public Sprite offSprite;
    public Sprite onSprite;
    public float radius = 0.6f;

    public bool Pressed { get; private set; }

    void Update()
    {
        bool now = false;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].GetComponent<L1PlayerMovement>() != null || hits[i].GetComponent<L1Echo>() != null)
                now = true;
        }

        if (now != Pressed)
        {
            Pressed = now;
            sr.sprite = now ? onSprite : offSprite;
            if (L1Audio.I != null)
                L1Audio.Play(now ? L1Audio.I.plateOn : L1Audio.I.plateOff, 0.8f);
        }
    }
}
