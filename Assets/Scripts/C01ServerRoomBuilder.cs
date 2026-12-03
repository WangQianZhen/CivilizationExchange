using System;
using System.Collections.Generic;
using UnityEngine;

namespace CivilizationExchange
{
    /// <summary>
    /// C01: runtime data-center prototype for all T08.2 room kinds.
    /// No scene changes, external assets or editor-only dependencies.
    /// +Z forward; entrances and exits remain compatible with T08.2.
    /// </summary>
    public static class C01ServerRoomBuilder
    {
        private static readonly Dictionary<string, Material> Materials =
            new Dictionary<string, Material>();

        private static readonly Color Metal = Hex("#263342");
        private static readonly Color Floor = Hex("#18232D");
        private static readonly Color Panel = Hex("#35485B");
        private static readonly Color Cabinet = Hex("#151E29");
        private static readonly Color Trim = Hex("#4A6275");
        private static readonly Color Cyan = Hex("#56B7D3");
        private static readonly Color Amber = Hex("#D6A45A");
        private static readonly Color Red = Hex("#B65A63");
        private static readonly Color Violet = Hex("#8F83BD");

        private static Color Hex(string code)
        {
            ColorUtility.TryParseHtmlString(code, out Color color);
            return color;
        }

        private static Material Mat(string key, Color color, bool emission = false)
        {
            if (Materials.TryGetValue(key, out Material existing) && existing != null)
                return existing;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material mat = new Material(shader) { name = "C01 " + key };
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            else if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.22f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.6f);
            if (emission)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 1.65f);
            }
            Materials[key] = mat;
            return mat;
        }

        private static GameObject Box(Transform parent, string name,
            Vector3 position, Vector3 scale, Material material,
            bool solid = true)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            if (!solid)
            {
                Collider collider = obj.GetComponent<Collider>();
                if (Application.isPlaying) UnityEngine.Object.Destroy(collider);
                else UnityEngine.Object.DestroyImmediate(collider);
            }
            return obj;
        }

        private static Transform Group(Transform parent, string name,
            Vector3 position)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position;
            return obj.transform;
        }

        private static void Wall(Transform parent, string name,
            float x1, float x2, float z, Material material)
        {
            if (x2 - x1 <= 0.02f) return;
            Box(parent, name, new Vector3((x1 + x2) * 0.5f, 1.45f, z),
                new Vector3(x2 - x1, 2.9f, 0.4f), material);
        }

        private static void CabinetUnit(Transform parent, string name,
            Vector3 point, float angle, bool solid, Vector3 sizeMultiplier)
        {
            Transform group = Group(parent, name, point);
            group.localRotation = Quaternion.Euler(0f, angle, 0f);
            group.localScale = sizeMultiplier;
            Material dark = Mat("Cabinet", Cabinet);
            Material edge = Mat("Cabinet trim", Trim);
            Material led = Mat("LED cyan", Cyan, true);
            Box(group, "Cabinet shell", new Vector3(0f, 1.0f, 0f),
                new Vector3(1.4f, 2f, 0.8f), dark, solid);
            Box(group, "Front face", new Vector3(0f, 1.05f, -0.43f),
                new Vector3(1.15f, 1.78f, 0.04f), edge, false);
            for (int i = 0; i < 5; i++)
            {
                Box(group, "Server slot " + i,
                    new Vector3(0f, 0.42f + i * 0.3f, -0.463f),
                    new Vector3(0.98f, 0.12f, 0.04f), dark, false);
                Box(group, "LED " + i,
                    new Vector3(-0.39f, 0.42f + i * 0.3f, -0.491f),
                    new Vector3(0.07f, 0.045f, 0.025f), led, false);
            }
        }

        /// <summary>
        /// Place oversized racks in randomized side zones rather than using
        /// four fixed coordinates. Open central lanes and door approaches
        /// remain clear for the existing direct-chase AI.
        /// </summary>
        private static void AddAsymmetricRacks(Transform parent,
            float roomSize, bool boss, int seed)
        {
            System.Random rng = new System.Random(seed);
            float h = roomSize * 0.5f;
            float xBand = h - 2.8f;
            // Side bays have enough depth and keep the south entry / north
            // door approaches empty. Each build receives a different seed.
            float[] zSlots = boss
                ? new[] { -h + 5.3f, -h + 9.0f, -1.0f, 3.0f, h - 4.2f }
                : new[] { -h + 4.7f, -3.2f, 1.0f, h - 4.4f };
            int count = boss ? 7 : 6;
            List<Vector2> used = new List<Vector2>();
            for (int i = 0; i < count; i++)
            {
                bool placed = false;
                for (int attempt = 0; attempt < 20 && !placed; attempt++)
                {
                    int side = rng.Next(0, 2) == 0 ? -1 : 1;
                    float zBase = zSlots[rng.Next(zSlots.Length)];
                    float x = side * (xBand + (float)(rng.NextDouble() * 0.8 - 0.4));
                    float z = zBase + (float)(rng.NextDouble() * 1.7 - 0.85);
                    Vector2 p = new Vector2(x, z);
                    bool safe = true;
                    foreach (Vector2 other in used)
                    {
                        if ((other - p).sqrMagnitude < 9.0f)
                        {
                            safe = false;
                            break;
                        }
                    }
                    if (!safe) continue;
                    used.Add(p);
                    float angle = (float)(rng.NextDouble() * 35.0 - 17.5);
                    Vector3 scale = new Vector3(
                        1.35f + (float)rng.NextDouble() * 0.45f,
                        1.16f + (float)rng.NextDouble() * 0.25f,
                        1.18f + (float)rng.NextDouble() * 0.37f);
                    CabinetUnit(parent, "Large Rack " + (i + 1),
                        new Vector3(x, 0f, z), angle, false, scale);
                    placed = true;
                }
                if (!placed)
                    Debug.LogWarning("[C02] Unable to place rack " + (i + 1) +
                        "; room intentionally preserves clear navigation.");
            }
        }

        private static void Terminal(Transform parent, bool eventRoom)
        {
            Material shell = Mat("Terminal", Metal);
            Material glow = eventRoom ? Mat("Amber screen", Amber, true)
                                      : Mat("Cyan screen", Cyan, true);
            Transform group = Group(parent, eventRoom ?
                "Event Terminal (C03 E-interaction later)" :
                "Tech Terminal (C03 E-interaction later)",
                new Vector3(0f, 0f, 0.4f));
            Box(group, "Console base", new Vector3(0f, 0.55f, 0f),
                new Vector3(2.4f, 1.1f, 1.3f), shell, false);
            Box(group, "Screen frame", new Vector3(0f, 1.45f, 0.27f),
                new Vector3(2.2f, 1.05f, 0.17f), shell, false);
            Box(group, "Emissive display", new Vector3(0f, 1.45f, 0.17f),
                new Vector3(1.93f, 0.79f, 0.04f), glow, false);
            Group(parent, "TerminalInteractPoint", new Vector3(0f, 0f, -1.3f));
        }

        private static void Light(Transform parent, string name, Vector3 point,
            Color color, float intensity, float range)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = point;
            Light source = obj.AddComponent<Light>();
            source.type = LightType.Point;
            source.color = color;
            source.intensity = intensity;
            source.range = range;
            source.shadows = LightShadows.None;
        }

        public static GameObject Build(string roomKind, float size, Transform parent,
            int? layoutSeed = null)
        {
            bool boss = roomKind == "Boss";
            bool tech = roomKind == "Tech";
            bool eventRoom = roomKind == "Event";
            float h = size * 0.5f;
            float doorX = size * 0.23f;
            float halfGap = 1.8f;

            GameObject root = new GameObject("C01 Data Center - " + roomKind);
            root.transform.SetParent(parent, false);
            Transform t = root.transform;

            Material floor = Mat("Raised metal floor", Floor);
            Material metal = Mat("Blue grey wall", Metal);
            Material trim = Mat("Steel blue trim", Trim);
            Material cyan = Mat("Guide cyan", Cyan, true);
            Material left = Mat("Green route light", Hex("#63B18B"), true);
            Material right = Mat("Blue route light", Hex("#7396D2"), true);
            Material locked = Mat("Door red", Red, true);

            Box(t, "Raised access floor", new Vector3(0f, -0.2f, 0f),
                new Vector3(size, 0.4f, size), floor);
            Box(t, "West wall", new Vector3(-h, 1.45f, 0f),
                new Vector3(0.4f, 2.9f, size), metal);
            Box(t, "East wall", new Vector3(h, 1.45f, 0f),
                new Vector3(0.4f, 2.9f, size), metal);
            Wall(t, "South west", -h, -2f, -h, metal);
            Wall(t, "South east", 2f, h, -h, metal);
            Wall(t, "North left", -h, -doorX - halfGap, h, metal);
            Wall(t, "North middle", -doorX + halfGap,
                doorX - halfGap, h, metal);
            Wall(t, "North right", doorX + halfGap, h, h, metal);

            // Short, decorative architectural lines (no physics obstacles).
            for (float x = -h + 2f; x < h - 1f; x += 4f)
                Box(t, "Floor seam " + x, new Vector3(x, 0.005f, 0f),
                    new Vector3(0.035f, 0.01f, size - 0.7f), trim, false);

            Box(t, "Entrance threshold", new Vector3(0f, 0.016f, -h + 0.5f),
                new Vector3(3.7f, 0.028f, 0.35f), cyan, false);
            Box(t, "Left path marker", new Vector3(-doorX, 0.02f, h - 1.8f),
                new Vector3(2.5f, 0.035f, 1.2f), left, false);
            Box(t, "Right path marker", new Vector3(doorX, 0.02f, h - 1.8f),
                new Vector3(2.5f, 0.035f, 1.2f), right, false);

            // These two names are used by T08.2 to lock/unlock doors.
            Box(t, "DoorBlockLeft", new Vector3(-doorX, 1.2f, h),
                new Vector3(3.6f, 2.4f, 0.5f), locked);
            Box(t, "DoorBlockRight", new Vector3(doorX, 1.2f, h),
                new Vector3(3.6f, 2.4f, 0.5f), locked);

            // Provide direct-child socket markers; no fallback warnings.
            Group(t, "Entrance", new Vector3(0f, 0f, -h));
            Group(t, "ExitLeft", new Vector3(-doorX, 0f, h));
            Group(t, "ExitRight", new Vector3(doorX, 0f, h));
            Group(t, "PlayerSpawn", new Vector3(0f, 1f, -h + 3f));
            Group(t, "EnemySpawnA", new Vector3(-3.2f, 1f, 1.8f));
            Group(t, "EnemySpawnB", new Vector3(3.2f, 1f, 3.6f));
            Group(t, "BossSpawn", new Vector3(0f, 1.5f, 2.3f));

            // Larger, randomized server cabinets remain decorative (no
            // collision) until a future obstacle-aware AI is implemented.
            int seed = layoutSeed ?? UnityEngine.Random.Range(1, int.MaxValue);
            AddAsymmetricRacks(t, size, boss, seed);
            if (boss)
            {
                // North core remains outside the central combat arena.
                Box(t, "Monumental core frame",
                    new Vector3(0f, 2f, h - 2.0f),
                    new Vector3(6.4f, 4f, 1.1f), metal, false);
                Box(t, "Central computation core",
                    new Vector3(0f, 2.25f, h - 2.65f),
                    new Vector3(3.1f, 3f, 0.22f),
                    Mat("Red computation core", Red, true), false);
                for(int i=0;i<5;i++)
                {
                    float x=-2.4f+i*1.2f;
                    Box(t,"Core luminous rail "+i,new Vector3(x,2.1f,h-2.84f),new Vector3(.12f,3.2f,.08f),Mat("Core cyan rail",Cyan,true),false);
                    Box(t,"Core foundation "+i,new Vector3(x,.32f,h-3.1f),new Vector3(.85f,.64f,1.3f),trim,false);
                }
                Light(t,"Core red light",new Vector3(0,3,h-4),Red,2f,9f);
            }
            if (tech || eventRoom)
            {
                Terminal(t,eventRoom);
                Material accentMat=eventRoom?Mat("Event amber rail",Amber,true):Mat("Tech green rail",Hex("#54CBB0"),true);
                for(int side=-1;side<=1;side+=2)
                    for(int i=0;i<3;i++)
                        Box(t,"Terminal perimeter rail "+side+" "+i,new Vector3(side*(3f+i*.7f),.025f,0),new Vector3(.12f,.04f,4f),accentMat,false);
            }
            if(!boss)Group(t,"CollectionSpawn",new Vector3(3.5f,1f,-3.5f));
            if(boss || (!tech&&!eventRoom))
                for(int i=0;i<(boss?4:6);i++)
                    Group(t,"B01Spawn"+i,new Vector3(boss?(i%2==0?-5f:5f):(i%3-1)*3.2f,1f,boss?(i<2?0f:5f):1.5f+(i/3)*3f));
            // Decorative architecture stays out of the collision path of the current AI.
            for(int side=-1;side<=1;side+=2)
                for(int i=0;i<3;i++)
                    Box(t,"Wall light strip "+side+" "+i,new Vector3(side*(h-.25f),2.4f,-h+4+i*(size-8)/2),new Vector3(.08f,.15f,2f),cyan,false);

            Color accent = eventRoom ? Amber : boss ? Red : tech ? Hex("#54CBB0") : Cyan;
            Light(t, "Low ambient practical light", new Vector3(0f, 3.0f, 0f),
                accent, 1.2f, boss ? 13f : 10f);
            Light(t, "Entry light", new Vector3(0f, 2.6f, -h + 3f),
                Cyan, 0.85f, 7f);
            return root;
        }
    }
}
