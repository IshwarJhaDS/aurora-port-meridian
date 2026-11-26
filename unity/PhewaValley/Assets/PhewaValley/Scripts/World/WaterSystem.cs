using System;
using UnityEngine;

namespace PhewaValley
{
    public struct WaterSample
    {
        public float surface;
        public float width;
        public Vector3 current;
        public string name;
    }

    public class WaterSystem : MonoBehaviour
    {
        static WaterSystem active;

        struct RiverPoint
        {
            public Vector3 position;
            public float width;

            public RiverPoint(float x, float y, float z, float width)
            {
                position = new Vector3(x, y, z);
                this.width = width;
            }
        }

        static readonly RiverPoint[][] Rivers =
        {
            new[]
            {
                new RiverPoint(-300, 204, 545, 9), new RiverPoint(-258, 174, 490, 8),
                new RiverPoint(-220, 135, 430, 7), new RiverPoint(-145, 92, 365, 6),
                new RiverPoint(-40, 50, 310, 5), new RiverPoint(120, 22, 270, 5),
                new RiverPoint(300, 7, 250, 6), new RiverPoint(436, 0, 250, 8)
            },
            new[]
            {
                new RiverPoint(285, 172, 545, 8), new RiverPoint(252, 132, 495, 7),
                new RiverPoint(190, 94, 440, 6), new RiverPoint(148, 57, 382, 5),
                new RiverPoint(180, 31, 332, 5), new RiverPoint(292, 10, 290, 6),
                new RiverPoint(436, 0, 275, 8)
            }
        };

        public float lakeLevel;
        public float lakeWest = 436f;
        public float lakeEast = 1046f;
        public float lakeMinZ = -660f;
        public float lakeMaxZ = 740f;

        AudioSource ambience;
        AudioLowPassFilter waterFilter, gameFilter;
        Camera watchedCamera;
        bool underwater;
        CameraClearFlags savedClearFlags;
        Color savedBackground;
        bool savedFog;
        Color savedFogColor;
        float savedFogDensity;
        DepthTextureMode savedDepthMode;

        public static float CarveRiver(float x, float z, float terrain)
        {
            Vector2 point = new Vector2(x, z);
            float result = terrain;
            foreach (var river in Rivers)
            {
                for (int i = 0; i < river.Length - 1; i++)
                {
                    var a = river[i];
                    var b = river[i + 1];
                    var from = new Vector2(a.position.x, a.position.z);
                    var to = new Vector2(b.position.x, b.position.z);
                    var segment = to - from;
                    float t = Mathf.Clamp01(Vector2.Dot(point - from, segment) / Mathf.Max(.001f, segment.sqrMagnitude));
                    float distance = Vector2.Distance(point, from + segment * t);
                    float width = Mathf.Lerp(a.width, b.width, t);
                    float influence = 1f - Mathf.SmoothStep(width * .18f, width * .72f, distance);
                    if (influence <= 0) continue;
                    float surface = Mathf.Lerp(a.position.y, b.position.y, t);
                    result = Mathf.Lerp(result, Mathf.Min(result, surface - 1.8f), influence);
                }
            }
            return result;
        }

        public static bool TrySample(Vector3 position, out WaterSample sample)
        {
            float west = active ? active.lakeWest : 436f;
            float east = active ? active.lakeEast : 1044f;
            float south = active ? active.lakeMinZ : -660f;
            float north = active ? active.lakeMaxZ : 740f;
            float level = active ? active.lakeLevel : 0f;
            if (position.x >= west && position.x <= east && position.z >= south && position.z <= north)
            {
                sample = new WaterSample { surface = level, width = east - west, current = Vector3.zero, name = "Cedar Lake" };
                return true;
            }

            Vector2 point = new Vector2(position.x, position.z);
            float best = float.MaxValue;
            sample = default;
            bool found = false;
            for (int r = 0; r < Rivers.Length; r++)
            {
                var river = Rivers[r];
                for (int i = 0; i < river.Length - 1; i++)
                {
                    var a = river[i];
                    var b = river[i + 1];
                    var from = new Vector2(a.position.x, a.position.z);
                    var to = new Vector2(b.position.x, b.position.z);
                    var segment = to - from;
                    float t = Mathf.Clamp01(Vector2.Dot(point - from, segment) / Mathf.Max(.001f, segment.sqrMagnitude));
                    var nearest = from + segment * t;
                    float distance = Vector2.Distance(point, nearest);
                    float width = Mathf.Lerp(a.width, b.width, t);
                    if (distance > width * .52f || distance >= best) continue;
                    var direction = segment.normalized;
                    sample = new WaterSample
                    {
                        surface = Mathf.Lerp(a.position.y, b.position.y, t),
                        width = width,
                        current = new Vector3(direction.x, 0, direction.y) * 1.1f,
                        name = r == 0 ? "Bluebonnet Run" : "Cedar Creek"
                    };
                    best = distance;
                    found = true;
                }
            }
            return found;
        }

