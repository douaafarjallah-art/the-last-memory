using UnityEngine;
using UnityEngine.Events;

// Ouvre une ou plusieurs portes quand TOUTES ses conditions sont remplies.
// Exemple : la porte de la zone B s'ouvre quand les 2 HoloPads sont actifs.
public class SignalGate : MonoBehaviour
{
    public ActivationSignal[] inputs;  // les conditions à vérifier (pads, séquence, indice)
    public GateDoor[] doors;           // les portes à ouvrir
    public bool latch = true;          // true = la porte reste ouverte même si une condition retombe
    public UnityEvent onOpened;        // actions à l'ouverture (message + tremblement)

    bool isOpen;

    void Update()
    {
        // 1. Est-ce que toutes les conditions sont actives ?
        bool allActive = inputs.Length > 0;
        foreach (ActivationSignal input in inputs)
        {
            if (!input.isActive)
            {
                allActive = false;
            }
        }

        // 2. Ouvrir les portes
        if (allActive && !isOpen)
        {
            isOpen = true;
            foreach (GateDoor door in doors)
            {
                door.Open();
            }

            onOpened.Invoke();
        }
        // 3. Refermer les portes (seulement si latch est désactivé)
        else if (!allActive && isOpen && !latch)
        {
            isOpen = false;
            foreach (GateDoor door in doors)
            {
                door.Close();
            }
        }
    }
}
