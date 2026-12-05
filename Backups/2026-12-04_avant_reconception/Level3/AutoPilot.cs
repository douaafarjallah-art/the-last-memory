using UnityEngine;

// Pad "PILOTE AUTOMATIQUE" d'ECHO (défi CHOISIR).
// Quand Nova marche dessus, elle perd le contrôle : ECHO la transporte
// autour du noyau jusqu'au "jardin parfait"... puis la ramène au point de départ.
// GEN-3 n'est jamais sur ce chemin : le confort sans liberté tourne en rond.
public class AutoPilot : MonoBehaviour
{
    public Transform[] points;          // le trajet choisi par ECHO
    public Transform returnPoint;       // où Nova est déposée à la fin
    public float speed = 2.2f;
    public PlayerMovement player;
    public Level3Manager manager;
    public DialogueBox dialogueBox;
    public GameHUD hud;
    public string[] arriveLines;        // ECHO, après le 1er tour
    public string[] awakeLines;         // NOVA, à partir du 2e tour : elle comprend

    private int target = -1;            // -1 = pas de trajet en cours
    private int loops = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && target == -1)
        {
            target = 0;
            player.canMove = false;
            player.GetComponent<Rigidbody2D>().simulated = false;    // ECHO porte Nova : plus de collisions
            player.GetComponent<SpriteRenderer>().color = new Color(0.6f, 1f, 1f, 1f);   // teinte cyan
            hud.ShowMessage("PILOTE AUTOMATIQUE : ECHO décide pour toi");
            manager.blindTrust = manager.blindTrust + 1;     // Nova laisse ECHO décider
        }
    }

    void Update()
    {
        if (target == -1)
            return;

        Vector3 goal = points[target].position;
        player.transform.position = Vector3.MoveTowards(player.transform.position, goal, speed * Time.deltaTime);

        if (player.transform.position == goal)
        {
            target = target + 1;

            if (target == points.Length)
            {
                // Fin du trajet : retour au point de départ
                target = -1;
                loops = loops + 1;
                player.transform.position = returnPoint.position;
                player.GetComponent<Rigidbody2D>().simulated = true;
                player.GetComponent<SpriteRenderer>().color = Color.white;
                player.canMove = true;

                if (loops == 1)
                    dialogueBox.Show(arriveLines);
                else
                    dialogueBox.Show(awakeLines);
            }
        }
    }
}
