using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Fin du Level 2 : flash, souvenir, révélation, question finale, puis chargement du Level 3.
public class LevelEndSequence : MonoBehaviour
{
    public PlayerController player;
    public PlayerInteractor interactor;
    public DialogueController dialogue;
    public DialogueData revelation;      // le dialogue de la révélation
    public ScreenFader fader;
    public CameraShaker shaker;
    public HudController hud;
    public SpriteRenderer memoryHologram;// hologramme du souvenir (caché au début)
    public int nextLevel = 3;
    public string nextScene = "Level3_FinalTruth";
    [TextArea] public string finalQuestion = "Pourquoi ai-je effacé ma propre mémoire ?";
    public string loadingCaption = "LEVEL 3 : THE FINAL TRUTH";

    bool playing;

    // Appelé par le fragment
    public void Play()
    {
        if (!playing)
        {
            playing = true;
            StartCoroutine(EndRoutine());
        }
    }

    IEnumerator EndRoutine()
    {
        // 1. On bloque Nova et on compte le fragment
        player.canMove = false;
        interactor.blocked = true;
        GameManager.Instance.CollectFragment();
        hud.SetObjective("");

        // 2. Tremblement + flash blanc + apparition du souvenir
        shaker.ShakeStrong();
        yield return fader.Flash(Color.white, 1.2f);
        yield return RevealHologram();
        hud.ShowToast("Fragment de mémoire restauré : " + GameManager.Instance.fragments + "/" + GameManager.TotalFragments);
        yield return new WaitForSeconds(1.2f);

        // 3. Dialogue de la révélation : on attend qu'il soit fini
        dialogue.Play(revelation);
        while (dialogue.isOpen)
        {
            yield return null;
        }

        // Le dialogue a rendu les contrôles : on les bloque de nouveau
        player.canMove = false;
        interactor.blocked = true;

        // 4. Fondu au noir et question finale
        yield return fader.FadeTo(1f, 1.5f);
        yield return fader.ShowCaption(finalQuestion, 1f);
        yield return new WaitForSecondsRealtime(3f);
        yield return fader.HideCaption(0.8f);
        yield return fader.ShowCaption(loadingCaption, 0.8f);
        yield return new WaitForSecondsRealtime(1.5f);

        // 5. Sauvegarde et chargement du Level 3
        GameManager.Instance.CompleteLevel(nextLevel);
        SceneManager.LoadScene(nextScene);
    }

    // Le souvenir apparaît en clignotant
    IEnumerator RevealHologram()
    {
        memoryHologram.gameObject.SetActive(true);
        Color color = memoryHologram.color;

        float time = 0;
        while (time < 1.2f)
        {
            time = time + Time.deltaTime;
            float alpha = time / 1.2f;
            if ((int)(time * 14) % 2 != 0)
            {
                alpha = alpha * 0.6f; // petit clignotement
            }

            color.a = alpha;
            memoryHologram.color = color;
            yield return null;
        }

        color.a = 1f;
        memoryHologram.color = color;
    }
}
