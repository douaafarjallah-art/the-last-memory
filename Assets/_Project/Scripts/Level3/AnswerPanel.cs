using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastMemory
{
    // Le panneau à choix multiple d'un générateur.
    // Open() affiche la question et les choix. Le joueur clique sur un bouton (ou touche 1 à 4).
    // Le panneau envoie l'événement Answered avec le numéro du choix (-1 = annulé avec Échap).
    public class AnswerPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panel;           // le panneau (caché au départ)
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text questionText;
        [SerializeField] private Button[] buttons;           // 4 boutons
        [SerializeField] private TMP_Text[] buttonLabels;    // texte de chaque bouton
        [SerializeField] private PlayerMovement player;

        public event Action<int> Answered;

        private int choiceCount = 0;
        private int openFrame = -1;

        void Start()
        {
            panel.SetActive(false);
        }

        public void Open(string title, string question, string[] choices)
        {
            titleText.text = title;
            questionText.text = question;
            choiceCount = Mathf.Min(choices.Length, buttons.Length);

            for (int i = 0; i < buttons.Length; i++)
            {
                bool used = i < choiceCount;
                buttons[i].gameObject.SetActive(used);
                if (used)
                    buttonLabels[i].text = (i + 1) + ".  " + choices[i];
            }

            panel.SetActive(true);
            player.canMove = false;
            openFrame = Time.frameCount;
        }

        void Update()
        {
            if (panel.activeSelf == false || Time.frameCount == openFrame)
                return;

            Keyboard keyboard = Keyboard.current;
            if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
                Choose(0);
            else if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame)
                Choose(1);
            else if (keyboard.digit3Key.wasPressedThisFrame || keyboard.numpad3Key.wasPressedThisFrame)
                Choose(2);
            else if (keyboard.digit4Key.wasPressedThisFrame || keyboard.numpad4Key.wasPressedThisFrame)
                Choose(3);
            else if (keyboard.escapeKey.wasPressedThisFrame)
                Close(-1);
        }

        // Appelée par les boutons (OnClick dans l'Inspector) et par les touches 1 à 4
        public void Choose(int index)
        {
            if (panel.activeSelf && index < choiceCount)
                Close(index);
        }

        void Close(int index)
        {
            panel.SetActive(false);
            player.canMove = true;
            if (Answered != null)
                Answered(index);
        }
    }
}
