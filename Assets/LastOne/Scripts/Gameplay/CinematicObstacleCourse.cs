using UnityEngine;

namespace LastOne
{
    /// <summary>
    /// Adds readable obstacle-course landmarks to the arena. These are local
    /// visual/gameplay prototypes; network authority and final collision tuning
    /// must be validated in a host/client build before release.
    /// </summary>
    public sealed class CinematicObstacleCourse : MonoBehaviour
    {
        [SerializeField, Min(20f)] private float arenaRadius = 55f;
        [SerializeField] private Material darkSteel;
        [SerializeField] private Material hazardOrange;
        [SerializeField] private Material energyBlue;

        private Transform root;

        private void Start() => Build();

        [ContextMenu("Build Cinematic Obstacle Course")]
        public void Build()
        {
            Transform previous = transform.Find("CinematicObstacleCourse");
            if (previous != null)
            {
                if (Application.isPlaying) Destroy(previous.gameObject);
                else DestroyImmediate(previous.gameObject);
            }

            root = new GameObject("CinematicObstacleCourse").transform;
            root.SetParent(transform, false);

            darkSteel = darkSteel != null ? darkSteel : MakeMaterial(new Color(.075f, .11f, .15f), .8f, .28f);
            hazardOrange = hazardOrange != null ? hazardOrange : MakeEmission(new Color(1f, .22f, .035f));
            energyBlue = energyBlue != null ? energyBlue : MakeEmission(new Color(.04f, .35f, 1f));

            BuildArenaSpotlightFrames();
            BuildSweepGate(new Vector3(-17f, 1.4f, -8f), 0f, 11f);
            BuildSweepGate(new Vector3(17f, 1.4f, 8f), 90f, 13f);
            BuildJumpLane(new Vector3(-22f, 0f, 17f));
            BuildCollapseBridge(new Vector3(20f, 0f, -19f));
            BuildSuspendedGate(new Vector3(0f, 0f, -arenaRadius * .55f));
            BuildSidePlatforms();
        }

        private void BuildSweepGate(Vector3 position, float yaw, float armLength)
        {
            GameObject baseBlock = Cube("Sweeper drive housing", position + Vector3.up * .65f,
                new Vector3(2.8f, 1.3f, 2.8f), darkSteel);
            baseBlock.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            Cube("Sweeper warning crown", position + Vector3.up * 1.34f,
                new Vector3(2.3f, .12f, 2.3f), hazardOrange);

            GameObject pivot = new GameObject("Rotating sweep arm");
            pivot.transform.SetParent(root, false);
            pivot.transform.position = position + Vector3.up * 1.8f;
            pivot.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            GameObject arm = Cube("Armored sweep beam", new Vector3(armLength * .5f, 0f, 0f),
                new Vector3(armLength, .48f, .72f), darkSteel, pivot.transform);
            BoxCollider collider = arm.GetComponent<BoxCollider>();
            collider.isTrigger = false;
            Cube("Sweeper luminous edge", new Vector3(armLength * .5f, .29f, -.39f),
                new Vector3(armLength * .92f, .09f, .08f), hazardOrange, pivot.transform);
            Cube("Orange impact head", new Vector3(armLength - .6f, .12f, 0f),
                new Vector3(1.1f, .9f, 1.15f), hazardOrange, pivot.transform);
            GameObject beacon = Cube("Sweeper end beacon", new Vector3(armLength - .55f, .72f, 0f),
                new Vector3(.28f, .18f, .28f), hazardOrange, pivot.transform);
            beacon.AddComponent<ObstacleBeaconPulse>();
            pivot.AddComponent<ObstacleSweepAnimator>().Configure(yaw, 38f);
        }

        private void BuildJumpLane(Vector3 origin)
        {
            for (int i = 0; i < 5; i++)
            {
                Vector3 p = origin + new Vector3(i * 5f, .35f + (i % 2) * .35f, 0f);
                GameObject platform = Cube("Jump lane platform " + (i + 1), p,
                    new Vector3(3.7f, .7f, 5.5f), darkSteel);
                platform.transform.rotation = Quaternion.Euler(0f, (i % 2 == 0 ? -7f : 7f), 0f);
                Cube("Jump lane luminous edge " + (i + 1), p + Vector3.up * .38f,
                    new Vector3(3.65f, .08f, .12f), i % 2 == 0 ? energyBlue : hazardOrange);
            }
            for (int i = 0; i < 3; i++)
            {
                Vector3 p = origin + new Vector3(8f + i * 5f, 2.8f, -3.2f);
                Cube("Overhead challenge beam", p, new Vector3(.45f, 5.6f, .45f), darkSteel);
            }
        }

        private void BuildCollapseBridge(Vector3 origin)
        {
            for (int i = 0; i < 7; i++)
            {
                Vector3 p = origin + new Vector3(0f, .25f, i * 3.2f);
                GameObject tile = Cube("Bridge tile " + (i + 1), p,
                    new Vector3(5.2f, .5f, 2.8f), darkSteel);
                tile.AddComponent<BridgeTileWarning>();
                Cube("Bridge tile hazard stripe", p + Vector3.up * .27f,
                    new Vector3(5.05f, .055f, .13f), hazardOrange);
            }
            for (int side = -1; side <= 1; side += 2)
                Cube("Bridge side rail", origin + new Vector3(side * 2.8f, 1.05f, 9.5f),
                    new Vector3(.22f, 1.5f, 22f), darkSteel);
        }

