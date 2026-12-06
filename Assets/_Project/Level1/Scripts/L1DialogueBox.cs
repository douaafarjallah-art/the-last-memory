using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Typewriter dialogue. A line looks like  "ECHO|Bonjour Nova."  (speaker|text)
public class L1DialogueBox : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text speakerText;
    public TMP_Text bodyText;
    public GameObject continueHint;
    public float charDelay = 0.02f;

    public bool IsOpen { get; private set; }
    public bool JustClosed { get { return closedFrame == Time.frameCount; } }
    private int closedFrame = -1;

    private string[] lines;
    private int index;
    private bool typing;
    private Action onDone;
    private int openFrame;
    private Coroutine typeRoutine;
    private int totalChars;

    void Start()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    public void Show(string[] newLines, Action done)
    {
        if (newLines == null || newLines.Length == 0)
        {
            if (done != null)
                done();
            return;
        }

        lines = newLines;
        index = 0;
        onDone = done;
        IsOpen = true;
        openFrame = Time.frameCount;
        panel.SetActive(true);
        ShowLine();
    }

    void ShowLine()
    {
        string raw = lines[index];
        string speaker = "";
        string text = raw;
        int bar = raw.IndexOf('|');
        if (bar >= 0)
        {
            speaker = raw.Substring(0, bar);
            text = raw.Substring(bar + 1);
        }

        speakerText.text = speaker;
        speakerText.color = SpeakerColor(speaker);
        bodyText.text = text;
        bodyText.maxVisibleCharacters = 0;
        bodyText.ForceMeshUpdate();
        totalChars = bodyText.textInfo.characterCount;

        if (typeRoutine != null)
            StopCoroutine(typeRoutine);
        typeRoutine = StartCoroutine(TypeRoutine());
    }

    IEnumerator TypeRoutine()
    {
        typing = true;
        continueHint.SetActive(false);
        for (int i = 1; i <= totalChars; i++)
        {
            bodyText.maxVisibleCharacters = i;
            if (i % 3 == 0 && L1Audio.I != null)
                L1Audio.Play(L1Audio.I.tick, 0.35f);
            yield return new WaitForSeconds(charDelay);
        }
        bodyText.maxVisibleCharacters = 9999;
        typing = false;
        continueHint.SetActive(true);
    }

    void Update()
    {
        if (!IsOpen || Time.frameCount == openFrame)
            return;

        Keyboard k = Keyboard.current;
        bool advance = false;
        if (k != null && (k.eKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame))
            advance = true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            advance = true;
        if (!advance)
            return;

        if (typing)
        {
            if (typeRoutine != null)
                StopCoroutine(typeRoutine);
            bodyText.maxVisibleCharacters = 9999;
            typing = false;
            continueHint.SetActive(true);
        }
        else
        {
            index++;
            if (index < lines.Length)
                ShowLine();
            else
                Close();
        }
    }

    void Close()
    {
        IsOpen = false;
        closedFrame = Time.frameCount;
        panel.SetActive(false);
        Action cb = onDone;
        onDone = null;
        if (cb != null)
            cb();
    }

    static Color SpeakerColor(string speaker)
    {
        switch (speaker)
        {
            case "ECHO": return new Color(0.35f, 0.9f, 1f);
            case "NOVA": return Color.white;
            case "SYSTÈME": return new Color(0.4f, 1f, 0.6f);
            case "SOUVENIR": return new Color(0.78f, 0.6f, 1f);
            default: return new Color(0.8f, 0.8f, 0.85f);
        }
    }
}
