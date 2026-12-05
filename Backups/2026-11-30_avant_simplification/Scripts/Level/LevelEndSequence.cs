using System.Collections;
using TheLastMemory.Dialogue;
using TheLastMemory.Effects;
using TheLastMemory.Player;
using TheLastMemory.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastMemory.Level
{
    /// <summary>
    /// Fin du Level 2 : flash, révélation (Nova a créé le MEMORY CORE), question finale, fondu et Level 3.
    /// </summary>
    public sealed class LevelEndSequence : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private DialogueController dialogue;
        [SerializeField] private DialogueData revelation;
        [SerializeField] private ScreenFader fader;
        [SerializeField] private CameraShaker shaker;
        [SerializeField] private HudController hud;
        [Tooltip("Hologramme du souvenir, révélé pendant la séquence.")]
        [SerializeField] private SpriteRenderer memoryHologram;
        [SerializeField] private LevelId nextLevel = LevelId.Level3;
        [SerializeField] private string nextScene = SceneNames.Level3;
        [SerializeField, TextArea] private string finalQuestion = "Pourquoi ai-je effacé ma propre mémoire ?";
        [SerializeField] private string loadingCaption = "LEVEL 3 : THE FINAL TRUTH";

        private bool playing;

        public void Play()
        {
            if (!playing)
            {
                playing = true;
                StartCoroutine(Run());
            }
        }

        private IEnumerator Run()
        {
            player.SetInputEnabled(false);
            interactor.Blocked = true;
            GameManager.GetOrCreate().CollectFragment();
            hud.SetObjective(string.Empty);

            shaker.ShakeStrong();
            yield return fader.Flash(Color.white, 1.2f);
            yield return RevealHologram();
            hud.ShowToast($"Fragment de mémoire restauré : {GameManager.Instance.Fragments}/{GameManager.TotalFragments}");
            yield return new WaitForSeconds(1.2f);

            bool finished = false;
            dialogue.Play(revelation, () => finished = true);
            // Le dialogue rend la main au joueur en se fermant : on la reprend aussitôt.
            yield return new WaitUntil(() => finished);
            player.SetInputEnabled(false);
            interactor.Blocked = true;

            yield return fader.FadeTo(1f, 1.5f);
            yield return fader.ShowCaption(finalQuestion, 1f);
            yield return new WaitForSecondsRealtime(3f);
            yield return fader.HideCaption(0.8f);
            yield return fader.ShowCaption(loadingCaption, 0.8f);
            yield return new WaitForSecondsRealtime(1.5f);

            GameManager.Instance.CompleteLevel(nextLevel);
            if (Application.CanStreamedLevelBeLoaded(nextScene))
            {
                SceneManager.LoadScene(nextScene);
            }
            else
            {
                Debug.LogError($"[LevelEndSequence] Scène « {nextScene} » absente des Build Settings.", this);
            }
        }

        private IEnumerator RevealHologram()
        {
            if (memoryHologram == null)
            {
                yield break;
            }

            memoryHologram.gameObject.SetActive(true);
            Color color = memoryHologram.color;
            for (float t = 0f; t < 1.2f; t += Time.deltaTime)
            {
                color.a = Mathf.Clamp01(t / 1.2f) * ((int)(t * 14f) % 2 == 0 ? 1f : 0.6f);
                memoryHologram.color = color;
                yield return null;
            }

            color.a = 1f;
            memoryHologram.color = color;
        }
    }
}
