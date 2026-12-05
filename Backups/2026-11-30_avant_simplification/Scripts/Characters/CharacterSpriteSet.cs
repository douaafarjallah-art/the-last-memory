using UnityEngine;

namespace TheLastMemory.Characters
{
    /// <summary>
    /// Données d'animation d'un personnage par échange de sprites.
    /// Les sprites de profil regardent vers la droite ; la gauche est obtenue par flipX.
    /// </summary>
    [CreateAssetMenu(fileName = "CharacterSpriteSet", menuName = "The Last Memory/Characters/Character Sprite Set")]
    public sealed class CharacterSpriteSet : ScriptableObject
    {
        [Header("Repos")]
        [SerializeField] private Sprite idleDown;
        [SerializeField] private Sprite idleUp;
        [SerializeField] private Sprite idleSide;
        [Tooltip("Pose de trois-quarts jouée de temps en temps quand le personnage attend face caméra.")]
        [SerializeField] private Sprite idleFidget;

        [Header("Marche")]
        [SerializeField] private Sprite[] walkDown = new Sprite[0];
        [SerializeField] private Sprite[] walkUp = new Sprite[0];
        [SerializeField] private Sprite[] walkSide = new Sprite[0];
        [SerializeField, Min(0.02f)] private float walkFrameDuration = 0.12f;

        [Header("Interaction")]
        [SerializeField] private Sprite interact;
        [SerializeField] private Sprite interactionPanel;
        [SerializeField, Min(0.05f)] private float interactDuration = 0.35f;

        [Header("Attente")]
        [SerializeField, Min(0f)] private float fidgetDelay = 4f;
        [SerializeField, Min(0.1f)] private float fidgetPeriod = 3f;
        [SerializeField, Min(0.05f)] private float fidgetDuration = 0.6f;

        public float WalkFrameDuration => walkFrameDuration;
        public Sprite Interact => interact;
        public Sprite InteractionPanel => interactionPanel;
        public float InteractDuration => interactDuration;
        public Sprite IdleFidget => idleFidget;
        public float FidgetDelay => fidgetDelay;
        public float FidgetPeriod => fidgetPeriod;
        public float FidgetDuration => fidgetDuration;

        public Sprite GetIdle(Facing facing)
        {
            switch (facing)
            {
                case Facing.Up: return idleUp;
                case Facing.Left:
                case Facing.Right: return idleSide;
                default: return idleDown;
            }
        }

        public Sprite[] GetWalkFrames(Facing facing)
        {
            switch (facing)
            {
                case Facing.Up: return walkUp;
                case Facing.Left:
                case Facing.Right: return walkSide;
                default: return walkDown;
            }
        }

#if UNITY_EDITOR
        /// <summary>Remplissage par l'outil de construction du niveau (éditeur uniquement).</summary>
        public void EditorAssign(Sprite down, Sprite up, Sprite side, Sprite fidget, Sprite[] framesDown,
            Sprite[] framesUp, Sprite[] framesSide, Sprite interactSprite, Sprite panel)
        {
            idleDown = down;
            idleUp = up;
            idleSide = side;
            idleFidget = fidget;
            walkDown = framesDown;
            walkUp = framesUp;
            walkSide = framesSide;
            interact = interactSprite;
            interactionPanel = panel;
        }
#endif
    }
}
