using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Kibimori.Core
{
    [AutoStaticsCleanup]
    [RequireComponent(typeof(TimeWeatherClock))]
    public partial class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }

        [Header("Debug")]
        [SerializeField] private bool showDebugOverlay = true;
        [SerializeField] private bool autoSaveOnQuit = true;

        public GameStateData State { get; private set; }
        public TimeWeatherClock Clock { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Clock = GetComponent<TimeWeatherClock>();

            State = SaveService.LoadOrCreate();
            Clock.Initialize(State.day, State.timeOfDayNormalized);

            GameEvents.OnDayChanged += HandleDayChanged;
            GameEvents.RaiseStateLoaded(State);
            GameEvents.RaiseCoinsChanged(State.coins);
        }

        private void OnDestroy()
        {
            GameEvents.OnDayChanged -= HandleDayChanged;
        }

        private void OnApplicationQuit()
        {
            if (autoSaveOnQuit) SaveNow();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && autoSaveOnQuit) SaveNow();
        }

        private void HandleDayChanged(int newDay)
        {
            State.day = newDay;
            SaveNow();
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            State.coins += amount;
            GameEvents.RaiseCoinsChanged(State.coins);
        }

        public bool TrySpendCoins(int amount)
        {
            if (amount <= 0 || State.coins < amount) return false;
            State.coins -= amount;
            GameEvents.RaiseCoinsChanged(State.coins);
            return true;
        }

        [ContextMenu("Save Now")]
        public void SaveNow()
        {
            if (State == null) return;
            if (Clock != null)
            {
                State.day = Clock.CurrentDay;
                State.timeOfDayNormalized = Clock.NormalizedTime;
            }
            SaveService.Save(State);
            Debug.Log($"[GameBootstrap] Saved Day {State.day} ({Clock?.FormattedTime24h}) | Coins: {State.coins}");
        }

        [ContextMenu("Debug: Add 50 Coins")]
        private void DebugAddCoins() => AddCoins(50);

        [ContextMenu("Debug: Advance 2 Hours")]
        private void DebugAdvanceTwoHours() => Clock?.AdvanceHours(2f);

        [ContextMenu("Debug: Reset Save to Fresh Day 1")]
        private void DebugResetSave()
        {
            State = new GameStateData();
            Clock?.Initialize(State.day, State.timeOfDayNormalized);
            SaveService.Save(State);
            GameEvents.RaiseStateLoaded(State);
            GameEvents.RaiseCoinsChanged(State.coins);
            Debug.Log("[GameBootstrap] Save reset to Day 1.");
        }

        private void OnGUI()
        {
            if (!showDebugOverlay || State == null || Clock == null) return;

            string petLabel = (State.pets != null && State.pets.Count > 0)
                ? $"{State.pets[0].petName} ({State.pets[0].behaviorMode})"
                : "None";

            GUI.Box(new Rect(14, 14, 270, 96), "Suncrest Isle — Core Runtime");
            GUI.Label(new Rect(26, 38, 250, 20), $"Day {Clock.CurrentDay}  |  {Clock.FormattedTime24h} ({Clock.CurrentPhase})");
            GUI.Label(new Rect(26, 58, 250, 20), $"Tide: {Clock.CurrentTide}   |   Charter Rank: {State.charterRank}");
            GUI.Label(new Rect(26, 78, 250, 20), $"Coins: {State.coins}   |   Pet: {petLabel}");
        }
    }
}   