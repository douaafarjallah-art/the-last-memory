using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheLastMemory
{
    /// <summary>Niveaux du jeu (valeurs stables : elles sont sauvegardées).</summary>
    public enum LevelId
    {
        Level1 = 1,
        Level2 = 2,
        Level3 = 3
    }

    /// <summary>Noms des scènes chargées par code.</summary>
    public static class SceneNames
    {
        public const string Level2 = "Level2_LostWorld";
        public const string Level3 = "Level3_FinalTruth";
    }

    /// <summary>Données de progression sauvegardées localement.</summary>
    [Serializable]
    public sealed class ProgressData
    {
        public int level = (int)LevelId.Level2;
        public int fragments;
        public string checkpointId = string.Empty;
        public List<int> clues = new List<int>();
    }

    /// <summary>Sauvegarde locale (PlayerPrefs, format JSON).</summary>
    public static class SaveSystem
    {
        private const string ProgressKey = "TheLastMemory.Progress";

        public static ProgressData Load()
        {
            string json = PlayerPrefs.GetString(ProgressKey, string.Empty);
            if (string.IsNullOrEmpty(json))
            {
                return new ProgressData();
            }

            ProgressData data = JsonUtility.FromJson<ProgressData>(json);
            return data ?? new ProgressData();
        }

        public static void Save(ProgressData data)
        {
            PlayerPrefs.SetString(ProgressKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        public static void Clear()
        {
            PlayerPrefs.DeleteKey(ProgressKey);
            PlayerPrefs.Save();
        }
    }
}
