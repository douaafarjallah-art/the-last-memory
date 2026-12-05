using TheLastMemory.Player;
using UnityEngine;

namespace TheLastMemory.Characters
{
    /// <summary>
    /// Anime Nova par échange de sprites (repos, marche 4 directions, interaction) à partir du PlayerController.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CharacterSpriteAnimator : MonoBehaviour
    {
        [SerializeField] private CharacterSpriteSet spriteSet;
        [SerializeField] private PlayerController controller;

        private SpriteRenderer spriteRenderer;
        private float walkTimer;
        private float idleTimer;
        private float interactEndTime = float.MinValue;

        public bool IsPlayingInteract => Time.time < interactEndTime;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        /// <summary>Joue la pose « Interact » pendant la durée définie dans le CharacterSpriteSet.</summary>
        public void PlayInteract()
        {
            if (spriteSet != null)
            {
                interactEndTime = Time.time + spriteSet.InteractDuration;
            }
        }

        private void Update()
        {
            if (spriteSet == null || controller == null)
            {
                return;
            }

            Facing facing = controller.Facing;
            spriteRenderer.flipX = facing == Facing.Left;

            if (IsPlayingInteract && spriteSet.Interact != null)
            {
                spriteRenderer.sprite = spriteSet.Interact;
                return;
            }

            if (controller.IsMoving)
            {
                idleTimer = 0f;
                walkTimer += Time.deltaTime;
                Sprite[] frames = spriteSet.GetWalkFrames(facing);
                if (frames.Length > 0)
                {
                    int frame = (int)(walkTimer / spriteSet.WalkFrameDuration) % frames.Length;
                    spriteRenderer.sprite = frames[frame];
                }

                return;
            }

            walkTimer = 0f;
            idleTimer += Time.deltaTime;
            spriteRenderer.sprite = ShouldFidget(facing) ? spriteSet.IdleFidget : spriteSet.GetIdle(facing);
        }

        // Petite variation de pose quand Nova attend face caméra, pour qu'elle ne paraisse pas figée.
        private bool ShouldFidget(Facing facing)
        {
            if (facing != Facing.Down || spriteSet.IdleFidget == null || idleTimer < spriteSet.FidgetDelay)
            {
                return false;
            }

            return (idleTimer - spriteSet.FidgetDelay) % spriteSet.FidgetPeriod < spriteSet.FidgetDuration;
        }
    }
}
