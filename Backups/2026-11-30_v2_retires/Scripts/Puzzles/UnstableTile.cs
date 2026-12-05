using UnityEngine;

// Dalle posée au-dessus du vide :
// Nova marche dessus -> elle se fissure et tremble -> elle disparaît -> elle réapparaît.
public class UnstableTile : MonoBehaviour
{
    public UnstableTileSettings settings; // durées partagées par toutes les dalles
    public PitMap pitMap;                 // la grille du vide
    public SpriteRenderer visual;         // l'image de la dalle
    public Sprite stableSprite;           // dalle normale
    public Sprite crackedSprite;          // dalle fissurée
    public Color crackColor = new Color(1f, 0.75f, 0.85f, 1f);

    public Vector3Int cell;   // case de la grille où se trouve la dalle

    bool isCracking;   // la dalle est en train de se fissurer
    bool isGone;       // la dalle a disparu
    bool isReforming;  // la dalle réapparaît
    float timer;       // temps restant dans l'étape actuelle
    Vector3 visualStartPosition;

    void Start()
    {
        visualStartPosition = visual.transform.localPosition;
        cell = pitMap.WorldToCell(transform.position);
        pitMap.AddTile(this); // la grille du vide connaît maintenant cette dalle
    }

    // La dalle porte Nova seulement si elle n'a pas disparu
    public bool IsSolid()
    {
        return !isGone && !isReforming;
    }

    // Nova arrive sur la dalle (le collider de la dalle est un "trigger")
    void OnTriggerEnter2D(Collider2D other)
    {
        StartCracking(other);
    }

    // Nova reste sur la dalle (utile quand la dalle vient de réapparaître sous elle)
    void OnTriggerStay2D(Collider2D other)
    {
        StartCracking(other);
    }

    void StartCracking(Collider2D other)
    {
        bool isStable = !isCracking && !isGone && !isReforming;
        bool isNova = other.GetComponent<PlayerController>() != null;
        if (isStable && isNova)
        {
            isCracking = true;
            timer = settings.crackDuration;
            visual.sprite = crackedSprite;
            visual.color = crackColor;
        }
    }

    void Update()
    {
        if (isCracking)
        {
            timer = timer - Time.deltaTime;

            // Le tremblement devient plus fort quand la chute approche
            float progress = 1f - timer / settings.crackDuration;
            Vector2 shake = Random.insideUnitCircle * settings.shakeAmplitude * progress;
            visual.transform.localPosition = visualStartPosition + (Vector3)shake;

            if (timer <= 0)
            {
                // La dalle disparaît
                isCracking = false;
                isGone = true;
                timer = settings.goneDuration;
                visual.enabled = false;
                visual.transform.localPosition = visualStartPosition;
            }
        }
        else if (isGone)
        {
            timer = timer - Time.deltaTime;
            if (timer <= 0)
            {
                // La dalle commence à réapparaître
                isGone = false;
                isReforming = true;
                timer = settings.reformDuration;
                visual.enabled = true;
                visual.sprite = stableSprite;
            }
        }
        else if (isReforming)
        {
            timer = timer - Time.deltaTime;

            // Clignotement : alterne entre transparente et presque opaque
            if ((int)(timer * 20) % 2 == 0)
            {
                visual.color = new Color(1f, 1f, 1f, 0.35f);
            }
            else
            {
                visual.color = new Color(1f, 1f, 1f, 0.8f);
            }

            if (timer <= 0)
            {
                // La dalle est de nouveau solide
                isReforming = false;
                visual.color = Color.white;
            }
        }
    }
}
