using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheLastMemory
{
    // Les étapes de la fin du niveau
    public enum EndingStep
    {
        Playing,       // les rounds sont en cours
        Confession,    // le bouclier est tombé, ECHO avoue
        Activation,    // Nova active le MEMORY CORE
        FadeOut,       // fondu au noir
        EndScreen      // écran de fin
    }

    // Chef d'orchestre du Level 3 : bouclier, séquence de fin et écran final.
    // Les rounds eux-mêmes sont gérés par le RoundController.
    public class Level3Manager : MonoBehaviour
    {
        [Header("Liens")]
        [SerializeField] private RoundController rounds;
        [SerializeField] private DialogueBox dialogueBox;
        [SerializeField] private GameHUD hud;
        [SerializeField] private PlayerMovement player;
        [SerializeField] private CameraFollow cameraFollow;

        [Header("Noyau")]
        [SerializeField] private GameObject coreShield;      // disparaît quand les générateurs sont activés
        [SerializeField] private Light2D coreLight;          // s'allume quand Nova active le MEMORY CORE
        [SerializeField] private SpriteRenderer echoHologram;

        [Header("Dialogues de fin (format \"NOM : texte\")")]
        [SerializeField, TextArea(2, 4)] private string[] confessionLines;
        [SerializeField, TextArea(2, 4)] private string[] activationLines;

        [Header("Écran de fin")]
        [SerializeField] private Image fadeImage;            // image noire, transparente au départ
        [SerializeField] private GameObject endScreen;       // titre, message et boutons
        [SerializeField] private float fadeDuration = 2f;

        private EndingStep step = EndingStep.Playing;
        private float fade = 0f;

        void Start()
        {
            rounds.AllRoundsDone += OnAllRoundsDone;
            coreLight.enabled = false;
            fadeImage.gameObject.SetActive(false);
            endScreen.SetActive(false);
        }

        // Appelée par le RoundController quand tous les générateurs sont activés
        void OnAllRoundsDone()
        {
            coreShield.SetActive(false);
            cameraFollow.Shake();
            hud.ShowMessage("Bouclier désactivé : accès au MEMORY CORE");
            dialogueBox.Show(confessionLines);
            step = EndingStep.Confession;
        }

        void Update()
        {
            // On attend qu'un dialogue soit fini (et une image de plus, sinon la boîte refuse de se rouvrir)
            bool dialogueDone = dialogueBox.isOpen == false && dialogueBox.JustClosed() == false;

            if (step == EndingStep.Confession && dialogueDone)
            {
                // Nova active le MEMORY CORE : ECHO reste en service, mais sous son contrôle
                step = EndingStep.Activation;
                coreLight.enabled = true;
                echoHologram.color = new Color(0.55f, 0.75f, 1f, 0.9f);   // ECHO devient bleue et calme
                cameraFollow.Shake();
                PlayerPrefs.SetInt("fragments", 3);
                hud.SetFragments(3);
                hud.ShowMessage("MEMORY CORE activé : fragments 3/3");
                dialogueBox.Show(activationLines);
            }
            else if (step == EndingStep.Activation && dialogueDone)
            {
                step = EndingStep.FadeOut;
                player.canMove = false;
                fadeImage.gameObject.SetActive(true);
                fade = 0f;
            }
            else if (step == EndingStep.FadeOut)
            {
                fade = fade + Time.deltaTime / fadeDuration;
                fadeImage.color = new Color(0f, 0f, 0f, Mathf.Clamp01(fade));
                if (fade >= 1f)
                {
                    step = EndingStep.EndScreen;
                    endScreen.SetActive(true);
                }
            }
        }

        // Boutons de l'écran de fin
        public void Replay()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void Quit()
        {
            Application.Quit();
        }
    }
}
