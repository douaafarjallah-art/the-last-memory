using System.Collections.Generic;
using UnityEngine;

public class L1Question
{
    public string prompt;
    public string[] options;
    public int correct;      // index of the right answer
    public int hintOption;   // the answer ECHO will suggest (sometimes she is wrong!)

    public L1Question(string prompt, string[] options, int correct, int hintOption)
    {
        this.prompt = prompt;
        this.options = options;
        this.correct = correct;
        this.hintOption = hintOption;
    }
}

// All the mind-lock questions. Add your own at the bottom of Init().
public static class L1QuestionBank
{
    private static List<L1Question> all;
    private static List<L1Question> pool = new List<L1Question>();

    public static void Reset()
    {
        all = null;
        pool = new List<L1Question>();
    }

    private static void Add(string prompt, string[] options, int correct, int hintOption)
    {
        all.Add(new L1Question(prompt, options, correct, hintOption));
    }

    private static void Init()
    {
        if (all != null)
            return;
        all = new List<L1Question>();

        Add("Quel nombre complète la suite ?\n2 , 4 , 8 , 16 , ...", new string[] { "24", "32", "30", "28" }, 1, 1);
        Add("Quel nombre complète la suite ?\n1 , 1 , 2 , 3 , 5 , 8 , ...", new string[] { "11", "12", "13", "15" }, 2, 1);
        Add("Quelle lettre complète la suite ?\nA , C , E , G , ...", new string[] { "H", "I", "J", "K" }, 1, 1);
        Add("Combien vaut le nombre binaire 101 ?", new string[] { "3", "5", "6", "7" }, 1, 1);
        Add("Je parle sans bouche et j'entends sans oreilles.\nQui suis-je ?", new string[] { "Un fantôme", "Un écho", "Le vent", "Une ombre" }, 1, 1);
        Add("Qu'est-ce qui a des touches mais n'ouvre aucune porte ?", new string[] { "Un clavier", "Un cadenas", "Une boussole", "Une horloge" }, 0, 0);
        Add("Tous les robots sont des machines.\nCertaines machines sont lentes.\nPeut-on affirmer que tous les robots sont lents ?", new string[] { "Oui, forcément", "Non, pas forcément", "Seulement les petits", "Jamais" }, 1, 1);
        Add("Un robot avance de 3 pas, puis recule de 1 pas.\nIl répète cela 4 fois.\nDe combien de pas a-t-il avancé ?", new string[] { "8", "9", "12", "10" }, 0, 2);
        Add("Quel nombre complète la suite ?\n3 , 6 , 12 , 24 , ...", new string[] { "36", "42", "48", "30" }, 2, 2);
        Add("Quel est le plus petit nombre ?", new string[] { "0,5", "0,05", "0,15", "0,25" }, 1, 1);
        Add("Dans un code secret, chaque lettre est décalée d'un cran (A devient B).\nComment s'écrit NOVA ?", new string[] { "OPWB", "NPWB", "OPVB", "MNUZ" }, 0, 0);
        Add("Combien de côtés a un hexagone ?", new string[] { "5", "6", "7", "8" }, 1, 1);
        Add("Lundi, mercredi, vendredi, ...\nQuel jour vient ensuite ?", new string[] { "Samedi", "Dimanche", "Jeudi", "Mardi" }, 1, 1);
        Add("Ma mémoire a 8 bits.\nCombien de valeurs différentes puis-je y stocker ?", new string[] { "64", "128", "256", "512" }, 2, 1);
        Add("Quel mot ne va pas avec les autres ?", new string[] { "Clavier", "Souris", "Écran", "Pomme" }, 3, 3);
        Add("Quelle lettre complète la suite ?\nA B C A B C A B ...", new string[] { "A", "B", "C", "D" }, 2, 2);
        Add("Je suis plein de trous mais je retiens l'eau.\nQui suis-je ?", new string[] { "Un filet", "Une éponge", "Un seau", "Une passoire" }, 1, 1);
        Add("Combien y a-t-il de lettres dans le mot MÉMOIRE ?", new string[] { "6", "7", "8", "9" }, 1, 1);
        Add("Quel est le double de la moitié de 18 ?", new string[] { "9", "18", "36", "6" }, 1, 0);
        Add("3 machines fabriquent 3 pièces en 3 minutes.\nEn combien de minutes 100 machines fabriquent-elles 100 pièces ?", new string[] { "3", "100", "33", "1" }, 0, 1);
    }

    public static L1Question Draw()
    {
        Init();
        if (pool.Count == 0)
            pool.AddRange(all);
        int i = Random.Range(0, pool.Count);
        L1Question q = pool[i];
        pool.RemoveAt(i);
        return q;
    }
}
