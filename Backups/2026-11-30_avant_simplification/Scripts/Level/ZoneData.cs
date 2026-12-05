using UnityEngine;

namespace TheLastMemory.Level
{
    /// <summary>Titre, sous-titre et objectif affichés à l'entrée d'une zone.</summary>
    [CreateAssetMenu(fileName = "Zone", menuName = "The Last Memory/Level/Zone Data")]
    public sealed class ZoneData : ScriptableObject
    {
        [SerializeField] private string title;
        [SerializeField] private string subtitle;
        [SerializeField, TextArea(1, 3)] private string objective;

        public string Title => title;
        public string Subtitle => subtitle;
        public string Objective => objective;

#if UNITY_EDITOR
        public void EditorSet(string newTitle, string newSubtitle, string newObjective)
        {
            title = newTitle;
            subtitle = newSubtitle;
            objective = newObjective;
        }
#endif
    }
}
