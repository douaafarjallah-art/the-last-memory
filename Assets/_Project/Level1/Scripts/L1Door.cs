using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// The big door to the Core Hall. Locked until the 3 shards are found.
public class L1Door : L1Interactable
{
    public Transform left;
    public Transform right;
    public Collider2D blocker;
    public Light2D[] lights;
    public bool isOpen;

    public override string Prompt { get { return "Examiner la porte"; } }
    public override bool CanInteract { get { return !isOpen; } }

    public override void Interact()
    {
        int n = L1Game.I.shards;
        L1Game.I.Say(new string[]
        {
            "SYSTÈME|ACCÈS REFUSÉ : porte du Noyau verrouillée.",
            "SYSTÈME|Éclats de mémoire requis : " + n + "/3."
        }, null);
    }

    public void Open()
    {
        if (!isOpen)
            StartCoroutine(OpenRoutine());
    }

    IEnumerator OpenRoutine()
    {
        isOpen = true;
        blocker.enabled = false;
        if (L1Audio.I != null)
            L1Audio.Play(L1Audio.I.door);
        L1Game.I.cam.Shake(0.8f, 0.05f);
        for (int i = 0; i < lights.Length; i++)
            lights[i].color = new Color(0.3f, 1f, 0.6f);

        Vector3 l0 = left.position;
        Vector3 r0 = right.position;
        SpriteRenderer lr = left.GetComponent<SpriteRenderer>();
        SpriteRenderer rr = right.GetComponent<SpriteRenderer>();
        float t = 0f;
        while (t < 1.6f)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / 1.6f);
            left.position = l0 + Vector3.left * 1.1f * k;
            right.position = r0 + Vector3.right * 1.1f * k;
            lr.color = new Color(1f, 1f, 1f, 1f - k);
            rr.color = new Color(1f, 1f, 1f, 1f - k);
            yield return null;
        }
        left.gameObject.SetActive(false);
        right.gameObject.SetActive(false);
    }
}
