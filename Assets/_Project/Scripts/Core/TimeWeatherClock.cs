using UnityEngine;

namespace Kibimori.Core
{
    public class TimeWeatherClock : MonoBehaviour
    {
        [Header("Clock Speed")]
        [Tooltip("Real-time seconds for one full 24-hour in-game day.")]
        [SerializeField] private float realSecondsPerGameDay = 180f;
        [SerializeField] private bool paused = false;

        [Header("Optional Scene Links (Auto-Detected if Empty)")]
        [SerializeField] private Light sunLight;
        [SerializeField] private Transform oceanTransform;
        [SerializeField] private float tideVerticalRange = 0.14f;

        public int CurrentDay { get; private set; } = 1;
        public float NormalizedTime { get; private set; } = 0.35f;
        public DayPhase CurrentPhase { get; private set; } = DayPhase.Morning;
        public TideState CurrentTide { get; private set; } = TideState.Mid;

        private float baseOceanY;
        private bool oceanBaseCaptured;
        private bool initialized;

        public string FormattedTime24h
        {
            get
            {
                int totalMinutes = Mathf.FloorToInt(NormalizedTime * 24f * 60f) % (24 * 60);
                int hours = totalMinutes / 60;
                int minutes = totalMinutes % 60;
                return $"{hours:00}:{minutes:00}";
            }
        }

        public void Initialize(int day, float normalizedTime)
        {
            CurrentDay = Mathf.Max(1, day);
            NormalizedTime = Mathf.Repeat(normalizedTime, 1f);
            AutoBindSceneReferences();

            CurrentPhase = EvaluatePhase(NormalizedTime);
            CurrentTide = EvaluateTide(NormalizedTime);
            initialized = true;

            ApplyVisuals();
            GameEvents.RaiseTimeUpdated(NormalizedTime);
            GameEvents.RaiseDayPhaseChanged(CurrentPhase);
            GameEvents.RaiseTideChanged(CurrentTide);
        }

        private void Start()
        {
            if (!initialized)
            {
                Initialize(CurrentDay, NormalizedTime);
            }
        }

        private void Update()
        {
            if (paused || realSecondsPerGameDay <= 0.1f) return;

            AdvanceNormalizedTime(Time.deltaTime / realSecondsPerGameDay);
        }

        public void AdvanceHours(float hours)
        {
            AdvanceNormalizedTime(hours / 24f);
        }

        public void SetPaused(bool isPaused) => paused = isPaused;

        private void AdvanceNormalizedTime(float delta)
        {
            NormalizedTime += delta;

            while (NormalizedTime >= 1f)
            {
                NormalizedTime -= 1f;
                CurrentDay++;
                GameEvents.RaiseDayChanged(CurrentDay);
            }

            DayPhase newPhase = EvaluatePhase(NormalizedTime);
            if (newPhase != CurrentPhase)
            {
                CurrentPhase = newPhase;
                GameEvents.RaiseDayPhaseChanged(CurrentPhase);
            }

            TideState newTide = EvaluateTide(NormalizedTime);
            if (newTide != CurrentTide)
            {
                CurrentTide = newTide;
                GameEvents.RaiseTideChanged(CurrentTide);
            }

            ApplyVisuals();
            GameEvents.RaiseTimeUpdated(NormalizedTime);
        }

        private void AutoBindSceneReferences()
        {
            if (sunLight == null)
            {
                Light[] lights = FindObjectsByType<Light>();
                foreach (var l in lights)
                {
                    if (l.type == LightType.Directional)
                    {
                        sunLight = l;
                        break;
                    }
                }
            }

            if (oceanTransform == null)
            {
                GameObject oceanObj = GameObject.Find("Ocean");
                if (oceanObj != null) oceanTransform = oceanObj.transform;
            }

            if (oceanTransform != null && !oceanBaseCaptured)
            {
                baseOceanY = oceanTransform.localPosition.y;
                oceanBaseCaptured = true;
            }
        }

        private void ApplyVisuals()
        {
            if (sunLight != null)
            {
                bool isDay = NormalizedTime >= 0.23f && NormalizedTime <= 0.77f;
                if (isDay)
                {
                    float t = Mathf.InverseLerp(0.23f, 0.77f, NormalizedTime);
                    float pitch = Mathf.Lerp(12f, 168f, t);
                    sunLight.transform.rotation = Quaternion.Euler(pitch, 35f, 0f);

                    float arc = Mathf.Sin(t * Mathf.PI);
                    sunLight.intensity = Mathf.Lerp(0.45f, 1.35f, arc);
                    sunLight.color = Color.Lerp(
                        new Color(1.0f, 0.68f, 0.42f),
                        new Color(1.0f, 0.96f, 0.88f),
                        arc
                    );
                }
                else
                {
                    sunLight.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
                    sunLight.intensity = 0.28f;
                    sunLight.color = new Color(0.48f, 0.62f, 0.92f);
                }
            }

            if (oceanTransform != null && oceanBaseCaptured)
            {
                float tideWave = Mathf.Sin(NormalizedTime * Mathf.PI * 4f);
                Vector3 pos = oceanTransform.localPosition;
                pos.y = baseOceanY + (tideWave * tideVerticalRange);
                oceanTransform.localPosition = pos;
            }
        }

        private static DayPhase EvaluatePhase(float t)
        {
            if (t >= 0.21f && t < 0.30f) return DayPhase.Dawn;
            if (t >= 0.30f && t < 0.50f) return DayPhase.Morning;
            if (t >= 0.50f && t < 0.72f) return DayPhase.Afternoon;
            if (t >= 0.72f && t < 0.84f) return DayPhase.Evening;
            return DayPhase.Night;
        }

        private static TideState EvaluateTide(float t)
        {
            float wave = Mathf.Sin(t * Mathf.PI * 4f);
            if (wave < -0.35f) return TideState.Low;
            if (wave > 0.35f) return TideState.High;
            return TideState.Mid;
        }
    }
}