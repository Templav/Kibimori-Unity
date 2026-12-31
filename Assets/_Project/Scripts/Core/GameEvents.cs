using System;
using Unity.Scripting.LifecycleManagement;

namespace Kibimori.Core
{
    public enum DayPhase { Dawn, Morning, Afternoon, Evening, Night }
    public enum TideState { Low, Mid, High }

    [AutoStaticsCleanup]
    public static partial class GameEvents
    {
        public static event Action<GameStateData> OnStateLoaded;
        public static event Action<int> OnCoinsChanged;
        public static event Action<int> OnDayChanged;
        public static event Action<float> OnTimeUpdated;
        public static event Action<DayPhase> OnDayPhaseChanged;
        public static event Action<TideState> OnTideChanged;

        public static void RaiseStateLoaded(GameStateData state) => OnStateLoaded?.Invoke(state);
        public static void RaiseCoinsChanged(int coins) => OnCoinsChanged?.Invoke(coins);
        public static void RaiseDayChanged(int day) => OnDayChanged?.Invoke(day);
        public static void RaiseTimeUpdated(float normalizedTime) => OnTimeUpdated?.Invoke(normalizedTime);
        public static void RaiseDayPhaseChanged(DayPhase phase) => OnDayPhaseChanged?.Invoke(phase);
        public static void RaiseTideChanged(TideState tide) => OnTideChanged?.Invoke(tide);
    }
}