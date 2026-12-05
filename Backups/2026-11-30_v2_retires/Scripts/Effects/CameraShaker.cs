using UnityEngine;

// Fait trembler la caméra (mort, porte qui s'ouvre, erreur).
public class CameraShaker : MonoBehaviour
{
    public CameraFollow2D follow;         // la caméra qui suit Nova
    public float lightAmplitude = 0.08f;  // force d'un petit tremblement
    public float strongAmplitude = 0.22f; // force d'un grand tremblement

    float amplitude;   // force du tremblement en cours
    float duration;    // durée totale
    float timeLeft;    // temps restant

    public void Shake(float shakeAmplitude, float shakeDuration)
    {
        amplitude = shakeAmplitude;
        duration = shakeDuration;
        timeLeft = shakeDuration;
    }

    // Versions sans paramètre, faciles à choisir dans les UnityEvent de l'Inspector
    public void ShakeLight()
    {
        Shake(lightAmplitude, 0.2f);
    }

    public void ShakeStrong()
    {
        Shake(strongAmplitude, 0.45f);
    }

    void Update()
    {
        if (timeLeft > 0)
        {
            timeLeft = timeLeft - Time.unscaledDeltaTime;
            float strength = amplitude * (timeLeft / duration); // le tremblement diminue petit à petit
            follow.shakeOffset = Random.insideUnitCircle * strength;
        }
        else
        {
            follow.shakeOffset = Vector2.zero;
        }
    }
}
