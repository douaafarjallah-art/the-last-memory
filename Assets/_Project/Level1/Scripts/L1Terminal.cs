using UnityEngine;

// A computer with a lore log. Solving its question makes Nova's light grow.
public class L1Terminal : L1Interactable
{
    public string[] lore;
    public SpriteRenderer screen;
    public Sprite onSprite;
    private bool solved;

    public override string Prompt { get { return solved ? "Relire le journal" : "Consulter le terminal"; } }

    public override void Interact()
    {
        L1Game g = L1Game.I;
        if (solved)
        {
            g.Say(lore, null);
            return;
        }
        g.Say(lore, delegate
        {
            g.Say(new string[] { "SYSTÈME|Fichier chiffré. Réponds au verrou mental pour le déchiffrer. (Échap pour annuler)" }, delegate
            {
                g.quiz.Ask("TERMINAL : DÉCHIFFREMENT", OnSolved);
            });
        });
    }

    void OnSolved()
    {
        solved = true;
        if (screen != null && onSprite != null)
            screen.sprite = onSprite;
        L1Game g = L1Game.I;
        g.playerLight.Grow(0.5f);
        g.Burst(transform.position, new Color(0.5f, 1f, 0.8f, 1f), 14);
        g.Say("SYSTÈME|Journal déchiffré. Ta lumière s'intensifie.");
    }
}
