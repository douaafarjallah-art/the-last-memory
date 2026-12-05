namespace TheLastMemory
{
    /// <summary>Noms des Sorting Layers (ordre d'affichage, du fond vers l'avant).</summary>
    public static class SortingLayers
    {
        public const string Background = "Background";
        public const string Ground = "Ground";   // objets plats posés au sol : dalles, pads
        public const string Actors = "Actors";   // triés sur l'axe Y : Nova, virus, blocs, décor
        public const string Effects = "Effects";
        public const string UI = "UI";

        public static readonly string[] Ordered = { Background, Ground, Actors, Effects, UI };
    }

    /// <summary>Layers physiques du projet (index fixes, déclarés dans le TagManager).</summary>
    public static class PhysicsLayers
    {
        public const int Player = 6;
        public const int Walls = 7;
        public const int Interactable = 8;
        public const int Hazard = 9;
        public const int Pushable = 10;

        public const string PlayerName = "Player";
        public const string WallsName = "Walls";
        public const string InteractableName = "Interactable";
        public const string HazardName = "Hazard";
        public const string PushableName = "Pushable";
    }
}
