using System.Collections.Generic;
using UnityEngine;

// Pont invisible au-dessus du vide.
// Après un scan, il apparaît et porte Nova pendant quelques secondes, puis il clignote et disparaît.
public class HiddenBridge : MonoBehaviour
{
    public PitMap pitMap;                 // la grille du vide
    public SpriteRenderer[] segments;     // les morceaux du pont (une image par case)
    public Color revealedColor = new Color(0.45f, 1f, 1f, 0.9f);
    public float fadeInDuration = 0.4f;   // temps d'apparition
    public float warningDuration = 1.6f;  // le pont clignote pendant ses dernières secondes

    List<Vector3Int> cells = new List<Vector3Int>(); // cases occupées par le pont
    float timeLeft;    // temps restant avant que le pont disparaisse
    float shownTime;   // depuis combien de temps le pont est visible

    void Start()
    {
        // On note la case de chaque morceau du pont
        foreach (SpriteRenderer segment in segments)
        {
            cells.Add(pitMap.WorldToCell(segment.transform.position));
        }

        pitMap.AddBridge(this);
        SetAlpha(0f); // invisible au départ
    }

    // Appelé par le Scanner : le pont apparaît pour "duration" secondes
    public void Reveal(float duration)
    {
        if (timeLeft <= 0)
        {
            shownTime = 0;
        }

        timeLeft = duration;
    }

    // Le pont porte Nova seulement s'il est visible et si la case fait partie du pont
    public bool IsSolidAt(Vector3Int cell)
    {
        return timeLeft > 0 && cells.Contains(cell);
    }

    void Update()
    {
        if (timeLeft <= 0)
        {
            SetAlpha(0f);
            return;
        }

        timeLeft = timeLeft - Time.deltaTime;
        shownTime = shownTime + Time.deltaTime;

        if (timeLeft < warningDuration)
        {
            // Avertissement : le pont clignote, il va disparaître
            if ((int)(Time.time * 10) % 2 == 0)
            {
                SetAlpha(1f);
            }
            else
            {
                SetAlpha(0.25f);
            }
        }
        else
        {
            // Apparition progressive
            SetAlpha(Mathf.Clamp01(shownTime / fadeInDuration));
        }
    }

    void SetAlpha(float alpha)
    {
        Color color = revealedColor;
        color.a = revealedColor.a * alpha;
        foreach (SpriteRenderer segment in segments)
        {
            segment.color = color;
        }
    }
}
