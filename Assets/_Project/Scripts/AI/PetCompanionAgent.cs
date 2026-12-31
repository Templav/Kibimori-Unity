using Kibimori.Core;
using Kibimori.World;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Kibimori.AI
{
    public class PetCompanionAgent : MonoBehaviour
    {
        [Header("Links (Auto-Found if Empty)")]
        [SerializeField] private Transform owner;
        [SerializeField] private IslandLayoutSO layout;

        [Header("Follow Settings")]
        [SerializeField] private float followStopDistance = 2.0f;
        [SerializeField] private float followSpeed = 4.6f;
        [SerializeField] private float catchUpSpeed = 6.8f;

        [Header("Roam Settings")]
        [SerializeField] private float roamRadius = 7.5f;
        [SerializeField] private float roamSpeed = 2.4f;
        [SerializeField] private float roamWaitMin = 1.5f;
        [SerializeField] private float roamWaitMax = 4.0f;

        [Header("Animation Feel")]
        [SerializeField] private float bobSpeed = 9f;
        [SerializeField] private float bobHeight = 0.08f;

        public PetBehaviorMode CurrentMode { get; private set; } = PetBehaviorMode.FollowOwner;

        private Vector3 roamOrigin;
        private Vector3 roamTarget;
        private float roamWaitTimer;
        private float baseVisualY;
        private Transform visualRoot;
        private PetCompanionData petData;

        private void Awake()
        {
            EnsurePlaceholderVisual();
        }

        private void Start()
        {
            if (owner == null)
            {
                PlayerController25D player = FindAnyObjectByType<PlayerController25D>();
                if (player != null) owner = player.transform;
            }

            if (layout == null)
            {
                IslandBlockoutBuilder builder = FindAnyObjectByType<IslandBlockoutBuilder>();
                if (builder != null) layout = builder.Layout;
            }

            if (GameBootstrap.Instance != null && GameBootstrap.Instance.State.pets.Count > 0)
            {
                petData = GameBootstrap.Instance.State.pets[0];
                CurrentMode = petData.behaviorMode;
            }

            if (owner != null)
            {
                transform.position = owner.position + new Vector3(-1.4f, 0f, -1.0f);
                roamOrigin = owner.position;
            }
            else if (layout != null && layout.TryGetAnchor("plaza_center", out Vector3 plaza))
            {
                transform.position = plaza;
                roamOrigin = plaza;
            }

            PickNewRoamTarget();
        }

        private void Update()
        {
            if (ReadTogglePressed())
            {
                ToggleBehaviorMode();
            }

            if (CurrentMode == PetBehaviorMode.FollowOwner)
            {
                UpdateFollow();
            }
            else
            {
                UpdateRoam();
            }
        }

        public void ToggleBehaviorMode()
        {
            CurrentMode = CurrentMode == PetBehaviorMode.FollowOwner
                ? PetBehaviorMode.RoamFreely
                : PetBehaviorMode.FollowOwner;

            if (petData != null)
            {
                petData.behaviorMode = CurrentMode;
                GameBootstrap.Instance?.SaveNow();
            }

            if (CurrentMode == PetBehaviorMode.RoamFreely)
            {
                roamOrigin = transform.position;
                PickNewRoamTarget();
            }

            Debug.Log($"[PetCompanionAgent] Pip mode switched to: {CurrentMode}");
        }

        private void UpdateFollow()
        {
            if (owner == null) return;

            Vector3 toOwner = owner.position - transform.position;
            toOwner.y = 0f;
            float dist = toOwner.magnitude;

            if (dist <= followStopDistance)
            {
                ApplyIdleBob();
                return;
            }

            float speed = dist > 5.0f ? catchUpSpeed : followSpeed;
            MoveToward(owner.position, speed);
        }

        private void UpdateRoam()
        {
            Vector3 toTarget = roamTarget - transform.position;
            toTarget.y = 0f;

            if (toTarget.magnitude < 0.6f)
            {
                ApplyIdleBob();
                roamWaitTimer -= Time.deltaTime;
                if (roamWaitTimer <= 0f)
                {
                    PickNewRoamTarget();
                }
                return;
            }

            MoveToward(roamTarget, roamSpeed);
        }

        private void MoveToward(Vector3 targetPos, float speed)
        {
            Vector3 dir = targetPos - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) return;

            dir.Normalize();
            Vector3 step = dir * (speed * Time.deltaTime);
            Vector3 nextPos = transform.position + step;

            if (IsWalkableGround(nextPos))
            {
                transform.position = nextPos;
                Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);
                ApplyWalkBob();
            }
            else if (CurrentMode == PetBehaviorMode.RoamFreely)
            {
                PickNewRoamTarget();
            }
        }

        private void PickNewRoamTarget()
        {
            for (int i = 0; i < 8; i++)
            {
                Vector2 offset = Random.insideUnitCircle * roamRadius;
                Vector3 candidate = roamOrigin + new Vector3(offset.x, 0f, offset.y);
                if (IsWalkableGround(candidate))
                {
                    roamTarget = candidate;
                    roamWaitTimer = Random.Range(roamWaitMin, roamWaitMax);
                    return;
                }
            }

            roamTarget = roamOrigin;
            roamWaitTimer = roamWaitMin;
        }

        private bool IsWalkableGround(Vector3 probePos)
        {
            Vector3 rayOrigin = new Vector3(probePos.x, transform.position.y + 1.8f, probePos.z);
            RaycastHit[] hits = Physics.RaycastAll(rayOrigin, Vector3.down, 4.5f);

            float maxStepY = transform.position.y + 0.65f;
            foreach (var hit in hits)
            {
                if (hit.collider == null || hit.collider.isTrigger) continue;
                if (hit.collider.transform.IsChildOf(transform)) continue;
                if (owner != null && hit.collider.transform.IsChildOf(owner)) continue;
                if (hit.point.y > maxStepY) continue;
                if (hit.collider.gameObject.name == "Ocean") continue;

                return true;
            }

            return false;
        }

        private void ApplyWalkBob()
        {
            if (visualRoot == null) return;
            Vector3 pos = visualRoot.localPosition;
            pos.y = baseVisualY + Mathf.Abs(Mathf.Sin(Time.time * bobSpeed)) * bobHeight;
            visualRoot.localPosition = pos;
        }

        private void ApplyIdleBob()
        {
            if (visualRoot == null) return;
            Vector3 pos = visualRoot.localPosition;
            pos.y = Mathf.Lerp(pos.y, baseVisualY, 8f * Time.deltaTime);
            visualRoot.localPosition = pos;
        }

        private void EnsurePlaceholderVisual()
        {
            if (transform.childCount > 0)
            {
                visualRoot = transform.GetChild(0);
                baseVisualY = visualRoot.localPosition.y;
                return;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            GameObject root = new GameObject("Visual_Pip");
            root.transform.SetParent(transform, false);
            visualRoot = root.transform;
            baseVisualY = 0f;

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            body.name = "Body";
            Destroy(body.GetComponent<Collider>());
            body.transform.SetParent(visualRoot, false);
            body.transform.localPosition = new Vector3(0f, 0.38f, 0f);
            body.transform.localScale = new Vector3(0.58f, 0.50f, 0.62f);
            ApplyColor(body, shader, new Color(0.96f, 0.94f, 0.90f));

            GameObject earL = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            earL.name = "EarL";
            Destroy(earL.GetComponent<Collider>());
            earL.transform.SetParent(visualRoot, false);
            earL.transform.localPosition = new Vector3(-0.18f, 0.62f, 0.08f);
            earL.transform.localScale = new Vector3(0.16f, 0.24f, 0.14f);
            ApplyColor(earL, shader, new Color(0.95f, 0.78f, 0.78f));

            GameObject earR = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            earR.name = "EarR";
            Destroy(earR.GetComponent<Collider>());
            earR.transform.SetParent(visualRoot, false);
            earR.transform.localPosition = new Vector3(0.18f, 0.62f, 0.08f);
            earR.transform.localScale = new Vector3(0.16f, 0.24f, 0.14f);
            ApplyColor(earR, shader, new Color(0.95f, 0.78f, 0.78f));
        }

        private static void ApplyColor(GameObject target, Shader shader, Color color)
        {
            Material mat = new Material(shader);
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            target.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static bool ReadTogglePressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard kb = Keyboard.current;
            return kb != null && kb.pKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.P);
#endif
        }

        private void OnGUI()
        {
            string label = $"[P] Pip: {CurrentMode}";
            GUI.Box(new Rect(14, 118, 270, 28), label);
        }
    }
}