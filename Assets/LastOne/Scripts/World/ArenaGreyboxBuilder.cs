using UnityEngine;

namespace LastOne
{
    /// <summary>
    /// Creates a greybox industrial survival arena at runtime.
    /// Replace generated primitives with authored meshes/materials for final art.
    /// </summary>
    public sealed class ArenaGreyboxBuilder : MonoBehaviour
    {
        [Header("Arena")]
        [SerializeField, Min(20f)] private float arenaRadius = 55f;
        [SerializeField, Min(4f)] private float floorThickness = 2f;
        [SerializeField] private Material concrete;
        [SerializeField] private Material hazardYellow;
        [SerializeField] private Material darkMetal;

        [Header("Layout")]
        [SerializeField, Min(4)] private int obstacleCount = 12;
        [SerializeField] private int perimeterSegments = 20;

        private void Start()
        {
            Build();
        }

        [ContextMenu("Build Arena")]
        public void Build()
        {
            Transform root = transform.Find("GeneratedArena");
            if (root != null)
            {
                if (Application.isPlaying) Destroy(root.gameObject);
                else DestroyImmediate(root.gameObject);
            }

            GameObject group = new GameObject("GeneratedArena");
            group.transform.SetParent(transform, false);
            root = group.transform;

            CreatePrimitive(PrimitiveType.Cylinder, "Main concrete deck",
                new Vector3(0f, -floorThickness * .5f, 0f),
                new Vector3(arenaRadius * 2f, floorThickness * .5f, arenaRadius * 2f), concrete, root);

            CreatePerimeter(root);
            CreateCentralTower(root);
            CreateObstacles(root);
            CreatePlatforms(root);
        }

        private void CreatePerimeter(Transform root)
        {
            float segmentAngle = 360f / Mathf.Max(4, perimeterSegments);
            for (int i = 0; i < perimeterSegments; i++)
            {
                float angle = i * segmentAngle * Mathf.Deg2Rad;
                Vector3 p = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * (arenaRadius + 1.5f);
                GameObject wall = CreatePrimitive(PrimitiveType.Cube, "Perimeter barrier",
                    p + Vector3.up * 2f, new Vector3(5f, 4f, 1.2f), darkMetal, root);
                wall.transform.rotation = Quaternion.Euler(0f, i * segmentAngle, 0f);
                GameObject stripe = CreatePrimitive(PrimitiveType.Cube, "Warning stripe",
                    p + Vector3.up * 3.35f, new Vector3(5f, .18f, 1.25f), hazardYellow, root);
                stripe.transform.rotation = wall.transform.rotation;
            }
        }

        private void CreateCentralTower(Transform root)
        {
            CreatePrimitive(PrimitiveType.Cube, "Central industrial tower",
                new Vector3(0f, 7f, 0f), new Vector3(9f, 14f, 9f), darkMetal, root);
            for (int i = 0; i < 4; i++)
            {
                float a = i * 90f * Mathf.Deg2Rad;
                Vector3 p = new Vector3(Mathf.Sin(a), 1.1f, Mathf.Cos(a)) * 9f;
                GameObject ramp = CreatePrimitive(PrimitiveType.Cube, "Access ramp",
                    p + Vector3.up * 1.4f, new Vector3(5f, .55f, 13f), concrete, root);
                ramp.transform.rotation = Quaternion.Euler(-12f, i * 90f, 0f);
            }
        }

        private void CreateObstacles(Transform root)
        {
            for (int i = 0; i < obstacleCount; i++)
            {
                float angle = i * Mathf.PI * 2f / obstacleCount;
                float radius = arenaRadius * .58f;
                Vector3 p = new Vector3(Mathf.Cos(angle) * radius, 2.2f, Mathf.Sin(angle) * radius);

                GameObject baseBlock = CreatePrimitive(PrimitiveType.Cube, "Hazard base",
                    p, new Vector3(7f, 1.1f, 7f), darkMetal, root);
                baseBlock.transform.rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);

                GameObject arm = CreatePrimitive(PrimitiveType.Cube, "Rotating hazard arm",
                    p + Vector3.up * 1.35f, new Vector3(11f, .45f, .8f), hazardYellow, root);
                arm.AddComponent<RotatingHazardVisual>().Configure(i * 21f, 28f + (i % 3) * 8f);
            }
        }

        private void CreatePlatforms(Transform root)
        {
            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f * Mathf.Deg2Rad;
                Vector3 p = new Vector3(Mathf.Cos(angle) * 34f, 1.1f, Mathf.Sin(angle) * 34f);
                GameObject platform = CreatePrimitive(PrimitiveType.Cube, "Raised platform",
                    p, new Vector3(8f, 2.2f, 8f), concrete, root);
                platform.transform.rotation = Quaternion.Euler(0f, i * 45f, 0f);
            }
        }

        private static GameObject CreatePrimitive(PrimitiveType type, string objectName,
            Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = objectName;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            if (material != null) go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }
    }

    public sealed class RotatingHazardVisual : MonoBehaviour
    {
        private float phase;
        private float speed;

        public void Configure(float startPhase, float rotationSpeed)
        {
            phase = startPhase;
            speed = rotationSpeed;
        }

        private void Update()
        {
            transform.RotateAround(transform.parent.position, Vector3.up, speed * Time.deltaTime);
        }
    }
}
