using System.Collections.Generic;
using UnityEngine;

// GameManager : garde la progression du joueur pendant tout le jeu
// (fragments récupérés, niveau en cours, dernier checkpoint, indices lus).
// Il n'existe qu'UN SEUL GameManager, qui n'est pas détruit quand on change de scène.
public class GameManager : MonoBehaviour
{
    public const int TotalFragments = 3;    // nombre total de fragments dans le jeu

    public static GameManager Instance;     // permet aux autres scripts d'écrire GameManager.Instance

    public int fragments;                   // nombre de fragments déjà récupérés
    public int currentLevel;                // numéro du niveau en cours
    public string checkpointId = "";        // nom du dernier checkpoint touché
    public List<int> clues = new List<int>(); // numéros des indices déjà lus

    // Crée le GameManager s'il n'existe pas encore
    // (utile quand on lance directement le Level 2 dans Unity).
    public static GameManager GetOrCreate()
    {
        if (Instance == null)
        {
            GameObject obj = new GameObject("GameManager");
            obj.AddComponent<GameManager>(); // Awake() est appelé tout de suite et remplit Instance
        }

        return Instance;
    }

    void Awake()
    {
        // S'il existe déjà un GameManager, on supprime celui-ci (on en garde un seul)
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // ne pas détruire cet objet au changement de scène
        Load();
    }

    // Appelé au début d'un niveau.
    // Si on arrive d'un autre niveau, on repart de zéro pour ce niveau.
    public void BeginLevel(int level, int fragmentsBefore)
    {
        if (currentLevel != level)
        {
            currentLevel = level;
            checkpointId = "";
            clues.Clear();
            fragments = fragmentsBefore;
        }

        // On a au moins les fragments des niveaux précédents
        if (fragments < fragmentsBefore)
        {
            fragments = fragmentsBefore;
        }

        Save();
    }

    public void SetCheckpoint(string id)
    {
        checkpointId = id;
        Save();
    }

    public void AddClue(int clueId)
    {
        if (!clues.Contains(clueId))
        {
            clues.Add(clueId);
            Save();
        }
    }

    public void CollectFragment()
    {
        if (fragments < TotalFragments)
        {
            fragments = fragments + 1;
        }

        Save();
    }

    // Le niveau est terminé : la sauvegarde pointe vers le niveau suivant
    public void CompleteLevel(int nextLevel)
    {
        currentLevel = nextLevel;
        checkpointId = "";
        clues.Clear();
        Save();
    }

    // Sauvegarde sur l'ordinateur avec PlayerPrefs
    void Save()
    {
        PlayerPrefs.SetInt("level", currentLevel);
        PlayerPrefs.SetInt("fragments", fragments);
        PlayerPrefs.SetString("checkpoint", checkpointId);

        // Les indices sont enregistrés sous forme de texte, par exemple "1,2,3"
        string cluesText = "";
        for (int i = 0; i < clues.Count; i++)
        {
            if (i > 0)
            {
                cluesText = cluesText + ",";
            }

            cluesText = cluesText + clues[i];
        }

        PlayerPrefs.SetString("clues", cluesText);
        PlayerPrefs.Save();
    }

    // Lit la sauvegarde (valeurs par défaut si elle n'existe pas encore)
    void Load()
    {
        currentLevel = PlayerPrefs.GetInt("level", 2);
        fragments = PlayerPrefs.GetInt("fragments", 0);
        checkpointId = PlayerPrefs.GetString("checkpoint", "");

        clues.Clear();
        string cluesText = PlayerPrefs.GetString("clues", "");
        if (cluesText != "")
        {
            string[] parts = cluesText.Split(',');
            foreach (string part in parts)
            {
                clues.Add(int.Parse(part));
            }
        }
    }
}
