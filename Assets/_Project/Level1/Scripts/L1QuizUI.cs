using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The "mind lock": a random question with 4 answers.
public class L1QuizUI : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text titleText;
    public TMP_Text questionText;
    public TMP_Text hintText;
    public TMP_Text feedbackText;
    public Button[] optionButtons;
    public TMP_Text[] optionTexts;

    public bool IsOpen { get; private set; }
    public bool JustClosed { get { return closedFrame == Time.frameCount; } }
    private int closedFrame = -1;

    private L1Question q;
    private string[] shown;
    private int correctShown;
    private int hintShown;
    private bool hintUsed;
    private bool busy;
    private Action onSuccess;
    private int openFrame;

    void Awake()
    {
        for (int i = 0; i < optionButtons.Length; i++)
        {
            int index = i;
            optionButtons[i].onClick.AddListener(delegate { Choose(index); });
        }
        panel.SetActive(false);
    }

    public void Ask(string title, Action success)
    {
        onSuccess = success;
        titleText.text = title;
        IsOpen = true;
        openFrame = Time.frameCount;
        panel.SetActive(true);
        NextQuestion();
    }

    void NextQuestion()
    {
        q = L1QuestionBank.Draw();
        questionText.text = q.prompt;

        int n = q.options.Length;
        int[] order = new int[n];
        for (int i = 0; i < n; i++)
            order[i] = i;
        for (int i = n - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            int tmp = order[i];
            order[i] = order[j];
            order[j] = tmp;
        }

        shown = new string[n];
        for (int i = 0; i < n; i++)
        {
            shown[i] = q.options[order[i]];
            if (order[i] == q.correct)
                correctShown = i;
            if (order[i] == q.hintOption)
                hintShown = i;
            optionTexts[i].text = (i + 1) + ".  " + shown[i];
        }

        hintUsed = false;
        busy = false;
        hintText.text = "[H] Demander de l'aide à ECHO";
        feedbackText.text = "";
    }

    void Choose(int i)
    {
        if (!IsOpen || busy)
            return;
        busy = true;

        if (i == correctShown)
        {
            feedbackText.text = "<color=#66FF99>Verrou déchiffré.</color>";
            L1Audio.Play(L1Audio.I != null ? L1Audio.I.correct : null);
            StartCoroutine(SuccessRoutine());
        }
        else
        {
            string extra = "";
            if (hintUsed && i == hintShown && hintShown != correctShown)
                extra = "  <color=#66E6FF>ECHO s'est trompée. Vérifie toujours.</color>";
            feedbackText.text = "<color=#FF6677>Incorrect.</color> Une nouvelle question arrive..." + extra;
            L1Audio.Play(L1Audio.I != null ? L1Audio.I.wrong : null);
            if (L1Game.I != null && L1Game.I.cam != null)
                L1Game.I.cam.Shake(0.25f, 0.05f);
            StartCoroutine(WrongRoutine());
        }
    }

    IEnumerator SuccessRoutine()
    {
        yield return new WaitForSeconds(0.9f);
        Close();
        if (onSuccess != null)
            onSuccess();
    }

    IEnumerator WrongRoutine()
    {
        yield return new WaitForSeconds(1.7f);
        NextQuestion();
    }

    void Close()
    {
        IsOpen = false;
        closedFrame = Time.frameCount;
        panel.SetActive(false);
    }

    void Update()
    {
        if (!IsOpen || Time.frameCount == openFrame)
            return;
        Keyboard k = Keyboard.current;
        if (k == null)
            return;

        if (k.escapeKey.wasPressedThisFrame && !busy)
        {
            Close();
            return;
        }
        if (busy)
            return;

        if (k.digit1Key.wasPressedThisFrame || k.numpad1Key.wasPressedThisFrame) Choose(0);
        else if (k.digit2Key.wasPressedThisFrame || k.numpad2Key.wasPressedThisFrame) Choose(1);
        else if (k.digit3Key.wasPressedThisFrame || k.numpad3Key.wasPressedThisFrame) Choose(2);
        else if (k.digit4Key.wasPressedThisFrame || k.numpad4Key.wasPressedThisFrame) Choose(3);
        else if (k.hKey.wasPressedThisFrame && !hintUsed)
        {
            hintUsed = true;
            hintText.text = "<color=#66E6FF>ECHO : « Je suis presque certaine que c'est : " + shown[hintShown] + ". »</color>";
        }
    }
}
