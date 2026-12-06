using UnityEngine;

// An invisible zone: when Nova walks in, the lines are played.
public class L1Trigger : MonoBehaviour
{
    public string[] lines;
    public string objective;
    private bool used;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used || L1Game.I == null || L1Game.Locked)
            return;
        if (other.GetComponent<L1PlayerMovement>() == null)
            return;
        used = true;
        L1Game.I.Say(lines, null);
        if (!string.IsNullOrEmpty(objective))
            L1Game.I.SetObjective(objective);
    }
}
