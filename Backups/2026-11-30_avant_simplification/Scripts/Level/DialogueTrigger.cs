using System.Collections;
using TheLastMemory.Dialogue;
using UnityEngine;

namespace TheLastMemory.Level
{
    /// <summary>Lance un dialogue au démarrage du niveau ou quand Nova entre dans la zone.</summary>
    public sealed class DialogueTrigger : MonoBehaviour
    {
        [SerializeField] private DialogueData dialogue;
        [SerializeField] private DialogueController controller;
        [SerializeField] private bool playOnStart;
        [SerializeField, Min(0f)] private float startDelay = 1.2f;

        private bool played;

        private IEnumerator Start()
        {
            if (!playOnStart)
            {
                yield break;
            }

            yield return new WaitForSeconds(startDelay);
            Play();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!playOnStart && PlayerDetection.IsPlayer(other))
            {
                Play();
            }
        }

        private void Play()
        {
            if (played)
            {
                return;
            }

            played = true;
            controller.Play(dialogue);
        }
    }
}
