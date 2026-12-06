using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

// The Memory Core. With 3 shards, Nova must type the missing letter of her own name.
public class L1CoreSocket : L1Interactable
{
    public Transform crystal;
    public GameObject letterPanel;
    public TMP_Text letterWord;
    public TMP_Text letterInfo;

    private bool asking;
    private bool done;
    private float openTime;
    private int wrongs;

    public override string Prompt { get { return "Interroger le Noyau"; } }
    public override bool CanInteract { get { return !done; } }

    public override void Interact()
    {
        L1Game g = L1Game.I;
        if (g.shards < 3)
        {
            g.Say("SYSTÈME|NOYAU INERTE. Éclats insuffisants : " + g.shards + "/3.");
            return;
        }

        g.Say(new string[]
        {
            "ECHO|Voici le Noyau. Le mot de passe est presque complet : N · O · V · ?",
            "ECHO|La dernière lettre, c'est à toi de la donner, Nova. Tape-la au clavier."
        }, OpenPrompt);
    }

    void OpenPrompt()
    {
        asking = true;
        wrongs = 0;
        L1Game.I.promptOpen = true;
        openTime = Time.time;
        letterPanel.SetActive(true);
        letterWord.text = "N     O     V     _";
        letterInfo.text = "Tape la lettre manquante      (Échap : annuler)";
        if (Keyboard.current != null)
            Keyboard.current.onTextInput += OnChar;
    }

    void ClosePrompt()
    {
        asking = false;
        L1Game.I.promptOpen = false;
        letterPanel.SetActive(false);
        if (Keyboard.current != null)
            Keyboard.current.onTextInput -= OnChar;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (Keyboard.current != null)
            Keyboard.current.onTextInput -= OnChar;
    }

    void Update()
    {
        if (asking && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            ClosePrompt();
    }

    void OnChar(char c)
    {
        if (!asking || done || Time.time - openTime < 0.3f || !char.IsLetter(c))
            return;

        if (char.ToUpper(c) == 'A')
        {
            done = true;
            ClosePrompt();
            StartCoroutine(Finale());
        }
        else
        {
            wrongs++;
            L1Audio.Play(L1Audio.I != null ? L1Audio.I.wrong : null);
            L1Game.I.cam.Shake(0.2f, 0.05f);
            string msg = "<color=#FF6677>« " + char.ToUpper(c) + " » ne correspond à rien...</color>";
            if (wrongs >= 3)
                msg += "\n<color=#66E6FF>ECHO : Réfléchis. N, O, V... Quel est ton prénom ?</color>";
            letterInfo.text = msg;
        }
    }

    IEnumerator Finale()
    {
        L1Game g = L1Game.I;
        g.cutscene = true;
        g.hud.SetObjective("");
        g.hud.SetLetter(3, "A");
        if (L1Audio.I != null)
            L1Audio.Play(L1Audio.I.correct);
        g.hud.Flash(new Color(0.85f, 0.75f, 1f, 1f), 1.4f);
        g.cam.Shake(1.2f, 0.1f);
        g.Burst(crystal.position, new Color(0.8f, 0.6f, 1f, 1f), 50);
        yield return new WaitForSeconds(1.4f);

        yield return g.SayWait(new string[]
        {
            "SYSTÈME|MOT DE PASSE ACCEPTÉ :  N · O · V · A",
            "SOUVENIR|...Nova ? Tu m'entends ? Nova...",
            "NOVA|Nova. C'est mon nom. C'est... moi.",
            "SYSTÈME|FRAGMENT DE MÉMOIRE 1/3 RESTAURÉ."
        });

        // the world starts to fall apart
        L1Flicker.chaos = true;
        if (L1Audio.I != null)
            L1Audio.Play(L1Audio.I.rumble, 1f);
        g.cam.Shake(9f, 0.2f);
        g.hud.GlitchBurst(9f, 1f);

        float t = 0f;
        bool said = false;
        while (t < 8f)
        {
            t += Time.deltaTime;
            int pct = Mathf.Max(0, 100 - (int)(t / 8f * 100f));
            g.hud.stabilityText.text = "STABILITÉ DU MONDE : " + pct + " %";
            if (!said && t > 1.5f)
            {
                said = true;
                StartCoroutine(g.SayWait(new string[]
                {
                    "ECHO|Nova... ce monde se défait. Il ne tiendra pas.",
                    "NOVA|Que se passe-t-il ?!",
                    "ECHO|Les autres éclats sont ailleurs. Accroche-toi."
                }));
            }
            yield return null;
        }
        while (g.dialogue.IsOpen)
            yield return null;

        g.hud.stabilityText.text = "";
        g.hud.SetFade(1f);
        g.hud.Flash(Color.white, 1.2f);
        yield return new WaitForSeconds(0.6f);
        yield return g.GoToNextLevel();
    }
}
