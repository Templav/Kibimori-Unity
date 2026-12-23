using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kibimori.World
{
    public enum LandmarkCategory { Civic, Commerce, Homestead, Leisure, Harbor, Planned }

    [Serializable]
    public struct LandmarkSpec
    {
        public string id;
        public string label;
        public LandmarkCategory category;
        public Vector3 position;
        public Vector3 size;
        public bool planned;
    }

    [Serializable]
    public struct DistrictPlotSpec
    {
        public string id;
        public string label;
        public Vector3 position;
        public string[] features;
    }

    [Serializable]
    public struct NamedAnchorSpec
    {
        public string id;
        public string label;
        public Vector3 position;
    }

    [CreateAssetMenu(fileName = "SuncrestLayout", menuName = "Kibimori/Island Layout")]
    public class IslandLayoutSO : ScriptableObject
    {
        [Header("World Dimensions (40px Canvas = 1 Unity Meter)")]
        public Vector2 worldMeters = new Vector2(66f, 44f);
        public Vector2 beachSize = new Vector2(56f, 33f);
        public Vector2 meadowSize = new Vector2(50f, 28f);
        public Vector3 islandCenterOffset = new Vector3(0f, 0f, 1.5f);

        [Header("Landmarks & Districts")]
        public List<LandmarkSpec> landmarks = new List<LandmarkSpec>();
        public List<DistrictPlotSpec> districtPlots = new List<DistrictPlotSpec>();

        [Header("Harbor, Activity & Spawn Anchors")]
        public List<NamedAnchorSpec> anchors = new List<NamedAnchorSpec>();

        private void Reset()
        {
            PopulateDefaultSuncrestLayout();
        }

        [ContextMenu("Populate Default Suncrest Layout")]
        public void PopulateDefaultSuncrestLayout()
        {
            worldMeters = new Vector2(66f, 44f);
            beachSize = new Vector2(56f, 33f);
            meadowSize = new Vector2(50f, 28f);
            islandCenterOffset = new Vector3(0f, 0f, 1.5f);

            landmarks = new List<LandmarkSpec>
            {
                // NW Homestead & Farm
                new LandmarkSpec { id = "home",       label = "Cottage",          category = LandmarkCategory.Homestead, position = new Vector3(-16.0f, 0f,  9.5f),  size = new Vector3(4.2f, 2.6f, 3.2f) },
                new LandmarkSpec { id = "farm",       label = "Eco-Farm",         category = LandmarkCategory.Homestead, position = new Vector3(-19.5f, 0f,  1.0f),  size = new Vector3(5.0f, 1.2f, 3.6f) },
                new LandmarkSpec { id = "derby",      label = "Suncrest Downs",   category = LandmarkCategory.Leisure,   position = new Vector3(-18.5f, 0f, -8.5f),  size = new Vector3(6.2f, 2.0f, 4.0f) },

                // North Civic & Craft Spine
                new LandmarkSpec { id = "town_hall",  label = "Town Hall",        category = LandmarkCategory.Civic,     position = new Vector3( -3.5f, 0f, 10.5f),  size = new Vector3(5.2f, 3.4f, 3.6f) },
                new LandmarkSpec { id = "bulletin",   label = "Bulletin Board",   category = LandmarkCategory.Civic,     position = new Vector3(  2.8f, 0f,  9.6f),  size = new Vector3(2.2f, 2.0f, 1.2f) },
                new LandmarkSpec { id = "workshop",   label = "Timber Workshop",  category = LandmarkCategory.Commerce,  position = new Vector3( 13.5f, 0f,  9.5f),  size = new Vector3(4.6f, 2.6f, 3.4f) },

                // Mid Island & Commerce
                new LandmarkSpec { id = "bistro",     label = "Seaside Bistro",   category = LandmarkCategory.Commerce,  position = new Vector3( -9.0f, 0f,  1.5f),  size = new Vector3(4.4f, 2.6f, 3.2f) },
                new LandmarkSpec { id = "casino",     label = "Velvet Casino",    category = LandmarkCategory.Leisure,   position = new Vector3( -9.0f, 0f, -8.5f),  size = new Vector3(4.8f, 3.0f, 3.4f) },
                new LandmarkSpec { id = "market",     label = "Harbor Exchange",  category = LandmarkCategory.Commerce,  position = new Vector3(  6.5f, 0f, -6.5f),  size = new Vector3(4.8f, 2.6f, 3.2f) },

                // South Coast & Harbor
                new LandmarkSpec { id = "pier",       label = "Harbor Pier",      category = LandmarkCategory.Harbor,    position = new Vector3(  0.0f, 0f,-14.5f),  size = new Vector3(3.2f, 0.5f, 6.2f) },
                new LandmarkSpec { id = "lighthouse", label = "Lighthouse",       category = LandmarkCategory.Harbor,    position = new Vector3( 18.0f, 0f,-11.5f),  size = new Vector3(2.8f, 6.5f, 2.8f) },

                // East Planned Coastal Club
                new LandmarkSpec { id = "futsal",     label = "Futsal (Planned)", category = LandmarkCategory.Planned,   position = new Vector3( 21.0f, 0f,  0.5f),  size = new Vector3(5.0f, 0.6f, 3.6f), planned = true },
                new LandmarkSpec { id = "pool",       label = "Pool (Planned)",   category = LandmarkCategory.Planned,   position = new Vector3( 15.5f, 0f, -2.5f),  size = new Vector3(3.6f, 1.8f, 2.8f), planned = true },
                new LandmarkSpec { id = "golf",       label = "Golf (Planned)",   category = LandmarkCategory.Planned,   position = new Vector3( 21.0f, 0f, -6.5f),  size = new Vector3(5.0f, 0.6f, 3.4f), planned = true }
            };

            districtPlots = new List<DistrictPlotSpec>
            {
                new DistrictPlotSpec { id = "plot_north",   label = "Pine Ridge Plot",        position = new Vector3( -3.5f, 0f, 14.5f), features = new[] { "forest", "mountain" } },
                new DistrictPlotSpec { id = "plot_plaza_w", label = "West Plaza Plot",        position = new Vector3( -6.5f, 0f,  5.5f), features = new[] { "plaza", "forest" } },
                new DistrictPlotSpec { id = "plot_plaza_e", label = "East Plaza Plot",        position = new Vector3(  6.5f, 0f,  5.5f), features = new[] { "plaza", "sports" } },
                new DistrictPlotSpec { id = "plot_mines",   label = "Crystal Terrace Plot",   position = new Vector3( 19.5f, 0f, 11.0f), features = new[] { "mountain" } },
                new DistrictPlotSpec { id = "plot_harbor",  label = "Harbor Cove Plot",       position = new Vector3( -4.5f, 0f,-11.5f), features = new[] { "coast", "plaza" } },
                new DistrictPlotSpec { id = "plot_seaside", label = "Seaside Promenade Plot", position = new Vector3( 12.0f, 0f,-11.0f), features = new[] { "coast", "sports" } }
            };

            anchors = new List<NamedAnchorSpec>
            {
                new NamedAnchorSpec { id = "plaza_center",    label = "Town Plaza",          position = new Vector3(  0.0f, 0f,  3.5f) },
                new NamedAnchorSpec { id = "player_spawn",    label = "Player Spawn",        position = new Vector3(  0.0f, 0f,  2.0f) },
                new NamedAnchorSpec { id = "barge_dock",      label = "Merchant Barge Dock", position = new Vector3(  4.5f, 0f,-16.8f) },
                new NamedAnchorSpec { id = "tidepool_bar",    label = "Tidepool Sandbar",    position = new Vector3( -6.0f, 0f,-15.8f) },
                new NamedAnchorSpec { id = "aquatic_bell",    label = "Submerged Brass Bell",position = new Vector3(  0.0f, 0f,-18.2f) },
                new NamedAnchorSpec { id = "forest_zone",     label = "NW Timber Forest",    position = new Vector3(-20.0f, 0f, 10.0f) },
                new NamedAnchorSpec { id = "quarry_zone",     label = "NE Crystal Quarry",   position = new Vector3( 18.5f, 0f, 12.0f) }
            };
        }

        public bool TryGetLandmark(string id, out LandmarkSpec spec)
        {
            foreach (var lm in landmarks)
            {
                if (lm.id == id) { spec = lm; return true; }
            }
            spec = default;
            return false;
        }

        public bool TryGetAnchor(string id, out Vector3 position)
        {
            foreach (var a in anchors)
            {
                if (a.id == id) { position = a.position; return true; }
            }
            position = Vector3.zero;
            return false;
        }
    }
}
