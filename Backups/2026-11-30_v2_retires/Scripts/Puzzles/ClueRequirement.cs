// Condition "l'indice a été lu" : isActive devient true quand le fichier est lu.
// Utilisé pour ouvrir la porte de la zone A après la lecture de LOG_01.
public class ClueRequirement : ActivationSignal
{
    public ClueJournal journal;  // la liste des indices lus
    public int clueId;           // numéro de l'indice demandé

    void Update()
    {
        isActive = journal.Has(clueId);
    }
}
