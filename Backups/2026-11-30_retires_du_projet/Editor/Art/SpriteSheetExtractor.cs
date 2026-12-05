using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace TheLastMemory.EditorTools
{
    /// <summary>
    /// Découpe une planche sur fond uni en sprites individuels, sans modifier le dessin :
    /// seuls les pixels de fond deviennent transparents.
    /// </summary>
    public static class SpriteSheetExtractor
    {
        private const byte Opaque = 255;

        private sealed class Group
        {
            public RectInt Bounds;
            public int PixelCount;
            public readonly List<int> ComponentIds = new List<int>();
            public Vector2 Center => Bounds.center;
        }

        /// <summary>Retourne la liste des chemins créés, ou null en cas d'échec (détails dans la console).</summary>
        public static List<string> Extract(SpriteSheetExtractionProfile profile)
        {
            if (profile == null || profile.SourceTexture == null)
            {
                Debug.LogError("[SpriteSheetExtractor] Profil ou texture source manquant.", profile);
                return null;
            }

            string sourcePath = AssetDatabase.GetAssetPath(profile.SourceTexture);
            // Lecture du fichier brut : pas besoin de rendre la texture importée lisible.
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!texture.LoadImage(File.ReadAllBytes(sourcePath)))
            {
                Debug.LogError("[SpriteSheetExtractor] Impossible de lire " + sourcePath, profile);
                return null;
            }

            int width = texture.width;
            int height = texture.height;
            Color32[] pixels = texture.GetPixels32();
            UnityEngine.Object.DestroyImmediate(texture);

            Color32 background = pixels[(height - 1) * width]; // coin haut-gauche
            RemoveBackground(pixels, width, height, background, profile.BackgroundTolerance);
            RemoveEnclosedHoles(pixels, width, height, background, profile.HoleTolerance, profile.MinHoleArea);
            for (int pass = 0; pass < profile.FringePasses; pass++)
            {
                RemoveFringe(pixels, width, height, background, profile.FringeTolerance);
            }

            int[] labels = LabelComponents(pixels, width, height, out List<RectInt> componentBounds, out List<int> componentSizes);
            WriteDebugPreview(pixels, width, height, profile.name);
            List<Group> groups = MergeComponents(labels, width, height, componentBounds, componentSizes, profile.MergeGap, profile.MinComponentPixels);
            groups.RemoveAll(g => g.Bounds.height < profile.MinGroupHeight || g.PixelCount < profile.MinGroupPixels);
            List<Group> ordered = OrderByRows(groups, profile.RowTolerance);

            if (ordered.Count != profile.Entries.Count)
            {
                var report = new StringBuilder();
                report.AppendLine($"[SpriteSheetExtractor] {profile.name} : {ordered.Count} objets détectés, {profile.Entries.Count} noms attendus. Aucun fichier écrit.");
                foreach (Group g in ordered)
                {
                    report.AppendLine($"  {g.Bounds} ({g.PixelCount} px)");
                }

                Debug.LogError(report.ToString(), profile);
                return null;
            }

            Directory.CreateDirectory(profile.OutputFolder);
            Vector2Int uniformSize = profile.UniformCellSize ? GetMaxSize(ordered) : Vector2Int.zero;
            var created = new List<string>();
            var pivots = new Dictionary<string, Vector2>();

            for (int i = 0; i < ordered.Count; i++)
            {
                SpriteSheetExtractionProfile.Entry entry = profile.Entries[i];
                string assetPath = $"{profile.OutputFolder}/{profile.FilePrefix}{entry.Name}.png";
                Vector2 pivot = WriteSprite(pixels, labels, width, ordered[i], profile.Padding, uniformSize, entry.Pivot, assetPath);
                pivots[assetPath] = pivot;
                created.Add(assetPath);
            }

            AssetDatabase.Refresh();
            foreach (KeyValuePair<string, Vector2> pair in pivots)
            {
                ApplyPivot(pair.Key, pair.Value);
            }

            Debug.Log($"[SpriteSheetExtractor] {profile.name} : {created.Count} sprites exportés dans {profile.OutputFolder}.", profile);
            return created;
        }

        private static bool IsNear(Color32 a, Color32 b, int tolerance)
        {
            return Mathf.Abs(a.r - b.r) <= tolerance && Mathf.Abs(a.g - b.g) <= tolerance && Mathf.Abs(a.b - b.b) <= tolerance;
        }

        // Remplissage depuis les bords : seul le fond relié à l'extérieur est retiré,
        // les zones claires à l'intérieur d'un objet (papier, reflets) sont conservées.
        private static void RemoveBackground(Color32[] pixels, int width, int height, Color32 background, int tolerance)
        {
            var visited = new bool[pixels.Length];
            var stack = new Stack<int>();
            for (int x = 0; x < width; x++)
            {
                stack.Push(x);
                stack.Push((height - 1) * width + x);
            }

            for (int y = 0; y < height; y++)
            {
                stack.Push(y * width);
                stack.Push(y * width + width - 1);
            }

            while (stack.Count > 0)
            {
                int index = stack.Pop();
                if (visited[index])
                {
                    continue;
                }

                visited[index] = true;
                if (!IsNear(pixels[index], background, tolerance))
                {
                    continue;
                }

                pixels[index] = new Color32(0, 0, 0, 0);
                int x = index % width;
                int y = index / width;
                if (x > 0) stack.Push(index - 1);
                if (x < width - 1) stack.Push(index + 1);
                if (y > 0) stack.Push(index - width);
                if (y < height - 1) stack.Push(index + width);
            }
        }

        // Fond enfermé à l'intérieur d'un objet (ex. entre les rayons du LaserGate) : retiré seulement
        // si la zone est grande, pour conserver les petits reflets blancs (fragment, hologramme).
        private static void RemoveEnclosedHoles(Color32[] pixels, int width, int height, Color32 background,
            int tolerance, int minHoleArea)
        {
            if (minHoleArea <= 0)
            {
                return;
            }

            var visited = new bool[pixels.Length];
            var region = new List<int>();
            var stack = new Stack<int>();
            for (int start = 0; start < pixels.Length; start++)
            {
                if (visited[start] || pixels[start].a == 0 || !IsNear(pixels[start], background, tolerance))
                {
                    continue;
                }

                region.Clear();
                visited[start] = true;
                stack.Push(start);
                while (stack.Count > 0)
                {
                    int index = stack.Pop();
                    region.Add(index);
                    int x = index % width;
                    int y = index / width;
                    if (x > 0) Visit(index - 1);
                    if (x < width - 1) Visit(index + 1);
                    if (y > 0) Visit(index - width);
                    if (y < height - 1) Visit(index + width);
                }

                if (region.Count < minHoleArea)
                {
                    continue;
                }

                foreach (int index in region)
                {
                    pixels[index] = new Color32(0, 0, 0, 0);
                }
            }

            void Visit(int neighbour)
            {
                if (!visited[neighbour] && pixels[neighbour].a != 0 && IsNear(pixels[neighbour], background, tolerance))
                {
                    visited[neighbour] = true;
                    stack.Push(neighbour);
                }
            }
        }

        // Retire une couche de pixels clairs collés au fond (halo de compression).
        private static void RemoveFringe(Color32[] pixels, int width, int height, Color32 background, int tolerance)
        {
            var toClear = new List<int>();
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;
                    if (pixels[index].a == 0 || !IsNear(pixels[index], background, tolerance))
                    {
                        continue;
                    }

                    bool touchesTransparent =
                        (x > 0 && pixels[index - 1].a == 0) || (x < width - 1 && pixels[index + 1].a == 0) ||
                        (y > 0 && pixels[index - width].a == 0) || (y < height - 1 && pixels[index + width].a == 0);
                    if (touchesTransparent)
                    {
                        toClear.Add(index);
                    }
                }
            }

            foreach (int index in toClear)
            {
                pixels[index] = new Color32(0, 0, 0, 0);
            }
        }

        // Étiquetage des composants connexes (8-connexité) sur les pixels opaques.
        private static int[] LabelComponents(Color32[] pixels, int width, int height,
            out List<RectInt> bounds, out List<int> sizes)
        {
            var labels = new int[pixels.Length];
            for (int i = 0; i < labels.Length; i++) labels[i] = -1;
            bounds = new List<RectInt>();
            sizes = new List<int>();
            var stack = new Stack<int>();

            for (int start = 0; start < pixels.Length; start++)
            {
                if (pixels[start].a == 0 || labels[start] >= 0)
                {
                    continue;
                }

                int id = bounds.Count;
                int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue, count = 0;
                labels[start] = id;
                stack.Push(start);
                while (stack.Count > 0)
                {
                    int index = stack.Pop();
                    int x = index % width;
                    int y = index / width;
                    count++;
                    minX = Math.Min(minX, x); maxX = Math.Max(maxX, x);
                    minY = Math.Min(minY, y); maxY = Math.Max(maxY, y);

                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx, ny = y + dy;
                            if ((dx == 0 && dy == 0) || nx < 0 || ny < 0 || nx >= width || ny >= height)
                            {
                                continue;
                            }

                            int neighbour = ny * width + nx;
                            if (pixels[neighbour].a != 0 && labels[neighbour] < 0)
                            {
                                labels[neighbour] = id;
                                stack.Push(neighbour);
                            }
                        }
                    }
                }

                bounds.Add(new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1));
                sizes.Add(count);
            }

            return labels;
        }

        // Regroupe les composants dont les pixels sont à moins de "gap" px les uns des autres.
        // La proximité est mesurée au pixel près (dilatation du masque), jamais sur les rectangles
        // englobants : ceux-ci grossissent en fusionnant et finiraient par avaler des objets voisins.
        private static List<Group> MergeComponents(int[] labels, int width, int height, List<RectInt> bounds,
            List<int> sizes, int gap, int minComponentPixels)
        {
            // Masque des composants retenus ; les poussières isolées (bruit JPEG) sont exclues.
            var mask = new bool[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                mask[i] = labels[i] >= 0 && sizes[labels[i]] >= minComponentPixels;
            }

            int radius = gap / 2;
            bool[] dilated = Dilate(mask, width, height, radius);
            int[] dilatedLabels = LabelMask(dilated, width, height);

            var groupsByLabel = new Dictionary<int, Group>();
            var assigned = new HashSet<int>();
            for (int i = 0; i < labels.Length; i++)
            {
                int component = labels[i];
                if (!mask[i] || assigned.Contains(component))
                {
                    continue;
                }

                assigned.Add(component);
                int key = dilatedLabels[i];
                if (!groupsByLabel.TryGetValue(key, out Group group))
                {
                    group = new Group { Bounds = bounds[component] };
                    groupsByLabel.Add(key, group);
                }
                else
                {
                    RectInt a = group.Bounds, b = bounds[component];
                    int minX = Math.Min(a.xMin, b.xMin), minY = Math.Min(a.yMin, b.yMin);
                    int maxX = Math.Max(a.xMax, b.xMax), maxY = Math.Max(a.yMax, b.yMax);
                    group.Bounds = new RectInt(minX, minY, maxX - minX, maxY - minY);
                }

                group.PixelCount += sizes[component];
                group.ComponentIds.Add(component);
            }

            return new List<Group>(groupsByLabel.Values);
        }

        // Dilatation carrée (séparable : horizontale puis verticale).
        private static bool[] Dilate(bool[] mask, int width, int height, int radius)
        {
            if (radius <= 0)
            {
                return (bool[])mask.Clone();
            }

            var horizontal = new bool[mask.Length];
            for (int y = 0; y < height; y++)
            {
                int lastOn = int.MinValue / 2;
                for (int x = 0; x < width; x++)
                {
                    if (mask[y * width + x]) lastOn = x;
                    if (x - lastOn <= radius) horizontal[y * width + x] = true;
                }

                lastOn = int.MaxValue / 2;
                for (int x = width - 1; x >= 0; x--)
                {
                    if (mask[y * width + x]) lastOn = x;
                    if (lastOn - x <= radius) horizontal[y * width + x] = true;
                }
            }

            var result = new bool[mask.Length];
            for (int x = 0; x < width; x++)
            {
                int lastOn = int.MinValue / 2;
                for (int y = 0; y < height; y++)
                {
                    if (horizontal[y * width + x]) lastOn = y;
                    if (y - lastOn <= radius) result[y * width + x] = true;
                }

                lastOn = int.MaxValue / 2;
                for (int y = height - 1; y >= 0; y--)
                {
                    if (horizontal[y * width + x]) lastOn = y;
                    if (lastOn - y <= radius) result[y * width + x] = true;
                }
            }

            return result;
        }

        private static int[] LabelMask(bool[] mask, int width, int height)
        {
            var labels = new int[mask.Length];
            for (int i = 0; i < labels.Length; i++) labels[i] = -1;
            var stack = new Stack<int>();
            int next = 0;
            for (int start = 0; start < mask.Length; start++)
            {
                if (!mask[start] || labels[start] >= 0)
                {
                    continue;
                }

                labels[start] = next;
                stack.Push(start);
                while (stack.Count > 0)
                {
                    int index = stack.Pop();
                    int x = index % width;
                    int y = index / width;
                    if (x > 0) Visit(index - 1);
                    if (x < width - 1) Visit(index + 1);
                    if (y > 0) Visit(index - width);
                    if (y < height - 1) Visit(index + width);
                }

                next++;
            }

            return labels;

            void Visit(int neighbour)
            {
                if (mask[neighbour] && labels[neighbour] < 0)
                {
                    labels[neighbour] = next;
                    stack.Push(neighbour);
                }
            }
        }

        // Aperçu du masque après suppression du fond, hors Assets (dossier Temp du projet).
        private static void WriteDebugPreview(Color32[] pixels, int width, int height, string profileName)
        {
            var preview = new Texture2D(width, height, TextureFormat.RGBA32, false);
            preview.SetPixels32(pixels);
            Directory.CreateDirectory("Temp/SpriteExtraction");
            File.WriteAllBytes($"Temp/SpriteExtraction/{profileName}.png", preview.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(preview);
        }

        // Ordre de lecture : rangées de haut en bas, puis gauche → droite (l'axe Y des textures monte).
        private static List<Group> OrderByRows(List<Group> groups, int rowTolerance)
        {
            groups.Sort((a, b) => b.Center.y.CompareTo(a.Center.y));
            var rows = new List<List<Group>>();
            foreach (Group group in groups)
            {
                List<Group> row = rows.Count > 0 ? rows[rows.Count - 1] : null;
                if (row == null || Mathf.Abs(row[0].Center.y - group.Center.y) > rowTolerance)
                {
                    row = new List<Group>();
                    rows.Add(row);
                }

                row.Add(group);
            }

            var ordered = new List<Group>();
            foreach (List<Group> row in rows)
            {
                row.Sort((a, b) => a.Center.x.CompareTo(b.Center.x));
                ordered.AddRange(row);
            }

            return ordered;
        }

        private static Vector2Int GetMaxSize(List<Group> groups)
        {
            var size = Vector2Int.zero;
            foreach (Group g in groups)
            {
                size.x = Math.Max(size.x, g.Bounds.width);
                size.y = Math.Max(size.y, g.Bounds.height);
            }

            return size;
        }

        private static Vector2 WriteSprite(Color32[] pixels, int[] labels, int sourceWidth, Group group, int padding,
            Vector2Int uniformSize, SpritePivotMode pivotMode, string assetPath)
        {
            int contentWidth = uniformSize.x > 0 ? uniformSize.x : group.Bounds.width;
            int contentHeight = uniformSize.y > 0 ? uniformSize.y : group.Bounds.height;
            int outWidth = contentWidth + padding * 2;
            int outHeight = contentHeight + padding * 2;

            // Centrage horizontal ; en mode cellule uniforme, les pieds restent alignés en bas.
            int offsetX = padding + (contentWidth - group.Bounds.width) / 2;
            int offsetY = padding;

            var members = new HashSet<int>(group.ComponentIds);
            var output = new Color32[outWidth * outHeight];
            for (int y = 0; y < group.Bounds.height; y++)
            {
                for (int x = 0; x < group.Bounds.width; x++)
                {
                    int sourceIndex = (group.Bounds.yMin + y) * sourceWidth + group.Bounds.xMin + x;
                    if (labels[sourceIndex] >= 0 && members.Contains(labels[sourceIndex]))
                    {
                        Color32 c = pixels[sourceIndex];
                        c.a = Opaque;
                        output[(offsetY + y) * outWidth + offsetX + x] = c;
                    }
                }
            }

            var texture = new Texture2D(outWidth, outHeight, TextureFormat.RGBA32, false);
            texture.SetPixels32(output);
            File.WriteAllBytes(assetPath, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);

            return pivotMode == SpritePivotMode.Center
                ? new Vector2(0.5f, 0.5f)
                : new Vector2(0.5f, (float)padding / outHeight);
        }

        private static void ApplyPivot(string assetPath, Vector2 pivot)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }
    }
}
