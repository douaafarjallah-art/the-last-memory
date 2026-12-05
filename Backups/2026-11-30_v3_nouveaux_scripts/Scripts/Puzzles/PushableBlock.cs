using UnityEngine;

// Bloc que Nova pousse. Le déplacement est fait par le Rigidbody2D (physique d'Unity).
// Ce script sert seulement à remettre le bloc à sa place de départ.
public class PushableBlock : MonoBehaviour
{
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;   // on retient la position de départ
    }

    public void ResetPosition()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        transform.position = startPosition;
    }
}