        public void BuildRivers(Transform parent)
        {
            var mesh = new MeshBuilder();
            foreach (var river in Rivers)
            {
                for (int i = 0; i < river.Length - 1; i++)
                {
                    var a = river[i];
                    var b = river[i + 1];
                    var direction = b.position - a.position;
                    direction.y = 0;
                    var side = Vector3.Cross(Vector3.up, direction.normalized);
                    float halfA = a.width * .5f, halfB = b.width * .5f;
                    var aLeft = a.position - side * halfA;
                    var aRight = a.position + side * halfA;
                    var bRight = b.position + side * halfB;
                    var bLeft = b.position - side * halfB;
                    var centre = (a.position + b.position) * .5f;
                    mesh.Facing(centre + Vector3.down * 8, aLeft, aRight, bRight, bLeft, new Color(.035f, .22f, .31f), new Surface(.12f, .42f));
                }
            }

            var riverObject = new GameObject("Mountain Rivers");
            riverObject.transform.SetParent(parent, false);
            riverObject.AddComponent<MeshFilter>().sharedMesh = mesh.Build("River Network");
            riverObject.AddComponent<MeshRenderer>().sharedMaterial = Materials.Water;
        }

        void Awake()
        {
            active = this;
            var audioObject = new GameObject("Water Ambience");
            audioObject.transform.SetParent(transform, false);
            ambience = audioObject.AddComponent<AudioSource>();
            ambience.clip = CreateWaterLoop();
            ambience.loop = true;
            ambience.spatialBlend = 0;
            ambience.volume = 0;
            ambience.Play();
        }

        void LateUpdate()
        {
            var G = Game.Instance;
            var listener = G && G.player ? G.player.transform.position : Vector3.zero;
            bool nearWater = TrySample(listener, out var sample);
            float targetVolume = nearWater ? Mathf.Clamp01(1f - Mathf.Abs(listener.y - sample.surface) / 18f) * .28f : 0;
            if (ambience) ambience.volume = Mathf.MoveTowards(ambience.volume, targetVolume, Time.deltaTime * .4f);

            var camera = Camera.main;
            if (camera) camera.depthTextureMode |= DepthTextureMode.Depth;
            if (!camera || !TrySample(camera.transform.position, out sample))
            {
                SetUnderwater(false, null);
                return;
            }
            SetUnderwater(camera.transform.position.y < sample.surface, camera);
        }

        void SetUnderwater(bool value, Camera camera)
        {
            if (underwater == value && (!value || watchedCamera == camera)) return;
            if (underwater) RestoreCamera();
            underwater = value;
            if (!underwater || !camera) return;

            watchedCamera = camera;
            savedClearFlags = camera.clearFlags;
            savedBackground = camera.backgroundColor;
            savedFog = RenderSettings.fog;
            savedFogColor = RenderSettings.fogColor;
            savedFogDensity = RenderSettings.fogDensity;
            savedDepthMode = camera.depthTextureMode;
            camera.depthTextureMode |= DepthTextureMode.Depth;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.015f, .13f, .2f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.025f, .2f, .27f);
            RenderSettings.fogDensity = .035f;
            waterFilter = ambience.GetComponent<AudioLowPassFilter>();
            if (!waterFilter) waterFilter = ambience.gameObject.AddComponent<AudioLowPassFilter>();
            var game = Game.Instance;
            if (game && game.audioDirector)
            {
                gameFilter = game.audioDirector.GetComponent<AudioLowPassFilter>();
                if (!gameFilter) gameFilter = game.audioDirector.gameObject.AddComponent<AudioLowPassFilter>();
            }
            waterFilter.cutoffFrequency = 720;
            if (gameFilter) gameFilter.cutoffFrequency = 720;
        }

        void RestoreCamera()
        {
            if (watchedCamera)
            {
                watchedCamera.clearFlags = savedClearFlags;
                watchedCamera.backgroundColor = savedBackground;
                watchedCamera.depthTextureMode = savedDepthMode;
            }
            RenderSettings.fog = savedFog;
            RenderSettings.fogColor = savedFogColor;
            RenderSettings.fogDensity = savedFogDensity;
            if (waterFilter) waterFilter.cutoffFrequency = 22000;
            if (gameFilter) gameFilter.cutoffFrequency = 22000;
            waterFilter = gameFilter = null;
            underwater = false;
            watchedCamera = null;
        }

        void OnDisable()
        {
            if (underwater) RestoreCamera();
        }

        void OnDestroy()
        {
            if (active == this) active = null;
        }

        static AudioClip CreateWaterLoop()
        {
            const int rate = 22050, seconds = 3;
            int length = rate * seconds;
            var samples = new float[length];
            var random = new System.Random(8147);
            float filtered = 0;
            for (int i = 0; i < length; i++)
            {
                filtered = filtered * .92f + ((float)random.NextDouble() * 2f - 1f) * .08f;
                samples[i] = filtered * .14f;
            }
            var clip = AudioClip.Create("Procedural water ambience", length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
