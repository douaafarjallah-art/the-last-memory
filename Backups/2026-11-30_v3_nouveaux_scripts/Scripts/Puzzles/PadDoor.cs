using UnityEngine;

// Porte de la zone B : elle disparaît quand les deux HoloPads ont un bloc.
public class PadDoor : MonoBehaviour
{
    public Pad pad1;
    public Pad pad2;
    public GameHUD hud;
    public CameraFollow cameraFollow;
    public string message = "Les deux HoloPads sont actifs : passage libéré";

    void Update()
    {
        if (pad1.isPressed && pad2.isPressed)
        {
            hud.ShowMessage(message);
            cameraFollow.Shake();
            gameObject.SetActive(false);   // la porte disparaît : le passage est libre
        }
    }
}
