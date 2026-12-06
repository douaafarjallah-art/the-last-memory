using UnityEngine;

// A simple object that says something when Nova examines it.
public class L1InfoPoint : L1Interactable
{
    public string prompt = "Examiner";
    public string[] lines;

    public override string Prompt { get { return prompt; } }

    public override void Interact()
    {
        L1Game.I.Say(lines, null);
    }
}
