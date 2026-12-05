using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Effets plein écran : fondu au noir, flash blanc, texte au centre.
// Ce sont des coroutines qui utilisent le temps réel (elles marchent même en pause).
public class ScreenFader : MonoBehaviour
{
    public CanvasGroup blackGroup;   // écran noir (alpha 0 = transparent, 1 = noir)
    public Image flashImage;         // image blanche pour le flash
    public CanvasGroup captionGroup; // groupe du texte central
    public TMP_Text caption;         // texte central

    public void SetBlack(float alpha)
    {
        blackGroup.alpha = alpha;
    }

    // Change progressivement le noir jusqu'à targetAlpha
    public IEnumerator FadeTo(float targetAlpha, float duration)
    {
        yield return Fade(blackGroup, targetAlpha, duration);
    }

    // Flash : la couleur apparaît d'un coup puis disparaît
    public IEnumerator Flash(Color color, float duration)
    {
        float time = 0;
        while (time < duration)
        {
            time = time + Time.unscaledDeltaTime;
            color.a = 1f - time / duration;
            flashImage.color = color;
            yield return null;
        }

        color.a = 0f;
        flashImage.color = color;
    }

    public IEnumerator ShowCaption(string text, float duration)
    {
        caption.text = text;
        yield return Fade(captionGroup, 1f, duration);
    }

    public IEnumerator HideCaption(float duration)
    {
        yield return Fade(captionGroup, 0f, duration);
    }

    // Fondu d'un groupe d'interface vers une transparence cible
    IEnumerator Fade(CanvasGroup group, float targetAlpha, float duration)
    {
        float startAlpha = group.alpha;
        float time = 0;
        while (time < duration)
        {
            time = time + Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            yield return null;
        }

        group.alpha = targetAlpha;
    }
}
