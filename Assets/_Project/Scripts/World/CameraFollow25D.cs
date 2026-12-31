using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Kibimori.World
{
    public class CameraFollow25D : MonoBehaviour
    {
        [Header("Follow Target (Auto-Finds Player if Empty)")]
        [SerializeField] private Transform target;

        [Header("2.5D Framing & Zoom")]
        [SerializeField] private float pitchAngle = 42f;
        [SerializeField] private float distance = 18f;
        [SerializeField] private float minDistance = 9f;
        [SerializeField] private float maxDistance = 34f;
        [SerializeField] private float zoomStep = 2.5f;
        [SerializeField] private float followSmoothSpeed = 8f;

        [Header("Island Camera Bounds")]
        [SerializeField] private Vector2 clampX = new Vector2(-28f, 28f);
        [SerializeField] private Vector2 clampZ = new Vector2(-18f, 18f);

        private void Start()
        {
            if (target == null)
            {
                PlayerController25D player = FindAnyObjectByType<PlayerController25D>();
                if (player != null) target = player.transform;
            }

            SnapToTarget();
        }

        private void LateUpdate()
        {
            if (target == null) return;

            float scroll = ReadScrollInput();
            if (Mathf.Abs(scroll) > 0.01f)
            {
                distance = Mathf.Clamp(distance - Mathf.Sign(scroll) * zoomStep, minDistance, maxDistance);
            }

            Vector3 desiredPos = ComputeCameraPosition();
            transform.position = Vector3.Lerp(transform.position, desiredPos, followSmoothSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(pitchAngle, 0f, 0f);
        }

        private void SnapToTarget()
        {
            if (target == null) return;
            transform.position = ComputeCameraPosition();
            transform.rotation = Quaternion.Euler(pitchAngle, 0f, 0f);
        }

        private Vector3 ComputeCameraPosition()
        {
            float clampedX = Mathf.Clamp(target.position.x, clampX.x, clampX.y);
            float clampedZ = Mathf.Clamp(target.position.z, clampZ.x, clampZ.y);
            Vector3 focus = new Vector3(clampedX, 0.8f, clampedZ);

            float rad = pitchAngle * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(0f, Mathf.Sin(rad) * distance, -Mathf.Cos(rad) * distance);
            return focus + offset;
        }

        private static float ReadScrollInput()
        {
#if ENABLE_INPUT_SYSTEM
            Mouse mouse = Mouse.current;
            return mouse != null ? mouse.scroll.ReadValue().y : 0f;
#else
            return Input.mouseScrollDelta.y;
#endif
        }
    }
}