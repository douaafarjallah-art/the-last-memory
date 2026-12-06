using UnityEngine;
using UnityEngine.Rendering.Universal;

// A force field / laser fence controlled by plates.
//  Hold      : open only while plate A is pressed
//  BothLatch : opens for good once plates A and B are pressed at the same time
//  Pulse     : opens for a short time each time plate A becomes pressed
public class L1Gate : MonoBehaviour
{
    public enum Mode { Hold, BothLatch, Pulse }

    public Mode mode = Mode.Hold;
    public L1Plate plateA;
    public L1Plate plateB;
    public Collider2D[] blockers;
    public SpriteRenderer[] visuals;
    public Light2D[] lights;
    public float pulseTime = 1.4f;
    public Transform resetPoint;
    public string[] stuckLines;
    public float stuckDelay = 2.5f;

    public bool IsOpen { get; private set; }

    private bool latched;
    private bool wasPressed;
    private float pulseTimer;
    private float stuckTimer;
    private bool stuckShown;
    private float alpha = 1f;
    private float[] baseLight;

    void Start()
    {
        baseLight = new float[lights.Length];
        for (int i = 0; i < lights.Length; i++)
            baseLight[i] = lights[i].intensity;
    }

    void Update()
    {
        bool wasOpen = IsOpen;

        if (mode == Mode.Hold)
        {
            IsOpen = plateA.Pressed;
        }
        else if (mode == Mode.BothLatch)
        {
            if (!latched && plateA.Pressed && plateB.Pressed)
                latched = true;
            IsOpen = latched;

            bool onlyOne = plateA.Pressed != plateB.Pressed;
            if (!latched && !stuckShown && onlyOne)
            {
                stuckTimer += Time.deltaTime;
                if (stuckTimer > stuckDelay && stuckLines != null && stuckLines.Length > 0 && !L1Game.Locked)
                {
                    stuckShown = true;
                    L1Game.I.Say(stuckLines, null);
                }
            }
            else if (!onlyOne)
            {
                stuckTimer = 0f;
            }
        }
        else
        {
            if (plateA.Pressed && !wasPressed)
                pulseTimer = pulseTime;
            wasPressed = plateA.Pressed;
            if (pulseTimer > 0f)
                pulseTimer -= Time.deltaTime;
            IsOpen = pulseTimer > 0f;
        }

        if (IsOpen != wasOpen)
        {
            for (int i = 0; i < blockers.Length; i++)
                blockers[i].enabled = !IsOpen;
            if (L1Audio.I != null)
                L1Audio.Play(IsOpen ? L1Audio.I.gateOpen : L1Audio.I.gateClose, 0.8f);
            if (!IsOpen && mode == Mode.Pulse)
                CheckTrap();
        }

        float target = IsOpen ? 0.12f : 1f;
        alpha = Mathf.MoveTowards(alpha, target, Time.deltaTime * 6f);
        float flick = IsOpen ? (Random.value < 0.5f ? 0.5f : 1.2f) : 1f;
        for (int i = 0; i < visuals.Length; i++)
            visuals[i].color = new Color(1f, 1f, 1f, alpha * (IsOpen ? flick : 1f));
        for (int i = 0; i < lights.Length; i++)
            lights[i].intensity = baseLight[i] * (IsOpen ? 0.1f : 1f);
    }

    // If the lasers come back while Nova is standing in them, send her back.
    void CheckTrap()
    {
        L1Game g = L1Game.I;
        if (g == null || resetPoint == null)
            return;
        Vector3 feet = g.player.transform.position + new Vector3(0f, -0.55f, 0f);
        for (int i = 0; i < blockers.Length; i++)
        {
            Bounds b = blockers[i].bounds;
            b.Expand(new Vector3(0.1f, 0.5f, 10f));
            if (b.Contains(feet))
            {
                g.player.transform.position = resetPoint.position;
                g.hud.Flash(new Color(1f, 0.2f, 0.3f, 0.6f), 0.5f);
                g.cam.Shake(0.3f, 0.1f);
                if (L1Audio.I != null)
                    L1Audio.Play(L1Audio.I.wrong);
                return;
            }
        }
    }
}
