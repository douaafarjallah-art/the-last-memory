using UnityEngine;

// Les 2 façons de se déplacer pour un virus
public enum PatrolStyle
{
    Smooth,  // virus normal : glisse doucement
    Glitch   // virus corrompu : avance par petits sauts
}

// Virus qui patrouille entre plusieurs points. S'il touche Nova, elle retourne au checkpoint.
public class VirusPatrol : MonoBehaviour
{
    public LevelController level;     // pour renvoyer Nova au checkpoint
    public Vector2[] waypoints;       // les points de la patrouille (dans le monde)
    public PatrolStyle style = PatrolStyle.Smooth;
    public float speed = 1.3f;        // vitesse en cases par seconde
    public float waitTime = 0.5f;     // pause à chaque point
    public float glitchStepInterval = 0.32f; // temps entre deux sauts (virus corrompu)
    public Transform visual;          // l'image du virus (pour l'animation)
    public float bobAmplitude = 0.07f;// hauteur du flottement

    Rigidbody2D body;
    int targetIndex = 1;   // numéro du point vers lequel on va
    float waitTimer;       // temps de pause restant
    float glitchTimer;     // temps avant le prochain saut
    Vector3 visualStartPosition;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        visualStartPosition = visual.localPosition;
        body.position = waypoints[0]; // on commence au premier point
    }

    void FixedUpdate()
    {
        // En pause à un point
        if (waitTimer > 0)
        {
            waitTimer = waitTimer - Time.fixedDeltaTime;
            return;
        }

        Vector2 target = waypoints[targetIndex];
        Vector2 newPosition;

        if (style == PatrolStyle.Smooth)
        {
            // Avance un peu vers le point à chaque frame physique
            newPosition = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
        }
        else
        {
            // Avance seulement de temps en temps, mais d'un grand pas (effet "glitch")
            glitchTimer = glitchTimer - Time.fixedDeltaTime;
            if (glitchTimer > 0)
            {
                return;
            }

            glitchTimer = glitchStepInterval;
            newPosition = Vector2.MoveTowards(body.position, target, speed * glitchStepInterval);
        }

        body.MovePosition(newPosition);

        // Point atteint : pause, puis point suivant (retour au premier après le dernier)
        if (Vector2.Distance(newPosition, target) < 0.01f)
        {
            targetIndex = targetIndex + 1;
            if (targetIndex >= waypoints.Length)
            {
                targetIndex = 0;
            }

            waitTimer = waitTime;
        }
    }

    void Update()
    {
        // Le virus flotte et "respire" (sinus = mouvement de va-et-vient)
        float t = Time.time * 3f;
        visual.localPosition = visualStartPosition + Vector3.up * Mathf.Sin(t) * bobAmplitude;
        float squash = 1f + Mathf.Sin(t * 2f) * 0.04f;
        visual.localScale = new Vector3(squash, 2f - squash, 1f);
    }

    // Le virus touche quelque chose (son collider est un "trigger")
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            level.KillPlayer(false); // false = touché par un virus
        }
    }
}
