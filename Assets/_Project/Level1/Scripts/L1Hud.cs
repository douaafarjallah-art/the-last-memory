using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Everything you see on top of the game: letters, prompts, fades, glitch...
public class L1Hud : MonoBehaviour
{
    public Image[] slotImages;          // 4 slots : N O V _
    public TMP_Text[] slotTexts;
    public Sprite slotEmpty, slotFilled;
    public TMP_Text shardLabel;
    public TMP_Text objectiveText;
    public TMP_Text promptText;
    public GameObject recordPanel;
    public Image recordFill;
    public TMP_Text recordLabel;
    public Image fadeImage;
    public Image flashImage;
    public TMP_Text bootText;
    public Image[] glitchBits;
    public TMP_Text stabilityText;

    void Start()
    {
        for (int i = 0; i < slotTexts.Length; i++)
            slotTexts[i].text = "_";
        SetShards(0);
        SetPrompt("");
        SetRecordVisible(false);
        bootText.text = "";
        stabilityText.text = "";
        flashImage.color = new Color(1, 1, 1, 0);
        for (int i = 0; i < glitchBits.Length; i++)
            glitchBits[i].gameObject.SetActive(false);
    }

    public void SetShards(int n)
    {
        shardLabel.text = "ÉCLATS  " + n + "/3";
    }

    public void SetLetter(int slot, string letter)
    {
        slotTexts[slot].text = letter;
        slotImages[slot].sprite = slotFilled;
    }

    public void SetObjective(string text)
    {
        objectiveText.text = text;
    }

    public void SetPrompt(string text)
    {
        if (promptText.text != text)
            promptText.text = text;
        promptText.gameObject.SetActive(!string.IsNullOrEmpty(text));
    }

    public void SetRecordVisible(bool visible)
    {
        if (recordPanel.activeSelf != visible)
            recordPanel.SetActive(visible);
    }

    public void SetRecord(bool recording, float t, float max)
    {
        recordFill.fillAmount = recording ? t / max : 0f;
        recordLabel.text = recording ? "(REC) ENREGISTREMENT  " + (max - t).ToString("0.0") + "s   [R] terminer" : "[R]  ENREGISTRER UN ÉCHO";
        recordLabel.color = recording ? new Color(1f, 0.4f, 0.4f) : new Color(0.6f, 0.9f, 1f);
    }

    public void SetFade(float alpha)
    {
        fadeImage.color = new Color(0, 0, 0, alpha);
    }

    public void Fade(float to, float duration, Action done)
    {
        StartCoroutine(FadeRoutine(to, duration, done));
    }

    IEnumerator FadeRoutine(float to, float duration, Action done)
    {
        float from = fadeImage.color.a;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            SetFade(Mathf.Lerp(from, to, t / duration));
            yield return null;
        }
        SetFade(to);
        if (done != null)
            done();
    }

    public void Flash(Color color, float duration)
    {
        StartCoroutine(FlashRoutine(color, duration));
    }

    IEnumerator FlashRoutine(Color color, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = 1f - t / duration;
            flashImage.color = new Color(color.r, color.g, color.b, a * color.a);
            yield return null;
        }
        flashImage.color = new Color(1, 1, 1, 0);
    }

    public void GlitchBurst(float duration, float strength)
    {
        StartCoroutine(GlitchRoutine(duration, strength));
    }

    IEnumerator GlitchRoutine(float duration, float strength)
    {
        float t = 0f;
        while (t < duration)
        {
            t += 0.05f;
            for (int i = 0; i < glitchBits.Length; i++)
            {
                Image g = glitchBits[i];
                bool on = UnityEngine.Random.value < 0.5f * strength;
                g.gameObject.SetActive(on);
                if (!on)
                    continue;
                RectTransform rt = g.rectTransform;
                rt.anchoredPosition = new Vector2(UnityEngine.Random.Range(-900f, 900f), UnityEngine.Random.Range(-500f, 500f));
                rt.sizeDelta = new Vector2(UnityEngine.Random.Range(80f, 700f), UnityEngine.Random.Range(6f, 40f));
                Color[] cols = { new Color(0.2f, 1f, 1f, 0.5f), new Color(1f, 0.2f, 0.4f, 0.45f), new Color(1f, 1f, 1f, 0.35f) };
                g.color = cols[UnityEngine.Random.Range(0, cols.Length)];
            }
            yield return new WaitForSeconds(0.05f);
        }
        for (int i = 0; i < glitchBits.Length; i++)
            glitchBits[i].gameObject.SetActive(false);
    }

    // Types text in the middle of the screen (boot sequence, titles...)
    public IEnumerator TypeBoot(string[] lines, float charDelay, float pauseAfterLine)
    {
        bootText.text = "";
        for (int l = 0; l < lines.Length; l++)
        {
            for (int c = 0; c < lines[l].Length; c++)
            {
                bootText.text += lines[l][c];
                if (c % 3 == 0 && L1Audio.I != null)
                    L1Audio.Play(L1Audio.I.tick, 0.25f);
                yield return new WaitForSeconds(charDelay);
            }
            bootText.text += "\n";
            yield return new WaitForSeconds(pauseAfterLine);
        }
    }

    public void ClearBoot()
    {
        bootText.text = "";
    }
}
