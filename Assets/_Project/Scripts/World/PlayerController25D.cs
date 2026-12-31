using Kibimori.Core;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Kibimori.World
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController25D : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 5.5f;
        [SerializeField] private float sprintMultiplier = 1.45f;
        [SerializeField] private float turnSpeed = 12f;
        [SerializeField] private float gravity = -18f;

        [Header("World Links (Auto-Found if Empty)")]
        [SerializeField] private IslandLayoutSO layout;

        private CharacterController controller;
        private InteractableAnchor[] anchors;
        private InteractableAnchor activeAnchor;

        private float verticalVelocity;
        private string toastMessage = "";
        private float toastTimer;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            controller.height = 1.6f;
            controller.radius = 0.35f;
            controller.center = new Vector3(0f, 0.8f, 0f);
            controller.stepOffset = 0.55f;

            EnsurePlaceholderVisual();
        }

        private void Start()
        {
            if (layout == null)
            {
                IslandBlockoutBuilder builder = FindAnyObjectByType<IslandBlockoutBuilder>();
                if (builder != null) layout = builder.Layout;
            }

            if (layout != null && layout.TryGetAnchor("player_spawn", out Vector3 spawnPos))
            {
                controller.enabled = false;
                transform.position = spawnPos + new Vector3(0f, 0.25f, 0f);
                controller.enabled = true;
            }

            RefreshAnchors();
        }

        private void Update()
        {
            HandleMovement();
            ScanNearestInteractable();
            HandleInteractionInput();

            if (toastTimer > 0f)
            {
                toastTimer -= Time.deltaTime;
                if (toastTimer <= 0f) toastMessage = "";
            }
        }

        public void RefreshAnchors()
        {
            anchors = FindObjectsByType<InteractableAnchor>();
        }

        private void HandleMovement()
        {
            Vector2 input = ReadMoveInput();
            bool sprinting = ReadSprintHeld();

            Vector3 moveDir = new Vector3(input.x, 0f, input.y);
            if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();

            float speed = walkSpeed * (sprinting ? sprintMultiplier : 1f);
            Vector3 horizontalStep = moveDir * (speed * Time.deltaTime);

            // Prevent stepping off the island or pier into deep ocean (slide smoothly along shoreline)
            Vector3 safeStep = Vector3.zero;
            if (Mathf.Abs(horizontalStep.x) > 0.0001f)
            {
                Vector3 probeX = transform.position + new Vector3(horizontalStep.x + Mathf.Sign(horizontalStep.x) * 0.25f, 0f, 0f);
                if (IsWalkableGround(probeX)) safeStep.x = horizontalStep.x;
            }

            if (Mathf.Abs(horizontalStep.z) > 0.0001f)
            {
                Vector3 probeZ = transform.position + new Vector3(safeStep.x, 0f, horizontalStep.z + Mathf.Sign(horizontalStep.z) * 0.25f);
                if (IsWalkableGround(probeZ)) safeStep.z = horizontalStep.z;
            }

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            else
                verticalVelocity += gravity * Time.deltaTime;

            Vector3 finalMove = safeStep + new Vector3(0f, verticalVelocity * Time.deltaTime, 0f);
            controller.Move(finalMove);

            if (moveDir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
            }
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
                if (hit.point.y > maxStepY) continue;
                if (hit.collider.gameObject.name == "Ocean") continue;

                return true;
            }

            return false;
        }

        private void ScanNearestInteractable()
        {
            if (anchors == null || anchors.Length == 0)
            {
                RefreshAnchors();
                if (anchors == null || anchors.Length == 0) return;
            }

            InteractableAnchor best = null;
            float bestDist = float.MaxValue;

            foreach (var anchor in anchors)
            {
                if (anchor == null || !anchor.gameObject.activeInHierarchy) continue;

                float dist = anchor.DistanceTo(transform.position);
                if (dist <= anchor.InteractRadius && dist < bestDist)
                {
                    bestDist = dist;
                    best = anchor;
                }
            }

            activeAnchor = best;
        }

        private void HandleInteractionInput()
        {
            if (activeAnchor == null || !ReadInteractPressed()) return;

            string msg = BuildInteractionResponse(activeAnchor);
            ShowToast(msg, 3.2f);
            Debug.Log($"[Interact] {activeAnchor.AnchorId}: {msg}");
        }

        private static string BuildInteractionResponse(InteractableAnchor anchor)
        {
            if (anchor.IsPlanned)
                return $"{anchor.DisplayLabel} — Under construction for a future Coastal Club update.";

            switch (anchor.AnchorId)
            {
                case "tidepool_bar":
                    var tide = GameBootstrap.Instance != null ? GameBootstrap.Instance.Clock.CurrentTide : TideState.Mid;
                    return tide == TideState.Low
                        ? "Low Tide! Tidepool Sandbar is exposed and ready for foraging."
                        : $"Tide is currently {tide}. Return at Low Tide to explore the sandbar.";
                case "aquatic_bell":
                    return "A brass diving bell shimmers beneath the pier waves... (Aquatic Reef hint!)";
                case "barge_dock":
                    return "Traveling Merchant Barge — Rotating island goods & Cargo Contracts (Phase 4).";
                case "home":
                    return "Your Cottage — Sleep, save progress, and view Archivist trophies here.";
                default:
                    return $"Opened {anchor.DisplayLabel} [{anchor.CategoryLabel}] — UI hookup coming next!";
            }
        }

        private void ShowToast(string message, float duration)
        {
            toastMessage = message;
            toastTimer = duration;
        }

        private void EnsurePlaceholderVisual()
        {
            if (transform.childCount > 0) return;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Visual_Body";
            Destroy(body.GetComponent<Collider>());
            body.transform.SetParent(transform, false);
            body.transform.localPosition = new Vector3(0f, 0.8f, 0f);
            body.transform.localScale = new Vector3(0.68f, 0.72f, 0.68f);
            ApplyColor(body, shader, new Color(0.24f, 0.42f, 0.68f));

            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Visual_Head";
            Destroy(head.GetComponent<Collider>());
            head.transform.SetParent(transform, false);
            head.transform.localPosition = new Vector3(0f, 1.52f, 0f);
            head.transform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
            ApplyColor(head, shader, new Color(0.95f, 0.82f, 0.68f));

            GameObject visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visor.name = "Visual_FacingMarker";
            Destroy(visor.GetComponent<Collider>());
            visor.transform.SetParent(transform, false);
            visor.transform.localPosition = new Vector3(0f, 1.55f, 0.24f);
            visor.transform.localScale = new Vector3(0.32f, 0.12f, 0.16f);
            ApplyColor(visor, shader, new Color(0.15f, 0.15f, 0.18f));
        }

        private static void ApplyColor(GameObject target, Shader shader, Color color)
        {
            Material mat = new Material(shader);
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            target.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static Vector2 ReadMoveInput()
        {
            float x = 0f;
            float y = 0f;

#if ENABLE_INPUT_SYSTEM
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
            }
#else
            x = Input.GetAxisRaw("Horizontal");
            y = Input.GetAxisRaw("Vertical");
#endif
            return new Vector2(x, y);
        }

        private static bool ReadSprintHeld()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard kb = Keyboard.current;
            return kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);
#else
            return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
#endif
        }

        private static bool ReadInteractPressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard kb = Keyboard.current;
            return kb != null && (kb.eKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame);
#else
            return Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space);
#endif
        }

        private void OnGUI()
        {
            float sw = Screen.width;
            float sh = Screen.height;

            if (activeAnchor != null)
            {
                string prompt = $"[E] {activeAnchor.DisplayLabel}  ({activeAnchor.CategoryLabel})";
                GUI.Box(new Rect((sw - 340f) * 0.5f, sh - 74f, 340f, 36f), prompt);
            }

            if (!string.IsNullOrEmpty(toastMessage))
            {
                GUI.Box(new Rect((sw - 540f) * 0.5f, sh - 122f, 540f, 38f), toastMessage);
            }
        }
    }
}