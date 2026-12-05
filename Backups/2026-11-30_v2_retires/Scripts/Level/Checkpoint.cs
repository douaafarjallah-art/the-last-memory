using UnityEngine;
using UnityEngine.Rendering.Universal;

// Point de sauvegarde : un hologramme de Nova qui s'allume quand elle passe dessus.
public class Checkpoint : MonoBehaviour
{
    public string id = "checkpoint";   // nom unique du checkpoint (sauvegardé)
    public LevelController level;
    public Transform spawnPoint;       // où Nova réapparaît
    public SpriteRenderer hologram;    // l'image de l'hologramme
    public Light2D glow;               // sa lumière
    public PulseEffect pulse;          // pulsation de la lumière
    public Color dormantColor = new Color(0.6f, 0.75f, 1f, 0.35f); // éteint
    public Color activeColor = new Color(0.75f, 1f, 1f, 0.95f);    // allumé

    public Vector3 GetSpawnPosition()
    {
        return spawnPoint.position;
    }

    // Nova entre dans la zone du checkpoint (collider "trigger")
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            level.ActivateCheckpoint(this);
        }
    }

    // Allume ou éteint l'hologramme
    public void SetActivated(bool activated)
    {
        if (activated)
        {
            hologram.color = activeColor;
            pulse.strength = 1f;
        }
        else
        {
            hologram.color = dormantColor;
            pulse.strength = 0.25f;
        }
    }
}
