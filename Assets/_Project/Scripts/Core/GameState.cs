using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Kibimori.Core
{
    public enum PetBehaviorMode
    {
        FollowOwner = 0,
        RoamFreely = 1
    }

    [Serializable]
    public class PlayerCustomizationData
    {
        public string displayName = "Islander";
        public string hairStyle = "messy";
        public string outfit = "trench";
        public string hat = "headphones";
        public string eyewear = "none";
        public string backpack = "satchel";
        public bool transmogFashionOnly = false;
    }

    [Serializable]
    public class PetCompanionData
    {
        public string id = "pip";
        public string ownerId = "player";
        public string petName = "Pip";
        public string species = "cloud";
        public string markings = "rosy_blush";
        public string neckwear = "none";
        public PetBehaviorMode behaviorMode = PetBehaviorMode.FollowOwner;
        public float hunger = 80f;
        public float happiness = 85f;
    }

    [Serializable]
    public class GameStateData
    {
        public int saveVersion = 1;
        public int day = 1;
        public float timeOfDayNormalized = 0.35f; // 0..1
        public int coins = 150;
        public int charterRank = 1;
        public PlayerCustomizationData playerCustom = new PlayerCustomizationData();
        public List<PetCompanionData> pets = new List<PetCompanionData>
        {
            new PetCompanionData { id = "pip", ownerId = "player", petName = "Pip", behaviorMode = PetBehaviorMode.FollowOwner }
        };
    }

    public static class SaveService
    {
        private static string SavePath => Path.Combine(Application.persistentDataPath, "suncrest_isle_save.json");

        public static void Save(GameStateData state)
        {
            string json = JsonUtility.ToJson(state, true);
            File.WriteAllText(SavePath, json);
        }

        public static GameStateData LoadOrCreate()
        {
            if (!File.Exists(SavePath))
                return new GameStateData();

            try
            {
                string json = File.ReadAllText(SavePath);
                var data = JsonUtility.FromJson<GameStateData>(json);
                return data ?? new GameStateData();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveService] Failed to parse save, starting fresh: {ex.Message}");
                return new GameStateData();
            }
        }
    }
}