        private void BuildSuspendedGate(Vector3 position)
        {
            Cube("Gate left tower", position + new Vector3(-6f, 4f, 0f),
                new Vector3(1.2f, 8f, 1.2f), darkSteel);
            Cube("Gate right tower", position + new Vector3(6f, 4f, 0f),
                new Vector3(1.2f, 8f, 1.2f), darkSteel);
            GameObject lintel = Cube("Suspended gate lintel", position + Vector3.up * 7.5f,
                new Vector3(13f, .8f, 1.4f), darkSteel);
            Cube("Gate luminous warning bar", position + new Vector3(0f, 6.95f, -.1f),
                new Vector3(10f, .12f, .18f), hazardOrange);
            for (int i = 0; i < 5; i++)
            {
                GameObject hanging = Cube("Gate hanging obstacle " + (i + 1),
                    position + new Vector3(-4f + i * 2f, 5.5f, 0f),
                    new Vector3(.65f, 2.5f, .65f), i % 2 == 0 ? hazardOrange : darkSteel);
                hanging.AddComponent<ObstaclePendulumAnimator>().Configure(i * 55f, 24f);
            }
        }

        private void BuildArenaSpotlightFrames()
        {
            // Four monumental frames silhouette the arena and make the course
            // readable from the elevated spectator / overview camera.
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * .5f + Mathf.PI * .25f;
                Vector3 radial = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Vector3 center = radial * (arenaRadius * .88f) + Vector3.up * 8f;
                GameObject post = Cube("Arena truss upright", center,
                    new Vector3(1.1f, 16f, 1.1f), darkSteel);
                post.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
                GameObject crossbar = Cube("Arena truss crossbar", center + Vector3.up * 7.5f,
                    new Vector3(13f, .7f, .8f), darkSteel);
                crossbar.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
                GameObject lightStrip = Cube("Arena truss energy strip", center + Vector3.up * 7.08f,
                    new Vector3(10f, .12f, .12f), i % 2 == 0 ? energyBlue : hazardOrange);
                lightStrip.transform.rotation = crossbar.transform.rotation;
            }
        }

        private void BuildSidePlatforms()
        {
            for (int i = 0; i < 12; i++)
            {
                float angle = i * Mathf.PI * 2f / 12f;
                Vector3 p = new Vector3(Mathf.Cos(angle), .55f, Mathf.Sin(angle)) * (arenaRadius * .68f);
                GameObject step = Cube("Outer route stepping platform", p,
                    new Vector3(5.5f, 1f, 5.5f), darkSteel);
                step.transform.rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
                Cube("Outer route beacon", p + Vector3.up * .54f,
                    new Vector3(2.2f, .08f, .16f), i % 2 == 0 ? energyBlue : hazardOrange);
            }
        }

        private GameObject Cube(string name, Vector3 position, Vector3 scale, Material material, Transform parent = null)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent != null ? parent : root, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }

        private static Material MakeMaterial(Color color, float metallic, float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null)
            {
                Debug.LogError("LAST ONE: No compatible obstacle material shader found.");
                return null;
            }
            Material material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        private static Material MakeEmission(Color color)
        {
            Material material = MakeMaterial(color, .35f, .3f);
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 2f);
            }
            return material;
        }
    }

    public sealed class ObstacleSweepAnimator : MonoBehaviour
    {
        private float speed;
        public void Configure(float startAngle, float degreesPerSecond)
        {
            transform.rotation = Quaternion.Euler(0f, startAngle, 0f);
            speed = degreesPerSecond;
        }
        private void Update() => transform.Rotate(Vector3.up, speed * Time.deltaTime, Space.World);
    }

    public sealed class ObstaclePendulumAnimator : MonoBehaviour
    {
        private float phase;
        private float speed;
        private Quaternion home;
        public void Configure(float phaseDegrees, float degreesPerSecond)
        {
            phase = phaseDegrees * Mathf.Deg2Rad;
            speed = degreesPerSecond;
            home = transform.localRotation;
        }
        private void Update()
        {
            float angle = Mathf.Sin(Time.time * speed * Mathf.Deg2Rad + phase) * 32f;
            transform.localRotation = home * Quaternion.Euler(0f, 0f, angle);
        }
    }

    public sealed class ObstacleBeaconPulse : MonoBehaviour
    {
        private Renderer targetRenderer;
        private MaterialPropertyBlock block;
        private float phase;
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        private void Awake()
        {
            targetRenderer = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();
        }

        private void Update()
        {
            if (targetRenderer == null) return;
            phase += Time.deltaTime * 4f;
            float pulse = .35f + .65f * (.5f + .5f * Mathf.Sin(phase));
            targetRenderer.GetPropertyBlock(block);
            block.SetColor(EmissionColor, new Color(1f, .12f, .025f) * pulse * 3f);
            targetRenderer.SetPropertyBlock(block);
        }
    }

    public sealed class BridgeTileWarning : MonoBehaviour
    {
        private Renderer tileRenderer;
        private MaterialPropertyBlock block;
        private float phase;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private void Awake()
        {
            tileRenderer = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();
        }

        private void Update()
        {
            if (tileRenderer == null) return;
            phase += Time.deltaTime;
            float pulse = .5f + .5f * Mathf.Sin(phase * 3.2f);
            tileRenderer.GetPropertyBlock(block);
            Color color = Color.Lerp(new Color(.07f, .1f, .13f), new Color(.9f, .18f, .025f), pulse * .35f);
            block.SetColor(BaseColor, color);
            block.SetColor(ColorId, color);
            tileRenderer.SetPropertyBlock(block);
        }
    }
}