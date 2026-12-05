using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Les 2 types de passage
public enum GateStyle
{
    SlidingDoor,   // porte qui glisse vers le haut et s'efface
    LaserBarrier   // pare-feu laser qui grésille puis s'éteint
}

// Porte ou pare-feu qui bloque un passage. Le SignalGate l'ouvre.
public class GateDoor : MonoBehaviour
{
    public GateStyle style = GateStyle.SlidingDoor;
    public SpriteRenderer visual;      // l'image de la porte
    public Collider2D blocker;         // le collider qui empêche de passer
    public Light2D glow;               // la lumière de la porte
    public float openDuration = 0.9f;  // durée de l'animation
    public float slideHeight = 0.7f;   // de combien la porte monte
    public float laserOffAlpha = 0.12f;// transparence du laser éteint

    public bool isOpen;

    Vector3 closedPosition;
    float closedLightIntensity;

    void Awake()
    {
        closedPosition = visual.transform.localPosition;
        closedLightIntensity = glow.intensity;
    }

    public void Open()
    {
        if (isOpen)
        {
            return;
        }

        isOpen = true;
        blocker.enabled = false; // on peut passer tout de suite
        StopAllCoroutines();
        StartCoroutine(Animate(true));
    }

    public void Close()
    {
        if (!isOpen)
        {
            return;
        }

        isOpen = false;
        blocker.enabled = true;
        StopAllCoroutines();
        StartCoroutine(Animate(false));
    }

    IEnumerator Animate(bool opening)
    {
        float time = 0;
        while (time < openDuration)
        {
            time = time + Time.deltaTime;
            float amount = time / openDuration;   // 0 = fermée, 1 = ouverte
            if (!opening)
            {
                amount = 1f - amount;
            }

            ApplyLook(amount);
            yield return null;
        }

        if (opening)
        {
            ApplyLook(1f);
        }
        else
        {
            ApplyLook(0f);
        }
    }

    // Change l'apparence : amount = 0 (fermée) jusqu'à 1 (ouverte)
    void ApplyLook(float amount)
    {
        Color color = visual.color;

        if (style == GateStyle.SlidingDoor)
        {
            // La porte monte et devient transparente
            visual.transform.localPosition = closedPosition + Vector3.up * slideHeight * amount;
            color.a = 1f - amount;
        }
        else
        {
            // Le laser grésille pendant l'animation, puis reste presque invisible
            bool flicker = amount > 0f && amount < 1f && (int)(Time.time * 18) % 2 == 0;
            if (flicker)
            {
                color.a = 1f;
            }
            else
            {
                color.a = Mathf.Lerp(1f, laserOffAlpha, amount);
            }
        }

        visual.color = color;
        glow.intensity = closedLightIntensity * (1f - amount);
    }
}
