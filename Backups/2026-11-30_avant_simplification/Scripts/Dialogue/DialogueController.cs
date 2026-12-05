using System;
using System.Collections.Generic;
using TheLastMemory.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastMemory.Dialogue
{
    /// <summary>
    /// Affiche les dialogues dans la DialogueBox avec un effet machine à écrire.
    /// E (Interact) termine la ligne en cours puis passe à la suivante. Les contrôles de Nova sont
    /// verrouillés et le temps figé pendant la lecture. Les demandes successives sont mises en file d'attente.
    /// </summary>
    public sealed class DialogueController : MonoBehaviour
    {
        private struct Request
        {
            public DialogueData Data;
            public Action OnComplete;
        }

        [SerializeField] private InputActionReference advanceAction;
        [SerializeField] private CanvasGroup panel;
        [SerializeField] private TMP_Text speakerLabel;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private GameObject continueHint;
        [SerializeField] private PlayerController player;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField, Min(1f)] private float charactersPerSecond = 48f;

        [Header("Couleurs des interlocuteurs")]
        [SerializeField] private Color systemColor = new Color(0.35f, 0.95f, 1f);
        [SerializeField] private Color novaColor = new Color(1f, 1f, 1f);
        [SerializeField] private Color memoryColor = new Color(0.75f, 0.85f, 1f);
        [SerializeField] private Color logColor = new Color(0.8f, 0.7f, 1f);

        private readonly Queue<Request> pending = new Queue<Request>();
        private Request current;
        private int lineIndex;
        private float visibleCharacters;
        private int lineLength;
        private int openedFrame;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            SetPanelVisible(false);
        }

        private void OnDestroy()
        {
            if (IsOpen)
            {
                Time.timeScale = 1f;
            }
        }

        private void OnEnable()
        {
            if (advanceAction != null)
            {
                advanceAction.action.Enable();
            }
        }

        public void Play(DialogueData data, Action onComplete = null)
        {
            if (data == null || data.Lines.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }

            var request = new Request { Data = data, OnComplete = onComplete };
            if (IsOpen)
            {
                pending.Enqueue(request);
                return;
            }

            Open(request);
        }

        private void Open(Request request)
        {
            current = request;
            lineIndex = 0;
            if (!IsOpen)
            {
                IsOpen = true;
                // Le monde se fige pendant la lecture : aucun virus ne peut surprendre Nova.
                Time.timeScale = 0f;
                player.SetInputEnabled(false);
                interactor.Blocked = true;
                SetPanelVisible(true);
            }

            // L'appui qui a ouvert le dialogue ne doit pas sauter la première ligne.
            openedFrame = Time.frameCount;
            ShowLine();
        }

        private void Update()
        {
            if (!IsOpen)
            {
                return;
            }

            if (visibleCharacters < lineLength)
            {
                visibleCharacters = Mathf.Min(lineLength, visibleCharacters + charactersPerSecond * Time.unscaledDeltaTime);
                bodyText.maxVisibleCharacters = (int)visibleCharacters;
                continueHint.SetActive(visibleCharacters >= lineLength);
            }

            if (Time.frameCount == openedFrame || advanceAction == null || !advanceAction.action.WasPressedThisFrame())
            {
                return;
            }

            if (visibleCharacters < lineLength)
            {
                visibleCharacters = lineLength;
                bodyText.maxVisibleCharacters = lineLength;
                continueHint.SetActive(true);
                return;
            }

            lineIndex++;
            if (lineIndex < current.Data.Lines.Count)
            {
                ShowLine();
            }
            else
            {
                FinishCurrent();
            }
        }

        private void ShowLine()
        {
            DialogueLine line = current.Data.Lines[lineIndex];
            speakerLabel.text = GetSpeakerName(line.speaker);
            speakerLabel.color = GetSpeakerColor(line.speaker);
            bodyText.text = line.text;
            lineLength = line.text.Length;
            visibleCharacters = 0f;
            bodyText.maxVisibleCharacters = 0;
            continueHint.SetActive(false);
        }

        private void FinishCurrent()
        {
            Action callback = current.OnComplete;
            if (pending.Count > 0)
            {
                Open(pending.Dequeue());
            }
            else
            {
                IsOpen = false;
                Time.timeScale = 1f;
                SetPanelVisible(false);
                player.SetInputEnabled(true);
                interactor.Blocked = false;
            }

            callback?.Invoke();
        }

        private void SetPanelVisible(bool visible)
        {
            panel.alpha = visible ? 1f : 0f;
            panel.blocksRaycasts = visible;
        }

        private static string GetSpeakerName(Speaker speaker)
        {
            switch (speaker)
            {
                case Speaker.Nova: return "NOVA";
                case Speaker.Memory: return "SOUVENIR";
                case Speaker.Log: return "FICHIER";
                default: return "SYSTÈME";
            }
        }

        private Color GetSpeakerColor(Speaker speaker)
        {
            switch (speaker)
            {
                case Speaker.Nova: return novaColor;
                case Speaker.Memory: return memoryColor;
                case Speaker.Log: return logColor;
                default: return systemColor;
            }
        }
    }
}
