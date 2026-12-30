using UnityEngine;

namespace LastOne
{
    /// <summary>
    /// Adds a cinematic industrial presentation layer to the runtime arena.
    /// Attach beside ArenaGreyboxBuilder. All geometry is procedural and can
    /// later be replaced by authored meshes without changing gameplay systems.
    /// </summary>
    public sealed class CinematicArenaDressing : MonoBehaviour
    {
        [Header("Palette")]
        [SerializeField] private Color steel = new Color(0.055f, 0.085f, 0.12f);
        [SerializeField] private Color red = new Color(1f, 0.12f, 0.045f);
        [SerializeField] private Color blue = new Color(0.08f, 0.35f, 1f);
        [SerializeField] private Color warm = new Color(1f, 0.38f, 0.08f);

        [Header("Scale")]
        [SerializeField, Min(20f)] private float arenaRadius = 55f;
        [SerializeField, Range(12, 50)] private int competitorSpawnPads = 50;

        private Transform root;
        private Material steelMat;
        private Material redMat;
        private Material blueGlow;
        private Material warmGlow;

        private void Start() => Build();

        [ContextMenu("Build Cinematic Dressing")]
        public void Build()
        {
            Transform old = transform.Find("CinematicDressing");
            if (old != null)
            {
                if (Application.isPlaying) Destroy(old.gameObject);
                else DestroyImmediate(old.gameObject);
            }

            GameObject container = new GameObject("CinematicDressing");
            container.transform.SetParent(transform, false);
            root = container.transform;

            steelMat = MakeMaterial(steel, 0.82f, 0.28f, Color.black);
            redMat = MakeMaterial(new Color(0.16f, 0.025f, 0.025f), 0.65f, 0.3f, red * 0.25f);
            blueGlow = MakeMaterial(blue, 0.35f, 0.22f, blue * 2.5f);
            warmGlow = MakeMaterial(warm, 0.35f, 0.22f, warm * 2.2f);

            BuildConcentricArenaRings();
            BuildArenaMarkings();
            BuildCentralMonument();
            BuildTowerDetails();
            BuildPerimeterTrusses();
            BuildSpawnPads();
            BuildArenaLighting();
        }

        private void BuildConcentricArenaRings()
        {
            CreateRing(arenaRadius * 0.32f, 0.28f, 0.3f, steelMat, "Inner steel track");
            CreateRing(arenaRadius * 0.58f, 0.22f, 0.22f, blueGlow, "Blue energy track");
            CreateRing(arenaRadius * 0.82f, 0.3f, 0.18f, redMat, "Outer warning track");
            CreateRing(arenaRadius * 0.84f, 0.08f, 0.55f, warmGlow, "Outer luminous trim");

            for (int i = 0; i < 48; i++)
            {
                float a = i * Mathf.PI * 2f / 48f;
                Vector3 p = new Vector3(Mathf.Cos(a), 0.12f, Mathf.Sin(a)) * (arenaRadius * 0.72f);
                GameObject marker = CreatePrimitive(PrimitiveType.Cube, "Deck direction marker",
                    p, new Vector3(1.8f, 0.12f, 0.28f), i % 2 == 0 ? redMat : steelMat);
                marker.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
            }
        }

        private void BuildArenaMarkings()
        {
            // Radial lane dividers and numbered-sector style markers make the
            // playable surface read clearly from the third-person camera.
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI * 2f / 16f;
                Vector3 direction = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                GameObject lane = CreatePrimitive(PrimitiveType.Cube, "Radial deck lane",
                    direction * (arenaRadius * 0.56f) + Vector3.up * 0.075f,
                    new Vector3(0.12f, 0.035f, arenaRadius * 0.38f), i % 2 == 0 ? blueGlow : redMat);
                lane.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
            }

            for (int i = 0; i < 32; i++)
            {
                float a = i * Mathf.PI * 2f / 32f;
                Vector3 p = new Vector3(Mathf.Cos(a), 0.16f, Mathf.Sin(a)) * (arenaRadius * 0.63f);
                GameObject block = CreatePrimitive(PrimitiveType.Cube, "Outer deck hazard chevron",
                    p, new Vector3(1.25f, 0.08f, 0.42f), i % 2 == 0 ? warmGlow : steelMat);
                block.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
            }
        }

