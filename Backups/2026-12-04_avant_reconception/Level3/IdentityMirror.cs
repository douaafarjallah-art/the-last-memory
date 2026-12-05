using TMPro;
using UnityEngine;

// ÉPREUVE 2 : SE SOUVENIR — le miroir d'identité.
// Il compte les socles justes de la galerie : plus il y en a, plus le reflet de Nova est net.
// Quand toute la frise est vraie : GEN-2 s'éteint et le cadre caché (écrit par Nova) apparaît.
public class IdentityMirror : MonoBehaviour
{
    public MemorySlot[] slots;           // les 5 socles de la galerie
    public SpriteRenderer reflection;    // le reflet de Nova
    public TMP_Text identityText;        // « IDENTITÉ : 60 % »
    public GameObject hiddenFrame;       // le 6e souvenir, caché au début
    public ControlNode node;             // GEN-2

    private bool done = false;

    void Start()
    {
        hiddenFrame.SetActive(false);
    }

    void Update()
    {
        if (done)
            return;

        // On compte les souvenirs à leur vraie place
        int count = 0;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].ok)
                count = count + 1;
        }

        // Plus il y a de souvenirs vrais, plus le reflet est visible
        float alpha = 0.1f + 0.9f * count / slots.Length;
        reflection.color = new Color(1f, 1f, 1f, alpha);
        identityText.text = "IDENTITÉ : " + (count * 100 / slots.Length) + " %";

        if (count == slots.Length)
        {
            done = true;
            hiddenFrame.SetActive(true);
            node.SwitchOff();
        }
    }
}
