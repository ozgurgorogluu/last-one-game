using Unity.Netcode;
using UnityEngine;

namespace LastOne
{
    /// <summary>
    /// Procedural placeholder art for a contestant. Attach to the network player
    /// prefab; replace the generated rig with authored character assets later.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public sealed class ContestantCharacterVisual : NetworkBehaviour
    {
        [SerializeField] private bool buildOnSpawn = true;
        [SerializeField] private float visualScale = 1f;

        private Transform visualRoot;
        private Transform leftArm;
        private Transform rightArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private Material suitMaterial;
        private float animationTime;

        public override void OnNetworkSpawn()
        {
            if (buildOnSpawn) Build();
        }

        [ContextMenu("Build Contestant Visual")]
        public void Build()
        {
            if (visualRoot != null)
            {
                if (Application.isPlaying) Destroy(visualRoot.gameObject);
                else DestroyImmediate(visualRoot.gameObject);
            }

            var rootObject = new GameObject("GeneratedContestantVisual");
            rootObject.transform.SetParent(transform, false);
            rootObject.transform.localScale = Vector3.one * visualScale;
            visualRoot = rootObject.transform;

            int paletteIndex = IsSpawned ? (int)(OwnerClientId % 8) : Mathf.Abs(GetInstanceID() % 8);
            Color[] palette =
            {
                new Color(0.06f, 0.32f, 0.62f), new Color(0.68f, 0.12f, 0.08f),
                new Color(0.08f, 0.42f, 0.28f), new Color(0.42f, 0.18f, 0.62f),
                new Color(0.82f, 0.36f, 0.06f), new Color(0.08f, 0.42f, 0.48f),
                new Color(0.62f, 0.62f, 0.66f), new Color(0.55f, 0.12f, 0.28f)
            };
            suitMaterial = MakeMaterial(palette[paletteIndex], 0.48f, 0.32f);
            Material dark = MakeMaterial(new Color(0.025f, 0.04f, 0.06f), 0.72f, 0.28f);
            Material metal = MakeMaterial(new Color(0.38f, 0.46f, 0.54f), 0.88f, 0.2f);
            Material glow = MakeMaterial(new Color(0.1f, 0.62f, 1f), 0.35f, 0.18f);
            SetEmission(glow, new Color(0.05f, 0.45f, 1f) * 1.8f);

            // Compact armored torso and waist.
            Part(PrimitiveType.Capsule, "Armored torso", new Vector3(0, 1.12f, 0), new Vector3(.72f, .62f, .43f), suitMaterial);
            Part(PrimitiveType.Cube, "Chest armor plate", new Vector3(0, 1.38f, -.365f), new Vector3(.48f, .34f, .09f), metal);
            Part(PrimitiveType.Cube, "Chest identity light", new Vector3(0, 1.38f, -.422f), new Vector3(.22f, .045f, .025f), glow);
            Part(PrimitiveType.Cylinder, "Utility belt", new Vector3(0, .76f, 0), new Vector3(.5f, .13f, .42f), dark);
            Part(PrimitiveType.Cube, "Backpack", new Vector3(0, 1.22f, .34f), new Vector3(.48f, .56f, .25f), dark);
            Part(PrimitiveType.Cube, "Backpack beacon", new Vector3(0, 1.34f, .49f), new Vector3(.16f, .12f, .035f), glow);

            // Helmet, sealed faceplate and side hardware.
            Part(PrimitiveType.Sphere, "Helmet", new Vector3(0, 1.98f, 0), new Vector3(.39f, .43f, .37f), metal);
            Part(PrimitiveType.Cube, "Dark faceplate", new Vector3(0, 1.98f, -.325f), new Vector3(.49f, .19f, .075f), dark);
            Part(PrimitiveType.Cube, "Visor reflection", new Vector3(0, 2.015f, -.37f), new Vector3(.32f, .035f, .018f), glow);
            Part(PrimitiveType.Cylinder, "Left helmet comms", new Vector3(-.4f, 1.98f, 0), new Vector3(.13f, .12f, .12f), suitMaterial);
            Part(PrimitiveType.Cylinder, "Right helmet comms", new Vector3(.4f, 1.98f, 0), new Vector3(.13f, .12f, .12f), suitMaterial);

            leftArm = LimbPivot("Left arm pivot", new Vector3(-.48f, 1.43f, 0));
            rightArm = LimbPivot("Right arm pivot", new Vector3(.48f, 1.43f, 0));
            LimbPart(leftArm, "Left armored arm", new Vector3(0, -.32f, 0), new Vector3(.22f, .43f, .23f), suitMaterial);
            LimbPart(rightArm, "Right armored arm", new Vector3(0, -.32f, 0), new Vector3(.22f, .43f, .23f), suitMaterial);
            LimbPart(leftArm, "Left shoulder guard", new Vector3(0, -.03f, 0), new Vector3(.34f, .2f, .3f), metal);
            LimbPart(rightArm, "Right shoulder guard", new Vector3(0, -.03f, 0), new Vector3(.34f, .2f, .3f), metal);
            LimbPart(leftArm, "Left forearm armor", new Vector3(0, -.48f, -.105f), new Vector3(.25f, .22f, .12f), metal);
            LimbPart(rightArm, "Right forearm armor", new Vector3(0, -.48f, -.105f), new Vector3(.25f, .22f, .12f), metal);
            LimbPart(leftArm, "Left glove", new Vector3(0, -.64f, 0), new Vector3(.2f, .17f, .21f), dark);
            LimbPart(rightArm, "Right glove", new Vector3(0, -.64f, 0), new Vector3(.2f, .17f, .21f), dark);

            leftLeg = LimbPivot("Left leg pivot", new Vector3(-.2f, .65f, 0));
            rightLeg = LimbPivot("Right leg pivot", new Vector3(.2f, .65f, 0));
            LimbPart(leftLeg, "Left leg armor", new Vector3(0, -.28f, 0), new Vector3(.24f, .43f, .27f), dark);
            LimbPart(rightLeg, "Right leg armor", new Vector3(0, -.28f, 0), new Vector3(.24f, .43f, .27f), dark);
            LimbPart(leftLeg, "Left knee guard", new Vector3(0, -.16f, -.145f), new Vector3(.25f, .2f, .12f), metal);
            LimbPart(rightLeg, "Right knee guard", new Vector3(0, -.16f, -.145f), new Vector3(.25f, .2f, .12f), metal);
            LimbPart(leftLeg, "Left boot", new Vector3(0, -.56f, -.07f), new Vector3(.27f, .16f, .4f), metal);
            LimbPart(rightLeg, "Right boot", new Vector3(0, -.56f, -.07f), new Vector3(.27f, .16f, .4f), metal);
            LimbPart(leftLeg, "Left boot sole", new Vector3(0, -.65f, -.09f), new Vector3(.29f, .07f, .43f), dark);
            LimbPart(rightLeg, "Right boot sole", new Vector3(0, -.65f, -.09f), new Vector3(.29f, .07f, .43f), dark);
            Part(PrimitiveType.Cube, "Left shoulder status light", new Vector3(-.61f, 1.49f, -.02f), new Vector3(.07f, .12f, .22f), glow);
            Part(PrimitiveType.Cube, "Right shoulder status light", new Vector3(.61f, 1.49f, -.02f), new Vector3(.07f, .12f, .22f), glow);
        }

        private void Update()
        {
            if (visualRoot == null) return;
            bool moving = false;
            if (IsOwner && MobileGameInput.Move.sqrMagnitude > .02f) moving = true;
#if ENABLE_INPUT_SYSTEM
            if (IsOwner && UnityEngine.InputSystem.Keyboard.current != null)
            {
                var k = UnityEngine.InputSystem.Keyboard.current;
                moving |= k.wKey.isPressed || k.aKey.isPressed || k.sKey.isPressed || k.dKey.isPressed ||
                          k.upArrowKey.isPressed || k.downArrowKey.isPressed || k.leftArrowKey.isPressed || k.rightArrowKey.isPressed;
            }
#endif
            animationTime += Time.deltaTime * (moving ? 10f : 2f);
            float swing = moving ? Mathf.Sin(animationTime) * 32f : Mathf.Sin(animationTime) * 2f;
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(swing, 0, 0);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(-swing, 0, 0);
            if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(-swing, 0, 0);
            if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(swing, 0, 0);
        }

        private Transform LimbPivot(string objectName, Vector3 localPosition)
        {
            var pivot = new GameObject(objectName).transform;
            pivot.SetParent(visualRoot, false);
            pivot.localPosition = localPosition;
            return pivot;
        }

        private void LimbPart(Transform parent, string objectName, Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            part.name = objectName;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            part.GetComponent<Renderer>().sharedMaterial = material;
        }

        private void Part(PrimitiveType type, string objectName, Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = objectName;
            part.transform.SetParent(visualRoot, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            part.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static Material MakeMaterial(Color color, float metallic, float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null)
            {
                Debug.LogError("LAST ONE: No compatible character material shader found.");
                return new Material(Shader.Find("Sprites/Default"));
            }
            Material material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        private static void SetEmission(Material material, Color emission)
        {
            if (!material.HasProperty("_EmissionColor")) return;
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
        }
    }
}