using UnityEngine;

// Holds every sound of Level 1. The builder fills the slots automatically.
public class L1Audio : MonoBehaviour
{
    public static L1Audio I;

    public AudioSource sfx;
    public AudioSource ambientSource;

    public AudioClip tick, boot, heartbeat, step, plateOn, plateOff, gateOpen, gateClose;
    public AudioClip correct, wrong, recStart, recStop, shard, door, rumble, whoosh, ambient;

    void Awake()
    {
        I = this;
    }

    void Start()
    {
        if (ambientSource != null && ambient != null)
        {
            ambientSource.clip = ambient;
            ambientSource.loop = true;
            ambientSource.volume = 0.35f;
            ambientSource.Play();
        }
    }

    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (I == null || I.sfx == null || clip == null)
            return;
        I.sfx.PlayOneShot(clip, volume);
    }
}
