using UnityEngine;

// Draws a character in front of or behind objects depending on its height on the map.
public class L1YSort : MonoBehaviour
{
    public float footOffsetY = -0.55f;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        if (sr != null)
            sr.sortingOrder = (int)(-(transform.position.y + footOffsetY) * 10f);
    }
}
