using UnityEngine;

// A memory shard. Touching it asks a mind-lock question; the right answer gives the letter.
public class L1Crystal : L1Interactable
{
    public int slot;
    public string letter;
    public string[] afterLines;
    public GameObject[] hideOnCollect;
    public bool collected;

    public override string Prompt { get { return "Toucher l'éclat de mémoire"; } }
    public override bool CanInteract { get { return !collected; } }

    public override void Interact()
    {
        L1Game.I.quiz.Ask("VERROU MENTAL", OnSolved);
    }

    void OnSolved()
    {
        collected = true;
        L1Game.I.Burst(transform.position, new Color(0.5f, 0.95f, 1f, 1f), 28);
        for (int i = 0; i < hideOnCollect.Length; i++)
            hideOnCollect[i].SetActive(false);
        L1Game.I.AddShard(slot, letter);
        L1Game.I.Say(afterLines, null);
        gameObject.SetActive(false);
    }
}
