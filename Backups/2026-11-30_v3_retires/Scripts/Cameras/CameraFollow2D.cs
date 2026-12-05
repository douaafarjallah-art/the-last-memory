using UnityEngine;

// La caméra suit Nova en douceur, sans sortir du niveau.
public class CameraFollow2D : MonoBehaviour
{
    public Transform target;       // Nova
    public Vector2 offset = new Vector2(0f, 0.5f); // la caméra vise un peu au-dessus de Nova
    public float smoothTime = 0.15f;               // plus c'est grand, plus la caméra est lente
    public Rect bounds = new Rect(0f, 0f, 19f, 52f); // limites du niveau

    public Vector2 shakeOffset;    // décalage ajouté par le CameraShaker

    Camera cam;
    Vector3 velocity;              // utilisé par SmoothDamp

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    // Place la caméra directement sur Nova (début du niveau, retour au checkpoint)
    public void SnapToTarget()
    {
        Vector3 position = GetWantedPosition();
        transform.position = position;
        velocity = Vector3.zero;
    }

    // LateUpdate : après le déplacement de Nova
    void LateUpdate()
    {
        Vector3 wanted = GetWantedPosition();
        Vector3 currentWithoutShake = transform.position - (Vector3)shakeOffset;
        Vector3 smoothed = Vector3.SmoothDamp(currentWithoutShake, wanted, ref velocity, smoothTime);
        transform.position = smoothed + (Vector3)shakeOffset;
    }

    // Position voulue : sur Nova, mais bloquée aux bords du niveau
    Vector3 GetWantedPosition()
    {
        float halfHeight = cam.orthographicSize;      // moitié de la hauteur visible
        float halfWidth = halfHeight * cam.aspect;    // moitié de la largeur visible

        float x = target.position.x + offset.x;
        float y = target.position.y + offset.y;

        // Si le niveau est plus étroit que l'écran : on centre. Sinon : on bloque aux bords.
        if (bounds.width <= halfWidth * 2)
        {
            x = bounds.center.x;
        }
        else
        {
            x = Mathf.Clamp(x, bounds.xMin + halfWidth, bounds.xMax - halfWidth);
        }

        if (bounds.height <= halfHeight * 2)
        {
            y = bounds.center.y;
        }
        else
        {
            y = Mathf.Clamp(y, bounds.yMin + halfHeight, bounds.yMax - halfHeight);
        }

        return new Vector3(x, y, transform.position.z);
    }
}
