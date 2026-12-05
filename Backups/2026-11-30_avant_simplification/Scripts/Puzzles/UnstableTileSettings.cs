using UnityEngine;

namespace TheLastMemory.Puzzles
{
    /// <summary>Réglages partagés des dalles instables.</summary>
    [CreateAssetMenu(fileName = "UnstableTileSettings", menuName = "The Last Memory/Puzzles/Unstable Tile Settings")]
    public sealed class UnstableTileSettings : ScriptableObject
    {
        [Tooltip("Temps entre le premier pas et la disparition.")]
        [SerializeField, Min(0.1f)] private float crackDuration = 0.9f;
        [Tooltip("Temps passé disparue avant de se reformer.")]
        [SerializeField, Min(0.1f)] private float goneDuration = 2.4f;
        [SerializeField, Min(0.05f)] private float reformDuration = 0.5f;
        [SerializeField, Min(0f)] private float shakeAmplitude = 0.05f;

        public float CrackDuration => crackDuration;
        public float GoneDuration => goneDuration;
        public float ReformDuration => reformDuration;
        public float ShakeAmplitude => shakeAmplitude;
    }
}
