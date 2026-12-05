using UnityEngine;

public class ZoneTitle : MonoBehaviour
{
    public string title;       
    public string subtitle;
    public string objective;   
    public GameHUD hud;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && hud.currentZone != title)
        {
            hud.ShowZone(title, subtitle, objective);
        }
    }
}
