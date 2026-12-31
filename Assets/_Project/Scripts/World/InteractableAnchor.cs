using UnityEngine;

namespace Kibimori.World
{
    public class InteractableAnchor : MonoBehaviour
    {
        [SerializeField] private string anchorId;
        [SerializeField] private string displayLabel;
        [SerializeField] private string categoryLabel;
        [SerializeField] private bool isPlanned;
        [SerializeField] private float interactRadius = 2.6f;

        private Collider cachedCollider;

        public string AnchorId => anchorId;
        public string DisplayLabel => displayLabel;
        public string CategoryLabel => categoryLabel;
        public bool IsPlanned => isPlanned;
        public float InteractRadius => interactRadius;

        private void Awake()
        {
            cachedCollider = GetComponent<Collider>();
        }

        public void Configure(string id, string label, string category, bool planned = false, float radius = 2.6f)
        {
            anchorId = id;
            displayLabel = label;
            categoryLabel = category;
            isPlanned = planned;
            interactRadius = radius;
            cachedCollider = GetComponent<Collider>();
        }

        public float DistanceTo(Vector3 worldPos)
        {
            if (cachedCollider == null) cachedCollider = GetComponent<Collider>();

            Vector3 closest = cachedCollider != null
                ? cachedCollider.ClosestPoint(worldPos)
                : transform.position;

            Vector2 a = new Vector2(closest.x, closest.z);
            Vector2 b = new Vector2(worldPos.x, worldPos.z);
            return Vector2.Distance(a, b);
        }
    }
}