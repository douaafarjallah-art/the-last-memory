using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

// The Mnémo-Bracelet: press R to record up to 6 seconds, then your echo replays it.
public class L1Recorder : MonoBehaviour
{
    public float maxTime = 6f;
    public float interval = 0.04f;
    public float holdAtEnd = 2.5f;

    public SpriteRenderer novaRenderer;
    public CapsuleCollider2D novaCollider;
    public Material unlit;
    public GameObject recordRing;

    private bool recording;
    private float timer;
    private float sample;
    private List<Vector3> pos = new List<Vector3>();
    private List<Sprite> spr = new List<Sprite>();
    private List<bool> flip = new List<bool>();
    private GameObject echo;
    private bool firstEcho = true;

    void Update()
    {
        L1Game g = L1Game.I;
        Keyboard k = Keyboard.current;
        if (g == null || k == null)
            return;

        g.hud.SetRecordVisible(g.recorderUnlocked);
        if (!g.recorderUnlocked)
            return;

        if (recording)
        {
            g.hud.SetRecord(true, timer, maxTime);
            if (recordRing != null)
            {
                recordRing.SetActive(true);
                recordRing.transform.Rotate(0f, 0f, -90f * Time.deltaTime);
            }
            if (L1Game.Locked)
                return;

            timer += Time.deltaTime;
            sample += Time.deltaTime;
            while (sample >= interval)
            {
                sample -= interval;
                AddSample();
            }
            if (k.rKey.wasPressedThisFrame || timer >= maxTime)
                StopRecording();
        }
        else
        {
            g.hud.SetRecord(false, 0f, maxTime);
            if (recordRing != null)
                recordRing.SetActive(false);
            if (!L1Game.Locked && k.rKey.wasPressedThisFrame)
                StartRecording();
        }
    }

    void AddSample()
    {
        pos.Add(transform.position);
        spr.Add(novaRenderer.sprite);
        flip.Add(novaRenderer.flipX);
    }

    void StartRecording()
    {
        if (echo != null)
            Destroy(echo);
        pos.Clear();
        spr.Clear();
        flip.Clear();
        recording = true;
        timer = 0f;
        sample = 0f;
        AddSample();
        L1Audio.Play(L1Audio.I != null ? L1Audio.I.recStart : null);
    }

    void StopRecording()
    {
        recording = false;
        if (recordRing != null)
            recordRing.SetActive(false);
        L1Audio.Play(L1Audio.I != null ? L1Audio.I.recStop : null);
        if (pos.Count < 5)
            return;
        SpawnEcho();

        if (firstEcho)
        {
            firstEcho = false;
            L1Game.I.Say(new string[]
            {
                "NOVA|Une copie de moi... qui répète mes gestes en boucle.",
                "ECHO|Elle peut appuyer sur les plaques à ta place. Appuie sur R pour en enregistrer une nouvelle."
            }, null);
        }
    }

    void SpawnEcho()
    {
        echo = new GameObject("Echo");
        SpriteRenderer sr = echo.AddComponent<SpriteRenderer>();
        sr.sprite = spr[0];
        sr.color = new Color(0.45f, 0.92f, 1f, 0.6f);
        sr.sortingOrder = 0;
        if (unlit != null)
            sr.sharedMaterial = unlit;

        Rigidbody2D rb = echo.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        CircleCollider2D col = echo.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.25f;
        col.offset = novaCollider.offset;

        L1YSort ys = echo.AddComponent<L1YSort>();
        ys.footOffsetY = -0.55f;

        GameObject lightObj = new GameObject("EchoGlow");
        lightObj.transform.SetParent(echo.transform, false);
        Light2D l = lightObj.AddComponent<Light2D>();
        l.color = new Color(0.4f, 0.9f, 1f);
        l.intensity = 0.9f;
        l.pointLightOuterRadius = 2.6f;

        L1Echo e = echo.AddComponent<L1Echo>();
        e.Init(pos.ToArray(), spr.ToArray(), flip.ToArray(), interval, holdAtEnd, unlit);
        if (L1Game.I.pixelSprite != null)
            L1Game.I.Burst(pos[0], new Color(0.4f, 0.9f, 1f, 1f), 12);
    }
}
