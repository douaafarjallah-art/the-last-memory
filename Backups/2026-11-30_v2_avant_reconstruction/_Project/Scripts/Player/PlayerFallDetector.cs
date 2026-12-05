using UnityEngine;

// Fait tomber Nova si ses pieds sont au-dessus du vide sans dalle pour la porter.
public class PlayerFallDetector : MonoBehaviour
{
    public PitMap pitMap;               // la grille des cases de vide
    public LevelController level;       // pour renvoyer Nova au checkpoint
    public Vector2 feetOffset = new Vector2(0f, 0.12f); // position des pieds par rapport à Nova
    public float grace = 0.06f;         // petite tolérance avant la chute

    float timer;

    void FixedUpdate()
    {
        // Pendant un retour au checkpoint, on ne vérifie rien
        if (level.isRespawning)
        {
            timer = 0;
            return;
        }

        Vector2 feetPosition = (Vector2)transform.position + feetOffset;

        if (pitMap.IsWalkable(feetPosition))
        {
            timer = 0; // sol solide : tout va bien
        }
        else
        {
            timer = timer + Time.fixedDeltaTime;
            if (timer >= grace)
            {
                timer = 0;
                level.KillPlayer(true); // true = chute dans le vide
            }
        }
    }
}
