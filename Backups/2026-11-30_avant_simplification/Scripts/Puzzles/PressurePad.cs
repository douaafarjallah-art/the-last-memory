using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TheLastMemory.Puzzles
{
    /// <summary>HoloPad : actif tant qu'un bloc immobile est posé dessus (Nova seule ne suffit pas).</summary>
    public sealed class PressurePad : ActivationSignal
    {
        [SerializeField] private LayerMask blockMask = 1 << PhysicsLayers.Pushable;
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private Light2D glow;
        [SerializeField] private Color idleColor = new Color(0.55f, 0.6f, 1f, 0.85f);
        [SerializeField] private Color activeColor = new Color(0.45f, 1f, 1f, 1f);
        [SerializeField, Min(0f)] private float activeLightIntensity = 1.1f;

        private readonly List<Collider2D> hits = new List<Collider2D>(2);
        private ContactFilter2D filter;

        private void Awake()
        {
            filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(blockMask);
            OnSignalChanged(false);
        }

        private void FixedUpdate()
        {
            bool occupied = false;
            int count = Physics2D.OverlapBox(transform.position, new Vector2(0.4f, 0.4f), 0f, filter, hits);
            for (int i = 0; i < count && !occupied; i++)
            {
                occupied = hits[i].TryGetComponent(out PushBlock block) && !block.IsMoving;
            }

            SetSignal(occupied);
        }

        protected override void OnSignalChanged(bool active)
        {
            visual.color = active ? activeColor : idleColor;
            if (glow != null)
            {
                glow.intensity = active ? activeLightIntensity : 0f;
            }
        }
    }
}