        private void BuildCentralMonument()
        {
            CreatePrimitive(PrimitiveType.Cylinder, "Monument foundation",
                new Vector3(0f, 1.1f, 0f), new Vector3(13f, 1.2f, 13f), steelMat);
            CreatePrimitive(PrimitiveType.Cylinder, "Monument upper ring",
                new Vector3(0f, 9.5f, 0f), new Vector3(16f, 0.45f, 16f), warmGlow);
            CreatePrimitive(PrimitiveType.Cylinder, "Monument crown ring",
                new Vector3(0f, 13.2f, 0f), new Vector3(19f, 0.28f, 19f), redMat);

            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 2f / 8f;
                Vector3 p = new Vector3(Mathf.Cos(a), 6.5f, Mathf.Sin(a)) * 6.2f;
                GameObject brace = CreatePrimitive(PrimitiveType.Cube, "Tower structural brace",
                    p, new Vector3(0.7f, 12f, 0.7f), steelMat);
                brace.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
                CreatePrimitive(PrimitiveType.Cube, "Tower illuminated panel",
                    p + Vector3.up * 1.5f, new Vector3(0.82f, 2.2f, 0.18f), i % 2 == 0 ? warmGlow : blueGlow);
            }
        }

        private void BuildTowerDetails()
        {
            // Layered armor ribs, access platforms and beacon fins give the
            // central tower a stronger industrial silhouette.
            for (int level = 0; level < 4; level++)
            {
                float y = 3f + level * 2.45f;
                CreateRing(7.1f + level * 0.35f, 0.22f, y, level % 2 == 0 ? steelMat : warmGlow,
                    "Tower armor collar " + level);
                for (int i = 0; i < 8; i++)
                {
                    float a = i * Mathf.PI * 2f / 8f;
                    Vector3 p = new Vector3(Mathf.Cos(a), y, Mathf.Sin(a)) * 7.5f;
                    GameObject rib = CreatePrimitive(PrimitiveType.Cube, "Tower armor rib",
                        p, new Vector3(0.34f, 1.6f, 0.48f), steelMat);
                    rib.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
                }
            }

            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
                Vector3 p = new Vector3(Mathf.Cos(a), 16.2f, Mathf.Sin(a)) * 10.2f;
                GameObject fin = CreatePrimitive(PrimitiveType.Cube, "Tower crown beacon fin",
                    p, new Vector3(0.5f, 5.2f, 0.7f), i % 2 == 0 ? redMat : blueGlow);
                fin.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
            }
        }

        private void BuildPerimeterTrusses()
        {
            const int count = 24;
            for (int i = 0; i < count; i++)
            {
                float a = i * Mathf.PI * 2f / count;
                Vector3 p = new Vector3(Mathf.Cos(a), 5.5f, Mathf.Sin(a)) * (arenaRadius * 0.94f);
                GameObject pylon = CreatePrimitive(PrimitiveType.Cylinder, "Perimeter floodlight pylon",
                    p, new Vector3(1.1f, 5.5f, 1.1f), steelMat);
                pylon.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);

                Vector3 lampPosition = p + Vector3.up * 3.1f;
                CreatePrimitive(PrimitiveType.Cube, "Pylon warning beacon",
                    lampPosition, new Vector3(1.4f, 0.22f, 0.22f), i % 2 == 0 ? redMat : blueGlow);
            }

            for (int y = 0; y < 2; y++)
                CreateRing(arenaRadius * (0.91f + y * 0.035f), 0.16f, 8f + y * 3f, steelMat, "Suspended perimeter truss");
        }

        private void BuildSpawnPads()
        {
            int count = Mathf.Max(12, competitorSpawnPads);
            float radius = arenaRadius * 0.76f;
            for (int i = 0; i < count; i++)
            {
                float a = i * Mathf.PI * 2f / count;
                Vector3 p = new Vector3(Mathf.Cos(a), 0.24f, Mathf.Sin(a)) * radius;
                GameObject pad = CreatePrimitive(PrimitiveType.Cylinder, "Player spawn pad " + (i + 1),
                    p, new Vector3(2.4f, 0.22f, 2.4f), steelMat);
                pad.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
                CreatePrimitive(PrimitiveType.Cylinder, "Spawn pad illuminated ring " + (i + 1),
                    p + Vector3.up * 0.17f, new Vector3(2.55f, 0.045f, 2.55f),
                    i % 2 == 0 ? redMat : blueGlow);
            }
        }

        private void BuildArenaLighting()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.16f, 0.22f, 0.32f);
            RenderSettings.ambientEquatorColor = new Color(0.07f, 0.09f, 0.13f);
            RenderSettings.ambientGroundColor = new Color(0.018f, 0.022f, 0.03f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.035f, 0.05f, 0.075f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0035f;

            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f;
                GameObject lightObject = new GameObject("Cinematic arena spotlight " + (i + 1));
                lightObject.transform.SetParent(root, false);
                lightObject.transform.position = new Vector3(Mathf.Cos(a) * 27f, 25f, Mathf.Sin(a) * 27f);
                lightObject.transform.rotation = Quaternion.LookRotation(
                    new Vector3(-lightObject.transform.position.x, -18f, -lightObject.transform.position.z));
                Light spot = lightObject.AddComponent<Light>();
                spot.type = LightType.Spot;
                spot.color = i % 2 == 0 ? new Color(0.25f, 0.48f, 1f) : new Color(1f, 0.35f, 0.12f);
                spot.intensity = 9500f;
                spot.range = 75f;
                spot.spotAngle = 62f;
                spot.shadows = LightShadows.Soft;
            }
        }

        private void CreateRing(float radius, float thickness, float height, Material material, string objectName)
        {
            GameObject ring = new GameObject(objectName);
            ring.transform.SetParent(root, false);
            ring.transform.localPosition = new Vector3(0f, height, 0f);
            var filter = ring.AddComponent<MeshFilter>();
            var renderer = ring.AddComponent<MeshRenderer>();
            filter.sharedMesh = BuildTorus(radius, thickness, 12, 128);
            renderer.sharedMaterial = material;
        }

        private static Mesh BuildTorus(float radius, float tube, int radialSegments, int tubularSegments)
        {
            var vertices = new Vector3[(radialSegments + 1) * (tubularSegments + 1)];
            var normals = new Vector3[vertices.Length];
            var uvs = new Vector2[vertices.Length];
            var triangles = new int[radialSegments * tubularSegments * 6];
            for (int j = 0; j <= radialSegments; j++)
            {
                float v = j / (float)radialSegments * Mathf.PI * 2f;
                for (int i = 0; i <= tubularSegments; i++)
                {
                    float u = i / (float)tubularSegments * Mathf.PI * 2f;
                    int index = j * (tubularSegments + 1) + i;
                    Vector3 normal = new Vector3(Mathf.Cos(u) * Mathf.Cos(v), Mathf.Sin(v), Mathf.Sin(u) * Mathf.Cos(v));
                    vertices[index] = new Vector3(radius * Mathf.Cos(u), 0f, radius * Mathf.Sin(u)) + normal * tube;
                    normals[index] = normal;
                    uvs[index] = new Vector2(i / (float)tubularSegments, j / (float)radialSegments);
                    if (j < radialSegments && i < tubularSegments)
                    {
                        int a = index, b = index + tubularSegments + 1;
                        int c = b + 1, d = index + 1;
                        int t = (j * tubularSegments + i) * 6;
                        triangles[t] = a; triangles[t + 1] = b; triangles[t + 2] = d;
                        triangles[t + 3] = b; triangles[t + 4] = c; triangles[t + 5] = d;
                    }
                }
            }
            var mesh = new Mesh { name = "Procedural arena torus" };
            mesh.vertices = vertices; mesh.normals = normals; mesh.uv = uvs; mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Material MakeMaterial(Color color, float metal, float rough, Color emission)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null)
            {
                Debug.LogError("LAST ONE: No compatible material shader found. Check URP package setup.");
                return null;
            }
            var material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metal);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 1f - rough);
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission);
            }
            return material;
        }

        private GameObject CreatePrimitive(PrimitiveType type, string objectName,
            Vector3 position, Vector3 scale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = objectName;
            go.transform.SetParent(root, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            if (material != null) go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }
    }
}