using UnityEngine;

// La caméra suit Nova en douceur et ne sort pas du niveau.
public class CameraFollow : MonoBehaviour
{
    public Transform player;          // Nova
    public float smoothSpeed = 5f;    // plus c'est grand, plus la caméra suit vite
    public float minX = 8f;           // limites de la caméra dans le niveau
    public float maxX = 11f;
    public float minY = 4.5f;
    public float maxY = 47.5f;

    private float shakeTime = 0f;     // temps de tremblement restant

    void Start()
    {
        // Au début, la caméra se place directement sur Nova
        transform.position = new Vector3(player.position.x, player.position.y, -10f);
    }

    void LateUpdate()
    {
        // Position voulue : sur Nova, mais sans dépasser les limites
        float x = Mathf.Clamp(player.position.x, minX, maxX);
        float y = Mathf.Clamp(player.position.y + 0.5f, minY, maxY);
        Vector3 target = new Vector3(x, y, -10f);

        // On avance un peu vers la position voulue à chaque image (mouvement fluide)
        transform.position = Vector3.Lerp(transform.position, target, smoothSpeed * Time.deltaTime);

        // Tremblement : petit décalage au hasard
        if (shakeTime > 0)
        {
            shakeTime = shakeTime - Time.deltaTime;
            transform.position = transform.position + new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f), 0f);
        }
    }

    public void Shake()
    {
        shakeTime = 0.3f;
    }
}
