using UnityEngine;

namespace TheLastMemory.Puzzles
{
    /// <summary>
    /// Dalle au-dessus du vide : se fissure au contact de Nova, tremble, disparaît puis se reforme.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class UnstableTile : MonoBehaviour, IGroundSupport
    {
        private enum State
        {
            Stable,
            Cracking,
            Gone,
            Reforming
        }

        [SerializeField] private UnstableTileSettings settings;
        [SerializeField] private PitMap pitMap;
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private Sprite stableSprite;
        [SerializeField] private Sprite crackedSprite;
        [SerializeField] private Color crackColor = new Color(1f, 0.75f, 0.85f, 1f);

        private State state = State.Stable;
        private float timer;
        private Vector3Int cell;
        private Vector3 visualBasePosition;

        private void Awake()
        {
            visualBasePosition = visual.transform.localPosition;
        }

        private void OnEnable()
        {
            cell = pitMap.WorldToCell(transform.position);
            pitMap.Register(this);
        }

        private void OnDisable()
        {
            pitMap.Unregister(this);
        }

        public bool Supports(Vector3Int target) => target == cell && (state == State.Stable || state == State.Cracking);

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryStartCracking(other);
        }

        // Nova peut rester sur une dalle reformée : elle se fissure dès qu'elle redevient stable.
        private void OnTriggerStay2D(Collider2D other)
        {
            TryStartCracking(other);
        }

        private void TryStartCracking(Collider2D other)
        {
            if (state != State.Stable || !PlayerDetection.IsPlayer(other))
            {
                return;
            }

            state = State.Cracking;
            timer = settings.CrackDuration;
            visual.sprite = crackedSprite;
            visual.color = crackColor;
        }

        private void Update()
        {
            if (state == State.Stable)
            {
                return;
            }

            timer -= Time.deltaTime;
            switch (state)
            {
                case State.Cracking:
                    // Le tremblement s'amplifie à l'approche de la chute.
                    float progress = 1f - timer / settings.CrackDuration;
                    Vector2 shake = Random.insideUnitCircle * (settings.ShakeAmplitude * progress);
                    visual.transform.localPosition = visualBasePosition + (Vector3)shake;
                    if (timer <= 0f)
                    {
                        state = State.Gone;
                        timer = settings.GoneDuration;
                        visual.enabled = false;
                        visual.transform.localPosition = visualBasePosition;
                    }

                    break;

                case State.Gone:
                    if (timer <= 0f)
                    {
                        state = State.Reforming;
                        timer = settings.ReformDuration;
                        visual.enabled = true;
                        visual.sprite = stableSprite;
                    }

                    break;

                case State.Reforming:
                    // Rematérialisation : clignotement de plus en plus opaque.
                    float alpha = (int)(timer * 20f) % 2 == 0 ? 0.35f : 0.8f;
                    visual.color = new Color(1f, 1f, 1f, alpha);
                    if (timer <= 0f)
                    {
                        state = State.Stable;
                        visual.color = Color.white;
                    }

                    break;
            }
        }
    }
}
