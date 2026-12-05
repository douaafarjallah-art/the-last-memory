using System.Collections;
using TheLastMemory.Interaction;
using TheLastMemory.Level;
using TheLastMemory.Player;
using TMPro;
using UnityEngine;

namespace TheLastMemory.UI
{
    /// <summary>
    /// HUD du niveau : fragments, indices, objectif, titre de zone, messages courts et invite d'interaction.
    /// </summary>
    public sealed class HudController : MonoBehaviour
    {
        private const string InteractKeyPrefix = "[E]  ";

        [Header("Compteurs")]
        [SerializeField] private TMP_Text fragmentsLabel;
        [SerializeField] private TMP_Text cluesLabel;
        [SerializeField] private TMP_Text objectiveLabel;

        [Header("Titre de zone")]
        [SerializeField] private CanvasGroup zoneGroup;
        [SerializeField] private TMP_Text zoneTitle;
        [SerializeField] private TMP_Text zoneSubtitle;
        [SerializeField, Min(0.5f)] private float zoneDisplayTime = 3.5f;

        [Header("Message court")]
        [SerializeField] private CanvasGroup toastGroup;
        [SerializeField] private TMP_Text toastLabel;
        [SerializeField, Min(0.5f)] private float toastDisplayTime = 2.6f;

        [Header("Invite d'interaction")]
        [SerializeField] private CanvasGroup promptGroup;
        [SerializeField] private TMP_Text promptLabel;

        [Header("Sources")]
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private ClueJournal journal;

        private Coroutine zoneRoutine;
        private Coroutine toastRoutine;
        private GameManager gameManager;

        private void Start()
        {
            zoneGroup.alpha = 0f;
            toastGroup.alpha = 0f;
            promptGroup.alpha = 0f;

            gameManager = GameManager.GetOrCreate();
            gameManager.FragmentsChanged += UpdateFragments;
            journal.Changed += UpdateClues;
            interactor.FocusChanged += UpdatePrompt;

            UpdateFragments(gameManager.Fragments);
            UpdateClues();
        }

        private void OnDestroy()
        {
            if (gameManager != null) gameManager.FragmentsChanged -= UpdateFragments;
            if (journal != null) journal.Changed -= UpdateClues;
            if (interactor != null) interactor.FocusChanged -= UpdatePrompt;
        }

        public void ShowZone(ZoneData zone)
        {
            zoneTitle.text = zone.Title;
            zoneSubtitle.text = zone.Subtitle;
            SetObjective(zone.Objective);
            Restart(ref zoneRoutine, FadeInOut(zoneGroup, zoneDisplayTime));
        }

        public void SetObjective(string objective)
        {
            objectiveLabel.text = string.IsNullOrEmpty(objective) ? string.Empty : "> " + objective;
        }

        public void ShowToast(string message)
        {
            toastLabel.text = message;
            Restart(ref toastRoutine, FadeInOut(toastGroup, toastDisplayTime));
        }

        private void UpdateFragments(int count)
        {
            fragmentsLabel.text = $"FRAGMENTS  {count}/{GameManager.TotalFragments}";
        }

        private void UpdateClues()
        {
            cluesLabel.text = $"INDICES  {journal.Count}/{journal.Total}";
        }

        private void UpdatePrompt(Interactable focused)
        {
            promptGroup.alpha = focused != null ? 1f : 0f;
            if (focused != null)
            {
                promptLabel.text = InteractKeyPrefix + focused.Prompt;
            }
        }

        private void Restart(ref Coroutine routine, IEnumerator animation)
        {
            if (routine != null)
            {
                StopCoroutine(routine);
            }

            routine = StartCoroutine(animation);
        }

        private static IEnumerator FadeInOut(CanvasGroup group, float holdTime)
        {
            const float fadeTime = 0.35f;
            for (float t = group.alpha * fadeTime; t < fadeTime; t += Time.unscaledDeltaTime)
            {
                group.alpha = t / fadeTime;
                yield return null;
            }

            group.alpha = 1f;
            yield return new WaitForSecondsRealtime(holdTime);
            for (float t = fadeTime; t > 0f; t -= Time.unscaledDeltaTime)
            {
                group.alpha = t / fadeTime;
                yield return null;
            }

            group.alpha = 0f;
        }
    }
}
