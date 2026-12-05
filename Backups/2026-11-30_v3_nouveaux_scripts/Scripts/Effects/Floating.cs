using UnityEngine;

// Fait flotter un objet de haut en bas (fichiers, fragment, drones, virus).
public class Floating : MonoBehaviour
{
    public float height = 0.08f;   // hauteur du mouvement
    public float speed = 2f;       // vitesse du mouvement

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        // Mathf.Sin donne une valeur qui va de -1 à 1, puis revient, en boucle
        float offset = Mathf.Sin(Time.time * speed) * height;
        transform.localPosition = startPosition + new Vector3(0f, offset, 0f);
    }
}
