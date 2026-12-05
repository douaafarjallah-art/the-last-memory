using UnityEngine;

// Classe de base très simple : un objet qui peut être "actif" ou "inactif".
// PressurePad, SwitchSequence et ClueRequirement héritent de cette classe.
// Le SignalGate regarde la variable isActive pour savoir s'il doit ouvrir sa porte.
public class ActivationSignal : MonoBehaviour
{
    public bool isActive; // true = la condition est remplie (pad occupé, séquence réussie...)
}
