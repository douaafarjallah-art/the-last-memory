using UnityEngine;

// Dalle au-dessus du vide : quand Nova marche dessus, elle se fissure,
// tremble, disparaît, puis revient quelques secondes plus tard.
public class FallingTile : MonoBehaviour
{
    public SpriteRenderer visual;     // image de la dalle
    public Sprite normalSprite;       // dalle normale
    public Sprite crackedSprite;      // dalle fissurée
    public float crackTime = 0.9f;    // temps avant de disparaître
    public float goneTime = 2.4f;     // temps avant de revenir

    private Collider2D tileCollider;  // le trigger qui porte Nova (tag "Ground")
    private string state = "solid";   // "solid", "cracking" ou "gone"
    private float timer = 0f;
    private Vector3 startPosition;

    void Start()
    {
        tileCollider = GetComponent<Collider2D>();
        startPosition = visual.transform.localPosition;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && state == "solid")
        {
            state = "cracking";
            timer = crackTime;
            visual.sprite = crackedSprite;
        }
    }

    void Update()
    {
        if (state == "cracking")
        {
            timer = timer - Time.deltaTime;
            // Petit tremblement au hasard
            visual.transform.localPosition = startPosition + new Vector3(Random.Range(-0.04f, 0.04f), Random.Range(-0.04f, 0.04f), 0f);

            if (timer <= 0)
            {
                // La dalle disparaît : plus d'image, plus de sol
                state = "gone";
                timer = goneTime;
                visual.enabled = false;
                tileCollider.enabled = false;
                visual.transform.localPosition = startPosition;
            }
        }
        else if (state == "gone")
        {
            timer = timer - Time.deltaTime;
            if (timer <= 0)
            {
                // La dalle revient
                state = "solid";
                visual.sprite = normalSprite;
                visual.enabled = true;
                tileCollider.enabled = true;
            }
        }
    }
}
