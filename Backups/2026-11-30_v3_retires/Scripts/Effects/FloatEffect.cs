using UnityEngine;

// Fait flotter un objet de haut en bas (fichiers, fragment, drones).
public class FloatEffect : MonoBehaviour
{
    public float amplitude = 0.08f;  // hauteur du mouvement
    public float speed = 2f;         // vitesse du mouvement

    Vector3 startPosition;
    float phase; // décalage au hasard pour que tous les objets ne flottent pas en même temps

    void Start()
    {
        startPosition = transform.localPosition;
        phase = Random.Range(0f, 6.28f);
    }

    void Update()
    {
        // Mathf.Sin donne une valeur entre -1 et 1 qui change doucement avec le temps
        float offset = Mathf.Sin(Time.time * speed + phase) * amplitude;
        transform.localPosition = startPosition + new Vector3(0f, offset, 0f);
    }
}
