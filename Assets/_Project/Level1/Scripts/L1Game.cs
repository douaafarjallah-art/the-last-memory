using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// The brain of Level 1: story flow, shards, helpers used by everything else.
public class L1Game : MonoBehaviour
{
    public static L1Game I;

    public L1PlayerMovement player;
    public L1PlayerLight playerLight;
    public L1CameraFollow cam;
    public L1DialogueBox dialogue;
    public L1QuizUI quiz;
    public L1Hud hud;
    public L1Door coreDoor;

    public Sprite pixelSprite;       // small white square used by particles
    public Material unlitMaterial;

    public bool cutscene;
    public bool promptOpen;          // true while the core asks for the last letter
    public bool recorderUnlocked;
    public int shards;
    public string[] letters = new string[3] { "", "", "" };
    public string nextSceneName = "Level2_LostWorld";
    public bool skipIntro;

    public static bool Locked
    {
        get
        {
            if (I == null)
                return false;
            if (I.cutscene || I.promptOpen)
                return true;
            if (I.dialogue != null && (I.dialogue.IsOpen || I.dialogue.JustClosed))
                return true;
            if (I.quiz != null && (I.quiz.IsOpen || I.quiz.JustClosed))
                return true;
            return false;
        }
    }

    void Awake()
    {
        I = this;
        shards = 0;
        L1QuestionBank.Reset();
        L1Flicker.chaos = false;
    }

    void Start()
    {
        StartCoroutine(Intro());
    }

    // ------------------------------------------------------------ helpers
    public void Say(string[] lines, Action done)
    {
        if (dialogue != null)
            dialogue.Show(lines, done);
        else if (done != null)
            done();
    }

    public void Say(string line)
    {
        Say(new string[] { line }, null);
    }

    public IEnumerator SayWait(string[] lines)
    {
        bool finished = false;
        Say(lines, delegate { finished = true; });
        while (!finished)
            yield return null;
    }

    public void Burst(Vector3 position, Color color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("Spark");
            go.transform.position = position;
            go.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.6f, 1.6f);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = pixelSprite;
            sr.color = color;
            sr.sortingOrder = 900;
            if (unlitMaterial != null)
                sr.sharedMaterial = unlitMaterial;
            L1Particle p = go.AddComponent<L1Particle>();
            Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
            p.velocity = dir * UnityEngine.Random.Range(1.5f, 5f);
            p.life = UnityEngine.Random.Range(0.6f, 1.2f);
        }
    }

    // ------------------------------------------------------------ shards
    public void AddShard(int slot, string letter)
    {
        letters[slot] = letter;
        shards++;
        hud.SetLetter(slot, letter);
        hud.SetShards(shards);
        hud.Flash(new Color(0.5f, 0.95f, 1f, 0.55f), 0.6f);
        L1Audio.Play(L1Audio.I != null ? L1Audio.I.shard : null);
        if (cam != null)
            cam.Shake(0.35f, 0.08f);
        if (playerLight != null)
            playerLight.Grow(0.7f);

        if (shards >= 3)
            StartCoroutine(AllShardsRoutine());
    }

    IEnumerator AllShardsRoutine()
    {
        yield return new WaitForSeconds(0.4f);
        while (dialogue != null && dialogue.IsOpen)
            yield return null;
        string[] lines = new string[]
        {
            "SYSTÈME|ÉCLATS : 3/3. Séquence reconnue : N · O · V · ?",
            "ECHO|Il manque une lettre, Nova. Une seule. La grande porte du Noyau est ouverte.",
            "NOVA|Une dernière lettre... et je saurai qui je suis."
        };
        yield return SayWait(lines);
        hud.SetObjective("Objectif : rejoins le Noyau, au nord.");
        if (coreDoor != null)
            coreDoor.Open();
    }

    // ------------------------------------------------------------ intro cutscene
    IEnumerator Intro()
    {
        cutscene = true;
        hud.SetFade(1f);
        hud.SetObjective("");
        if (playerLight != null)
            playerLight.SetRadius(0.8f);

        if (skipIntro)
        {
            hud.SetFade(0f);
            if (playerLight != null)
                playerLight.SetRadius(playerLight.baseRadius);
            recorderUnlocked = true;
            cutscene = false;
            hud.SetObjective("Objectif : explore le laboratoire.");
            yield break;
        }

        yield return new WaitForSeconds(1.0f);
        if (L1Audio.I != null)
            L1Audio.Play(L1Audio.I.heartbeat, 0.9f);
        yield return new WaitForSeconds(1.2f);

        string[] boot = new string[]
        {
            "PROTOCOLE DE MAINTIEN EN VEILLE : INTERROMPU",
            "SUJET : ???",
            "BATTEMENTS : 41 ... 58 ... 73",
            "FISSURE DÉTECTÉE : CAISSON CRYO-01"
        };
        yield return hud.TypeBoot(boot, 0.03f, 0.5f);
        yield return new WaitForSeconds(0.8f);
        hud.ClearBoot();

        if (L1Audio.I != null)
            L1Audio.Play(L1Audio.I.whoosh, 0.8f);
        if (cam != null)
            cam.Shake(0.6f, 0.12f);
        bool faded = false;
        hud.Fade(0f, 2.5f, delegate { faded = true; });
        while (!faded)
            yield return null;

        if (playerLight != null)
            playerLight.GrowTo(playerLight.baseRadius, 3f);

        string[] talk = new string[]
        {
            "NOVA|...Froid. Tout est noir.",
            "SYSTÈME|Réveil du sujet détecté. Alimentation de secours : 4 %.",
            "ECHO|Bonjour. Je suis ECHO. Je veille sur ce laboratoire. Reste calme.",
            "NOVA|Où suis-je ? Je... ne me souviens de rien. Même pas de mon nom.",
            "ECHO|Normal. Ta mémoire est dispersée en trois éclats dans ce laboratoire. Retrouve-les, et tu sauras qui tu es.",
            "NOVA|Ce bracelet à mon poignet... il vibre.",
            "ECHO|Le Mnémo-Bracelet. Appuie sur R : il enregistre tes gestes pendant six secondes, puis une copie de toi les rejoue en boucle.",
            "SYSTÈME|[Z Q S D / Flèches] Se déplacer     [E] Interagir     [R] Enregistrer un écho"
        };
        yield return SayWait(talk);

        recorderUnlocked = true;
        cutscene = false;
        hud.SetObjective("Objectif : explore le laboratoire.");
    }

    public void SetObjective(string text)
    {
        hud.SetObjective(text);
    }

    // ------------------------------------------------------------ end of level
    public IEnumerator GoToNextLevel()
    {
        hud.SetFade(1f);
        hud.SetObjective("");
        yield return hud.TypeBoot(new string[] { "ERREUR 404 : MÉMOIRE INTROUVABLE", "Un autre monde s'ouvre..." }, 0.05f, 0.8f);
        yield return new WaitForSeconds(1.5f);
        PlayerPrefs.SetInt("fragments", 1);
        PlayerPrefs.Save();
        if (Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            hud.ClearBoot();
            hud.bootText.text = "FIN DU NIVEAU 1\n\n(Ajoute la scène " + nextSceneName + " dans File > Build Profiles pour passer au niveau 2.)";
        }
    }
}
