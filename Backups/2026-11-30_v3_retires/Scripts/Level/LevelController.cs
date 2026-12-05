using System.Collections;
using UnityEngine;

// Chef d'orchestre du niveau : démarrage, checkpoints, mort et retour de Nova au checkpoint.
public class LevelController : MonoBehaviour
{
    [Header("Progression")]
    public int levelId = 2;               // numéro de ce niveau
    public int fragmentsBeforeLevel = 1;  // fragments déjà gagnés dans le Level 1

    [Header("Références")]
    public PlayerController player;
    public PlayerVisualFx playerFx;
    public CameraFollow2D cameraFollow;
    public CameraShaker shaker;
    public ScreenFader fader;
    public HudController hud;
    public ClueJournal journal;

    [Header("Checkpoints")]
    public Checkpoint startCheckpoint;    // checkpoint du début du niveau
    public Checkpoint[] checkpoints;      // tous les checkpoints du niveau

    [Header("Messages")]
    public string fallMessage = "Chute dans le vide : restauration...";
    public string virusMessage = "Infection détectée : restauration...";
    public string checkpointMessage = "Point de restauration synchronisé";

    public bool isRespawning; // true pendant le retour au checkpoint

    Checkpoint currentCheckpoint;

    void Awake()
    {
        // Préparer la progression et récupérer les indices déjà lus (sauvegarde)
        GameManager gameManager = GameManager.GetOrCreate();
        gameManager.BeginLevel(levelId, fragmentsBeforeLevel);
        journal.Restore(gameManager.clues);
    }

    void Start()
    {
        // Choisir le checkpoint : celui de la sauvegarde s'il existe, sinon celui du départ
        currentCheckpoint = startCheckpoint;
        foreach (Checkpoint checkpoint in checkpoints)
        {
            if (checkpoint.id == GameManager.Instance.checkpointId)
            {
                currentCheckpoint = checkpoint;
            }
        }

        // Allumer seulement le checkpoint actuel
        foreach (Checkpoint checkpoint in checkpoints)
        {
            checkpoint.SetActivated(checkpoint == currentCheckpoint);
        }

        // Placer Nova et la caméra, puis fondu depuis le noir
        player.TeleportTo(currentCheckpoint.GetSpawnPosition());
        cameraFollow.SnapToTarget();
        fader.SetBlack(1f);
        StartCoroutine(fader.FadeTo(0f, 1.2f));
    }

    // Appelé par un Checkpoint quand Nova passe dessus
    public void ActivateCheckpoint(Checkpoint checkpoint)
    {
        if (checkpoint == currentCheckpoint)
        {
            return;
        }

        currentCheckpoint.SetActivated(false);
        currentCheckpoint = checkpoint;
        currentCheckpoint.SetActivated(true);
        GameManager.Instance.SetCheckpoint(checkpoint.id);
        hud.ShowToast(checkpointMessage);
    }

    // Appelé quand Nova tombe (fell = true) ou touche un virus (fell = false)
    public void KillPlayer(bool fell)
    {
        if (!isRespawning)
        {
            StartCoroutine(Respawn(fell));
        }
    }

    IEnumerator Respawn(bool fell)
    {
        isRespawning = true;
        player.canMove = false;

        // Retour visuel : tremblement + message
        if (fell)
        {
            shaker.Shake(0.12f, 0.3f);
            hud.ShowToast(fallMessage);
        }
        else
        {
            shaker.Shake(0.2f, 0.3f);
            hud.ShowToast(virusMessage);
        }

        yield return playerFx.Vanish(fell);       // Nova disparaît
        yield return fader.FadeTo(0.85f, 0.25f);   // l'écran s'assombrit

        player.TeleportTo(currentCheckpoint.GetSpawnPosition()); // retour au checkpoint
        cameraFollow.SnapToTarget();

        yield return fader.FadeTo(0f, 0.35f);      // l'écran se rallume
        yield return playerFx.Appear();            // Nova réapparaît

        player.canMove = true;
        isRespawning = false;
    }
}
