using System.Collections;
using TheLastMemory.Cameras;
using TheLastMemory.Effects;
using TheLastMemory.Player;
using TheLastMemory.UI;
using UnityEngine;

namespace TheLastMemory.Level
{
    public enum DeathCause
    {
        Fall,
        Virus
    }

    /// <summary>
    /// Chef d'orchestre du niveau : démarrage, checkpoints, mort et réapparition de Nova.
    /// </summary>
    public sealed class LevelController : MonoBehaviour
    {
        [Header("Progression")]
        [SerializeField] private LevelId levelId = LevelId.Level2;
        [Tooltip("Fragments obtenus dans les niveaux précédents (garantis si on lance ce niveau seul).")]
        [SerializeField, Range(0, GameManager.TotalFragments)] private int fragmentsBeforeLevel = 1;

        [Header("Références")]
        [SerializeField] private PlayerController player;
        [SerializeField] private PlayerVisualFx playerFx;
        [SerializeField] private CameraFollow2D cameraFollow;
        [SerializeField] private CameraShaker shaker;
        [SerializeField] private ScreenFader fader;
        [SerializeField] private HudController hud;
        [SerializeField] private ClueJournal journal;

        [Header("Checkpoints")]
        [SerializeField] private Checkpoint startCheckpoint;
        [SerializeField] private Checkpoint[] checkpoints = new Checkpoint[0];

        [Header("Messages")]
        [SerializeField] private string fallMessage = "Chute dans le vide : restauration...";
        [SerializeField] private string virusMessage = "Infection détectée : restauration...";
        [SerializeField] private string checkpointMessage = "Point de restauration synchronisé";

        private Checkpoint current;

        public bool IsRespawning { get; private set; }

        private void Awake()
        {
            GameManager gameManager = GameManager.GetOrCreate();
            gameManager.BeginLevel(levelId, fragmentsBeforeLevel);
            journal.Restore(gameManager.Clues);
        }

        private void Start()
        {
            current = FindCheckpoint(GameManager.Instance.CheckpointId) ?? startCheckpoint;
            foreach (Checkpoint checkpoint in checkpoints)
            {
                checkpoint.SetActivated(checkpoint == current);
            }

            player.TeleportTo(current.SpawnPosition);
            cameraFollow.SnapToTarget();
            fader.SetBlack(1f);
            StartCoroutine(fader.FadeTo(0f, 1.2f));
        }

        public void ActivateCheckpoint(Checkpoint checkpoint)
        {
            if (checkpoint == current)
            {
                return;
            }

            current.SetActivated(false);
            current = checkpoint;
            current.SetActivated(true);
            GameManager.Instance.SetCheckpoint(checkpoint.Id);
            hud.ShowToast(checkpointMessage);
        }

        public void KillPlayer(DeathCause cause)
        {
            if (!IsRespawning)
            {
                StartCoroutine(Respawn(cause));
            }
        }

        private IEnumerator Respawn(DeathCause cause)
        {
            IsRespawning = true;
            player.SetInputEnabled(false);
            shaker.Shake(cause == DeathCause.Virus ? 0.2f : 0.12f, 0.3f);
            hud.ShowToast(cause == DeathCause.Fall ? fallMessage : virusMessage);

            yield return playerFx.Vanish(cause);
            yield return fader.FadeTo(0.85f, 0.25f);
            player.TeleportTo(current.SpawnPosition);
            cameraFollow.SnapToTarget();
            yield return fader.FadeTo(0f, 0.35f);
            yield return playerFx.Appear();

            player.SetInputEnabled(true);
            IsRespawning = false;
        }

        private Checkpoint FindCheckpoint(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            foreach (Checkpoint checkpoint in checkpoints)
            {
                if (checkpoint.Id == id)
                {
                    return checkpoint;
                }
            }

            return null;
        }
    }
}
