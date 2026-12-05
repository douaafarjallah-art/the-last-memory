using UnityEngine;

// Classe de base pour tous les objets qu'on active avec la touche E
// (fichiers, terminaux, scanner, bouton rouge, fragment).
// Chaque objet "hérite" de cette classe et écrit sa propre fonction Interact().
// L'objet doit avoir un Collider2D sur le layer "Interactable" pour être trouvé.
public class Interactable : MonoBehaviour
{
    public string prompt = "Interagir"; // texte affiché après [E]

    // Texte de l'invite (certains objets le changent, par ex. "Relire le fichier")
    public virtual string GetPrompt()
    {
        return prompt;
    }

    // Est-ce qu'on peut utiliser l'objet maintenant ?
    public virtual bool CanInteract()
    {
        return true;
    }

    // Ce qui se passe quand Nova appuie sur E
    public virtual void Interact()
    {
    }
}
