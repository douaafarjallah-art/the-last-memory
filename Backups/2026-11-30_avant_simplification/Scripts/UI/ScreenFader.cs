using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheLastMemory.UI
{
    /// <summary>Fondus au noir, flashs plein écran et légende centrale (transitions, fin de niveau).</summary>
    public sealed class ScreenFader : MonoBehaviour
    {
        [SerializeField] private CanvasGroup blackGroup;
        [SerializeField] private Image flashImage;
        [SerializeField] private CanvasGroup captionGroup;
        [SerializeField] private TMP_Text caption;

        public IEnumerator FadeTo(float targetAlpha, float duration)
        {
            yield return Animate(blackGroup, targetAlpha, duration);
        }

        /// <summary>Flash instantané de la couleur donnée, qui s'estompe sur la durée.</summary>
        public IEnumerator Flash(Color color, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                color.a = 1f - Mathf.Clamp01(elapsed / duration);
                flashImage.color = color;
                yield return null;
            }

            color.a = 0f;
            flashImage.color = color;
        }

        public IEnumerator ShowCaption(string text, float fadeDuration)
        {
            caption.text = text;
            yield return Animate(captionGroup, 1f, fadeDuration);
        }

        public IEnumerator HideCaption(float fadeDuration)
        {
            yield return Animate(captionGroup, 0f, fadeDuration);
        }

        public void SetBlack(float alpha)
        {
            blackGroup.alpha = alpha;
        }

        private static IEnumerator Animate(CanvasGroup group, float target, float duration)
        {
            float start = group.alpha;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                group.alpha = Mathf.Lerp(start, target, Mathf.SmoothStep(0f, 1f, elapsed / duration));
                yield return null;
            }

            group.alpha = target;
        }
    }
}
