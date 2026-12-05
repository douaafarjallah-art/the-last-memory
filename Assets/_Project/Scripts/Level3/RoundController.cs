using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace TheLastMemory
{
    // Où en est le round actuel ?
    public enum RoundState
    {
        Waiting,     // le joueur cherche (documents, terminal ECHO)
        Answering,   // le panneau du générateur est ouvert
        Feedback,    // ECHO réagit à la réponse (dialogue ouvert)
        Finished     // tous les générateurs sont activés
    }

    // Gère les rounds dans l'ordre : un round = un générateur.
    // Bonne réponse : le générateur s'active. Mauvaise réponse : surcharge, ECHO réagit, on réessaie.
    // Marche avec 1, 2 ou 3 rounds (les générateurs en trop sont cachés).
    public class RoundController : MonoBehaviour
    {
        [Header("Données : un PuzzleRoundData par round, dans l'ordre")]
        [SerializeField] private PuzzleRoundData[] rounds;

        [Header("Générateurs (même ordre que les rounds)")]
        [SerializeField] private Transform[] generators;
        [SerializeField] private SpriteRenderer[] generatorVisuals;
        [SerializeField] private Light2D[] generatorLights;
        [SerializeField] private float useDistance = 1.5f;   // distance pour utiliser un générateur

        [Header("Documents : 3 par générateur (0-2 = GEN-1, 3-5 = GEN-2, 6-8 = GEN-3)")]
        [SerializeField] private MemoryFile[] documents;
        [SerializeField] private TMP_Text[] documentLabels;

        [Header("Liens")]
        [SerializeField] private AnswerPanel answerPanel;
        [SerializeField] private DialogueBox dialogueBox;
        [SerializeField] private GameHUD hud;
        [SerializeField] private PlayerMovement player;
        [SerializeField] private CameraFollow cameraFollow;

        [Header("Couleurs des générateurs")]
        [SerializeField] private Color lockedColor = new Color(0.4f, 0.4f, 0.5f, 1f);     // pas encore son tour
        [SerializeField] private Color waitingColor = new Color(1f, 0.75f, 0.3f, 1f);     // à résoudre
        [SerializeField] private Color overloadColor = new Color(1f, 0.2f, 0.25f, 1f);    // surcharge (erreur)
        [SerializeField] private Color activeColor = new Color(0.4f, 1f, 1f, 1f);         // activé

        public event Action AllRoundsDone;   // prévient le Level3Manager

        private int current = 0;
        private RoundState state = RoundState.Waiting;
        private bool lastAnswerRight = false;
        private bool promptShown = false;

        // Le round en cours (null quand tout est fini)
        public PuzzleRoundData CurrentRound
        {
            get
            {
                if (current < rounds.Length)
                    return rounds[current];
                return null;
            }
        }

        void Start()
        {
            answerPanel.Answered += OnAnswered;

            // On prépare chaque générateur et on remplit ses documents avec les données du round
            for (int g = 0; g < generators.Length; g++)
            {
                bool used = g < rounds.Length;
                generators[g].gameObject.SetActive(used);
                SetGeneratorColor(g, lockedColor);

                for (int d = 0; d < 3; d++)
                {
                    int slot = g * 3 + d;
                    if (slot >= documents.Length)
                        continue;

                    bool hasDocument = used && d < rounds[g].documents.Length;
                    documents[slot].gameObject.SetActive(hasDocument);
                    if (hasDocument)
                        FillDocument(slot, rounds[g].generatorName, rounds[g].documents[d]);
                }
            }

            // Petit délai : le HUD doit d'abord se préparer (son Start cache le titre)
            Invoke("StartRound", 0.5f);
        }

        void FillDocument(int slot, string generatorName, RoundDocument document)
        {
            // La boîte de dialogue attend "NOM : texte" : le nom est le titre du document
            string[] lines = new string[document.lines.Length];
            for (int i = 0; i < lines.Length; i++)
                lines[i] = document.title + " : " + document.lines[i];

            documents[slot].lines = lines;
            documentLabels[slot].text = generatorName + "\n" + document.title;
        }

        void StartRound()
        {
            PuzzleRoundData round = rounds[current];
            state = RoundState.Waiting;
            SetGeneratorColor(current, waitingColor);
            hud.ShowZone(round.generatorName, "Générateur " + (current + 1) + " / " + rounds.Length,
                "Lis les preuves, interroge ECHO, puis valide au " + round.generatorName);
        }

        void Update()
        {
            if (state == RoundState.Waiting)
            {
                // Nova est-elle près du générateur actuel ?
                bool near = Vector2.Distance(player.transform.position, generators[current].position) < useDistance;
                if (near && promptShown == false)
                {
                    hud.ShowPrompt("Valider " + rounds[current].generatorName);
                    promptShown = true;
                }
                else if (near == false && promptShown)
                {
                    hud.HidePrompt();
                    promptShown = false;
                }

                if (near && player.canMove && dialogueBox.JustClosed() == false
                    && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    hud.HidePrompt();
                    promptShown = false;
                    state = RoundState.Answering;
                    PuzzleRoundData round = rounds[current];
                    answerPanel.Open(round.generatorName, round.question, round.choices);
                }
            }
            else if (state == RoundState.Feedback)
            {
                // Surcharge : le générateur clignote en rouge pendant la réaction d'ECHO
                if (lastAnswerRight == false)
                {
                    bool flash = Mathf.Repeat(Time.unscaledTime, 0.3f) < 0.15f;
                    if (flash)
                        SetGeneratorColor(current, overloadColor);
                    else
                        SetGeneratorColor(current, Color.black);
                }

                // On attend la fin du dialogue d'ECHO
                if (dialogueBox.isOpen == false && dialogueBox.JustClosed() == false)
                {
                    if (lastAnswerRight)
                    {
                        current = current + 1;
                        if (current < rounds.Length)
                        {
                            StartRound();
                        }
                        else
                        {
                            state = RoundState.Finished;
                            if (AllRoundsDone != null)
                                AllRoundsDone();
                        }
                    }
                    else
                    {
                        // Le puzzle se réinitialise : le joueur peut réessayer
                        SetGeneratorColor(current, waitingColor);
                        state = RoundState.Waiting;
                    }
                }
            }
        }

        // Appelée par le panneau du générateur
        void OnAnswered(int choice)
        {
            if (choice < 0)
            {
                state = RoundState.Waiting;   // annulé avec Échap
                return;
            }

            PuzzleRoundData round = rounds[current];
            lastAnswerRight = choice == round.correctChoice;

            if (lastAnswerRight)
            {
                SetGeneratorColor(current, activeColor);
                hud.AddClue();
                hud.ShowMessage(round.generatorName + " activé");
                Say(round.linesIfRight);
            }
            else
            {
                SetGeneratorColor(current, overloadColor);
                cameraFollow.Shake();
                hud.ShowMessage("SURCHARGE : " + round.generatorName + " réinitialisé");
                Say(round.linesIfWrong);
            }

            state = RoundState.Feedback;
        }

        void Say(string[] lines)
        {
            if (lines != null && lines.Length > 0)
                dialogueBox.Show(lines);
        }

        void SetGeneratorColor(int index, Color color)
        {
            generatorVisuals[index].color = color;
            generatorLights[index].color = color;
        }
    }
}
