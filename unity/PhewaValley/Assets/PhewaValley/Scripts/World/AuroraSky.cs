// The aurora over Cedar Lake: the "strange lights" of the town's legend, made real.
// A wide arc of sky across the northern horizon follows the camera and is drawn with the
// AuroraSky shader. It fades in after dark: always on nights while the main story is active,
// and on roughly one other night in three, so it stays special.
using UnityEngine;

namespace PhewaValley
{
    public class AuroraSky : MonoBehaviour
    {
        Material material; float intensity;
        const float Radius = 1500, Bottom = 160, Top = 980, ArcDegrees = 220;
        static readonly string[] Story = { "lights1", "lights2", "lights3", "lights4", "lights5" };

        /// <summary>How bright the aurora is right now (0..1); other systems can react to it.</summary>
        public static float Strength { get; private set; }

        public void Init()
        {
            var shader = Shader.Find("PhewaValley/AuroraSky");
            if (!shader) { Debug.LogWarning("[aurora] AuroraSky shader missing from the build"); enabled = false; return; }
            material = new Material(shader);
            var mesh = new Mesh { name = "Aurora arc" }; const int n = 96;
            var verts = new Vector3[(n + 1) * 2]; var uvs = new Vector2[verts.Length]; var tris = new int[n * 6];
            for (int i = 0; i <= n; i++)
            {
                float u = i / (float)n, a = (u - .5f) * ArcDegrees * Mathf.Deg2Rad; // centred on north (+z)
                var dir = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a));
                verts[i * 2] = dir * Radius + Vector3.up * Bottom; verts[i * 2 + 1] = dir * Radius * .92f + Vector3.up * Top; // leans in toward the top
                uvs[i * 2] = new Vector2(u, 0); uvs[i * 2 + 1] = new Vector2(u, 1);
                if (i < n) { int k = i * 6, b = i * 2; tris[k] = b; tris[k + 1] = b + 1; tris[k + 2] = b + 2; tris[k + 3] = b + 1; tris[k + 4] = b + 3; tris[k + 5] = b + 2; }
            }
            mesh.vertices = verts; mesh.uv = uvs; mesh.triangles = tris; mesh.bounds = new Bounds(Vector3.zero, Vector3.one * Radius * 3);
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = material;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
        }

        /// <summary>True on nights when the lights come out.</summary>
        static bool EventNight(Game G)
        {
            foreach (var id in Story) if (G.progress.Mission(id)?.status == "active") return true;
            return G.progress.day % 3 == 0 || ForceOn;
        }
        /// <summary>Smoke tests: show the aurora regardless of the calendar.</summary>
        public static bool ForceOn;

        void LateUpdate()
        {
            var G = Game.Instance; if (!material || !G || !G.Ready) return;
            var cam = Camera.main; if (cam) transform.position = new Vector3(cam.transform.position.x, 0, cam.transform.position.z);
            float target = G.dayNight.Night * (EventNight(G) ? 1 : 0) * (1 - Mathf.Clamp01(G.dayNight.Rain * 2));
            intensity = Mathf.MoveTowards(intensity, target, Time.deltaTime * (ForceOn ? 1 : .08f)); // a slow, natural fade
            Strength = intensity; material.SetFloat("_Intensity", intensity * 1.15f);
        }
    }
}
