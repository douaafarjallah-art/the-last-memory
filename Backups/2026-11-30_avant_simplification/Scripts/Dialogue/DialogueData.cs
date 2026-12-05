using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheLastMemory.Dialogue
{
    /// <summary>Qui parle : détermine le nom affiché et sa couleur.</summary>
    public enum Speaker
    {
        System,
        Nova,
        Memory,
        Log
    }

    [Serializable]
    public struct DialogueLine
    {
        public Speaker speaker;
        [TextArea(2, 4)] public string text;

        public DialogueLine(Speaker speaker, string text)
        {
            this.speaker = speaker;
            this.text = text;
        }
    }

    /// <summary>Une suite de répliques, jouée par le DialogueController.</summary>
    [CreateAssetMenu(fileName = "Dialogue", menuName = "The Last Memory/Dialogue/Dialogue Data")]
    public sealed class DialogueData : ScriptableObject
    {
        [SerializeField] private DialogueLine[] lines = new DialogueLine[0];

        public IReadOnlyList<DialogueLine> Lines => lines;

#if UNITY_EDITOR
        public void EditorSetLines(DialogueLine[] newLines)
        {
            lines = newLines;
        }
#endif
    }
}
