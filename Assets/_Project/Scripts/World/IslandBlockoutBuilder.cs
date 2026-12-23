using UnityEngine;

namespace Kibimori.World
{
    public class IslandBlockoutBuilder : MonoBehaviour
    {
        [SerializeField] private IslandLayoutSO layout;
        [SerializeField] private bool rebuildOnStartIfEmpty = true;

        private const string ContainerName = "_GeneratedBlockout";

        private void Start()
        {
            if (rebuildOnStartIfEmpty && transform.Find(ContainerName) == null)
            {
                RebuildBlockout();
            }
        }

        [ContextMenu("Rebuild 2.5D Island Blockout")]
        public void RebuildBlockout()
        {
            if (layout == null)
            {
                Debug.LogError("[IslandBlockoutBuilder] Assign a SuncrestLayout asset first.");
                return;
            }

            if (layout.landmarks.Count == 0)
            {
                layout.PopulateDefaultSuncrestLayout();
            }

            Transform existing = transform.Find(ContainerName);
            if (existing != null)
            {
                if (Application.isPlaying) Destroy(existing.gameObject);
                else DestroyImmediate(existing.gameObject);
            }

            GameObject root = new GameObject(ContainerName);
            root.transform.SetParent(transform, false);

            // 1. Ocean, Beach, Meadow & Biomes
            SpawnBox(root.transform, "Ocean", new Vector3(0f, -0.45f, 0f), new Vector3(110f, 0.2f, 80f), new Color(0.16f, 0.48f, 0.65f));
            SpawnBox(root.transform, "BeachSand", layout.islandCenterOffset + new Vector3(0f, -0.22f, 0f), new Vector3(layout.beachSize.x, 0.25f, layout.beachSize.y), new Color(0.92f, 0.83f, 0.64f));
            SpawnBox(root.transform, "Meadow", layout.islandCenterOffset + new Vector3(0f, -0.08f, 0f), new Vector3(layout.meadowSize.x, 0.2f, layout.meadowSize.y), new Color(0.42f, 0.66f, 0.44f));

            // Forest & Quarry biome patches
            if (layout.TryGetAnchor("forest_zone", out Vector3 forestPos))
                SpawnBox(root.transform, "ForestPatch", forestPos + new Vector3(0f, 0.03f, 0f), new Vector3(12f, 0.05f, 12f), new Color(0.24f, 0.46f, 0.30f));
            if (layout.TryGetAnchor("quarry_zone", out Vector3 quarryPos))
                SpawnBox(root.transform, "QuarryPatch", quarryPos + new Vector3(0f, 0.03f, 0f), new Vector3(12f, 0.05f, 11f), new Color(0.46f, 0.50f, 0.55f));

            // Plaza, Tidepool Sandbar, Barge Dock & Submerged Bell
            if (layout.TryGetAnchor("plaza_center", out Vector3 plazaPos))
                SpawnBox(root.transform, "TownPlaza", plazaPos + new Vector3(0f, 0.04f, 0f), new Vector3(8.5f, 0.06f, 6.5f), new Color(0.78f, 0.74f, 0.66f));
            if (layout.TryGetAnchor("tidepool_bar", out Vector3 tidePos))
                SpawnBox(root.transform, "TidepoolSandbar", tidePos + new Vector3(0f, -0.18f, 0f), new Vector3(7.5f, 0.2f, 3.4f), new Color(0.86f, 0.79f, 0.58f));
            if (layout.TryGetAnchor("barge_dock", out Vector3 bargePos))
            {
                SpawnBox(root.transform, "MerchantBarge", bargePos + new Vector3(0f, 0.25f, 0f), new Vector3(4.6f, 0.9f, 2.2f), new Color(0.55f, 0.33f, 0.20f));
                SpawnLabel(root.transform, "Barge Dock", bargePos + new Vector3(0f, 1.4f, 0f));
            }
            if (layout.TryGetAnchor("aquatic_bell", out Vector3 bellPos))
                SpawnBox(root.transform, "AquaticBellEgg", bellPos + new Vector3(0f, -0.15f, 0f), new Vector3(0.8f, 0.8f, 0.8f), new Color(0.85f, 0.68f, 0.22f));

            // 2. Landmarks
            foreach (var lm in layout.landmarks)
            {
                Color col = lm.category switch
                {
                    LandmarkCategory.Civic     => new Color(0.84f, 0.80f, 0.72f),
                    LandmarkCategory.Commerce  => new Color(0.78f, 0.42f, 0.32f),
                    LandmarkCategory.Homestead => new Color(0.88f, 0.66f, 0.36f),
                    LandmarkCategory.Leisure   => new Color(0.56f, 0.36f, 0.68f),
                    LandmarkCategory.Harbor    => new Color(0.52f, 0.38f, 0.24f),
                    _                          => new Color(0.55f, 0.60f, 0.62f)
                };

                Vector3 pos = lm.position + new Vector3(0f, lm.size.y * 0.5f, 0f);
                SpawnBox(root.transform, $"LM_{lm.id}", pos, lm.size, col);
                SpawnLabel(root.transform, lm.label, lm.position + new Vector3(0f, lm.size.y + 0.9f, 0f));
            }

            // 3. District Plots
            foreach (var plot in layout.districtPlots)
            {
                SpawnBox(root.transform, $"Plot_{plot.id}", plot.position + new Vector3(0f, 0.06f, 0f), new Vector3(4.0f, 0.12f, 3.2f), new Color(0.72f, 0.68f, 0.50f));
                SpawnLabel(root.transform, plot.label, plot.position + new Vector3(0f, 0.9f, 0f));
            }
        }

        private static void SpawnBox(Transform parent, string name, Vector3 pos, Vector3 scale, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material mat = new Material(shader);
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void SpawnLabel(Transform parent, string text, Vector3 pos)
        {
            GameObject go = new GameObject($"Label_{text}");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(42f, 0f, 0f);

            TextMesh tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.characterSize = 0.22f;
            tm.fontSize = 36;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = Color.white;
        }
    }
}
