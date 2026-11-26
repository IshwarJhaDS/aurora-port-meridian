using UnityEngine;

namespace PhewaValley
{
    [CreateAssetMenu(menuName = "Aurora/World/Terrain Profile")]
    public class TerrainGenerator : ScriptableObject
    {
        public int seed = 271828;
        [Range(3, 8)] public int octaves = 5;
        [Min(.0001f)] public float scale = .006f;
        [Min(1)] public float peakHeight = 360f;
        [Range(1, 5)] public float ridgeSharpness = 2.2f;
        [Range(0, 1)] public float erosionSmoothing = .22f;
        [Min(0)] public float mountainStart = 250f;
        [Min(0)] public float treeLine = 230f;
        [Min(0)] public float snowLine = 360f;

        static TerrainGenerator cached;
        static bool searched;

        public static void ReloadProfile()
        {
            cached = Resources.Load<TerrainGenerator>("TerrainGenerator");
            searched = true;
        }

        public static float TreeLine => Profile ? Profile.treeLine : 230f;
        public static float SnowLine => Profile ? Profile.snowLine : 360f;

        static TerrainGenerator Profile
        {
            get
            {
                if (!searched) ReloadProfile();
                return cached;
            }
        }

        public static float AddMountains(float x, float z, float foothill, float roadMask)
        {
            var profile = Profile;
            float start = profile ? profile.mountainStart : 250f;
            float height = profile ? profile.peakHeight : 360f;
            float scale = profile ? profile.scale : .006f;
            int octaves = profile ? profile.octaves : 5;
            float sharpness = profile ? profile.ridgeSharpness : 2.2f;
            float smoothing = profile ? profile.erosionSmoothing : .22f;
            int seed = profile ? profile.seed : 271828;

            float mask = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(start, start + 95f, z));
            mask *= 1f - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(550f, 650f, z));
            if (mask <= 0 || roadMask <= 0) return foothill;

            float broad = Fractal(x, z, seed, scale * .42f, Mathf.Min(4, octaves), false);
            float ridged = Fractal(x, z, seed + 7919, scale, octaves, true);
            float detail = Mathf.Lerp(ridged, broad, .2f);
            float smoothed = Mathf.Lerp(detail, broad, smoothing);
            float peak = Mathf.Pow(Mathf.Clamp01(smoothed), sharpness);
            float spine = .72f + .28f * Mathf.PerlinNoise((x + seed * .17f) * scale * .33f, (z - seed * .11f) * scale * .33f);
            return foothill + peak * height * mask * roadMask * spine;
        }

        public static Color SurfaceColor(float height, float slope)
        {
            var profile = Profile;
            float treeLine = profile ? profile.treeLine : 230f;
            float snowLine = profile ? profile.snowLine : 360f;
            var grass = new Color(.25f, .32f, .18f);
            var forest = new Color(.16f, .25f, .14f);
            var rock = new Color(.43f, .39f, .33f);
            var snow = new Color(.82f, .84f, .82f);
            var color = Color.Lerp(grass, forest, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(10, treeLine, height)));
            color = Color.Lerp(color, rock, Mathf.Clamp01(slope * 1.45f + Mathf.InverseLerp(treeLine, snowLine, height) * .28f));
            return Color.Lerp(color, snow, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(snowLine, snowLine + 65, height)));
        }

        static float Fractal(float x, float z, int seed, float baseScale, int count, bool ridged)
        {
            float sum = 0, amplitude = .5f, total = 0, frequency = baseScale;
            for (int octave = 0; octave < count; octave++)
            {
                float ox = seed * .0131f + octave * 17.17f;
                float oz = seed * .0173f - octave * 29.31f;
                float noise = Mathf.PerlinNoise(x * frequency + ox, z * frequency + oz);
                float value = ridged ? Mathf.Pow(1f - Mathf.Abs(noise * 2f - 1f), 1.15f) : noise;
                sum += value * amplitude;
                total += amplitude;
                amplitude *= .5f;
                frequency *= 2f;
            }
            return total > 0 ? sum / total : 0;
        }

        void OnValidate()
        {
            octaves = Mathf.Clamp(octaves, 3, 8);
            scale = Mathf.Max(.0001f, scale);
            peakHeight = Mathf.Max(1f, peakHeight);
            ridgeSharpness = Mathf.Clamp(ridgeSharpness, 1f, 5f);
            erosionSmoothing = Mathf.Clamp01(erosionSmoothing);
            mountainStart = Mathf.Max(0, mountainStart);
            treeLine = Mathf.Max(0, treeLine);
            snowLine = Mathf.Max(treeLine, snowLine);
            cached = this;
            searched = true;
        }
    }
}
