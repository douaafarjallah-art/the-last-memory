using UnityEngine;

// Virus qui fait des allers-retours entre deux points. S'il touche Nova, elle meurt.
public class Virus : MonoBehaviour
{
    public Vector2 pointA;            // premier point de la patrouille
    public Vector2 pointB;            // deuxième point
    public float speed = 1.3f;        // vitesse
    public float waitTime = 0.5f;     // pause à chaque bout
    public bool glitchMove = false;   // true = virus corrompu qui avance par sauts

    private Vector2 target;           // point vers lequel il va
    private float waitTimer = 0f;
    private float jumpTimer = 0f;

    void Start()
    {
        transform.position = pointA;
        target = pointB;
    }

    void Update()
    {
        // Pause à un bout du trajet
        if (waitTimer > 0)
        {
            waitTimer = waitTimer - Time.deltaTime;
            return;
        }

        if (glitchMove)
        {
            // Virus corrompu : un grand pas toutes les 0,32 secondes
            jumpTimer = jumpTimer - Time.deltaTime;
            if (jumpTimer <= 0)
            {
                jumpTimer = 0.32f;
                transform.position = Vector2.MoveTowards(transform.position, target, speed * 0.32f);
            }
        }
        else
        {
            // Virus normal : avance un peu à chaque image
            transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
        }

        // Arrivé : on fait une pause puis on repart vers l'autre point
        if ((Vector2)transform.position == target)
        {
            waitTimer = waitTime;
            if (target == pointA)
                target = pointB;
            else
                target = pointA;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerMovement>().Die("Infection détectée : restauration...");
        }
    }
}
