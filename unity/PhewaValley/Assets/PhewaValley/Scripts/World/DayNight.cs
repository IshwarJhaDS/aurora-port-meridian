// Sun and moon, weather, sky, haze, street lamps and 2000s load shedding.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PhewaValley
{
    public class DayNight : MonoBehaviour
    {
        public Light sun, moon, fill; Light bounce; Material sky; readonly List<Light> lampLights = new List<Light>();
        WeatherSystem weather;
        ParticleSystem rainParticles;
        public float rainTarget, rainTimer;
        public float Wetness => weather?.Wetness ?? 0; public float Rain => weather?.Rain ?? 0;
        public float Cloudiness => weather?.Cloudiness ?? 0; public float Fog => weather?.Fog ?? 0;
        public ParticleSystem RainParticles => rainParticles; public WeatherSystem Weather => weather;
        public float Night { get; private set; }
        public bool PowerCut { get; private set; } public string PowerCutUntil { get; private set; }
        public string WeatherName => PowerCut ? "Load shedding · बत्ती गयो" : weather == null ? "Clear skies" : weather.Name;
        static readonly int NightId = Shader.PropertyToID("_PhewaNight"), PowerId = Shader.PropertyToID("_PhewaPower"), WetId = Shader.PropertyToID("_PhewaWet");

        public void Init()
        {
            var sunGo = new GameObject("Sun"); sunGo.transform.SetParent(transform, false);
            sun = sunGo.AddComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.shadowStrength = .8f; sun.shadowBias = .03f; sun.shadowNormalBias = .25f;
            var moonGo = new GameObject("Moon"); moonGo.transform.SetParent(transform, false);
            moon = moonGo.AddComponent<Light>(); moon.type = LightType.Directional; moon.shadows = LightShadows.Soft; moon.shadowStrength = .3f; moon.color = new Color(.55f, .66f, 1f);
            bounce = new GameObject("Soft environment fill").AddComponent<Light>(); bounce.transform.SetParent(transform, false);
            bounce.type = LightType.Directional; bounce.shadows = LightShadows.None;
            RenderSettings.sun = sun;
            var skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader) { sky = new Material(skyShader); sky.SetFloat("_AtmosphereThickness", 1f); sky.SetFloat("_SunSize", .05f); RenderSettings.skybox = sky; }
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            QualitySettings.shadowDistance = 140;
            Shader.SetGlobalFloat(PowerId, 1);
            for (int i = 0; i < 12; i++)
            {
                var l = new GameObject($"Lamp light {i}").AddComponent<Light>(); l.transform.SetParent(transform, false);
                l.type = LightType.Point; l.range = 21; l.color = new Color(1, .74f, .42f); l.shadows = LightShadows.None; l.enabled = false; lampLights.Add(l);
            }
            // Night "hero light", as open-world games do: a soft, shadowless fill from the camera side that keeps the
            // player and the people around them readable at night (dark clothes otherwise turn into silhouettes).
            fill = new GameObject("Night fill light").AddComponent<Light>(); fill.transform.SetParent(transform, false);
            fill.type = LightType.Point; fill.range = 11; fill.color = new Color(.78f, .86f, 1f); fill.shadows = LightShadows.None; fill.renderMode = LightRenderMode.ForcePixel; fill.enabled = false;
            var G = Game.Instance;
            weather = new WeatherSystem(G ? G.progress : new Progress());
            rainTarget = weather.RainTarget; rainTimer = weather.SecondsRemaining;
            var rainObject = new GameObject("Local rain"); rainObject.transform.SetParent(transform, false);
            rainParticles = rainObject.AddComponent<ParticleSystem>();
            var main = rainParticles.main; main.loop = true; main.playOnAwake = false; main.startLifetime = 1.25f; main.startSpeed = 18; main.startSize = .035f;
            main.startColor = new Color(.72f, .8f, .86f, .62f); main.maxParticles = 600; main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = rainParticles.emission; emission.rateOverTime = 0;
            var shape = rainParticles.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(20, .1f, 20);
            rainParticles.Play();
            Shader.SetGlobalFloat(WetId, Wetness);
        }

        /// <summary>The 2000s load-shedding roster: evenings rotate by day, some early mornings too.</summary>
        public static (bool on, string until) Schedule(int day, float minutes)
        {
            float h = minutes / 60f;
            (float from, float to) evening = day % 2 == 0 ? (18f, 20f) : (19f, 21f);
            if (h >= evening.from && h < evening.to) return (true, $"{(int)evening.to:00}:00");
            if (day % 3 == 0 && h >= 5 && h < 7) return (true, "07:00");
            return (false, null);
        }

        void OnDestroy()
        {
            if (sky) Destroy(sky);
        }

        public void Tick(float minutes, int day, Vector3 focus, IEnumerable<LampInfo> lamps, ICollection<string> damaged)
        {
            weather?.Tick(Time.deltaTime, day, minutes);
            rainTarget = weather?.RainTarget ?? 0; rainTimer = weather?.SecondsRemaining ?? 0;
            if (rainParticles)
            {
                var camera = Camera.main;
                rainParticles.transform.position = (camera ? camera.transform.position : focus) + Vector3.up * 9;
                var emission = rainParticles.emission; emission.rateOverTime = Rain * 360f;
                var main = rainParticles.main; main.startSpeed = Mathf.Lerp(0, 18, Rain);
            }
            float hour = minutes / 60f, angle = (hour - 6) / 24f * 360f; // 06:00 sunrise, 18:00 sunset
            sun.transform.rotation = Quaternion.Euler(angle, -30, 0); moon.transform.rotation = Quaternion.Euler(angle + 180, -10, 0);
            float elevation = Mathf.Sin(angle * Mathf.Deg2Rad); Night = Mathf.Clamp01((.15f - elevation) / .28f);
            (PowerCut, PowerCutUntil) = Schedule(day, minutes);
            float day01 = 1 - Night, cloud = Mathf.Max(Cloudiness, Rain * .6f), noon = Mathf.Clamp01(elevation * 1.6f);
            sun.intensity = Mathf.Lerp(0, 1.35f, day01) * (1 - cloud * .6f);
            sun.color = Color.Lerp(new Color(1, .78f, .58f), new Color(1, .98f, .94f), noon);
            sun.enabled = sun.intensity > .01f;
            // Moonlit, cool nights.
            moon.intensity = .65f * Night * (1 - cloud * .6f); moon.enabled = moon.intensity > .01f;
            var camT = Camera.main ? Camera.main.transform : null;
            bounce.intensity = Mathf.Lerp(.18f, .38f, Night);
            bounce.color = Color.Lerp(new Color(1f, .94f, .84f), new Color(.7f, .8f, 1f), Night);
            bounce.transform.rotation = camT ? Quaternion.Euler(30, camT.eulerAngles.y, 0) : Quaternion.Euler(30, 0, 0);
            fill.enabled = camT;
            if (fill.enabled)
            {
                var toCam = camT.position - focus; toCam.y = 0; toCam = toCam.sqrMagnitude > .01f ? toCam.normalized : Vector3.back;
                fill.transform.position = focus + Vector3.up * 1.9f + toCam * 1.5f; fill.intensity = Mathf.Lerp(.85f, 1.25f, Night);
                fill.color = Color.Lerp(new Color(.95f, .97f, 1f), new Color(.78f, .86f, 1f), Night);
            }
            if (sky) { sky.SetFloat("_Exposure", Mathf.Lerp(.65f, 1.3f, day01) * (1 - cloud * .45f)); sky.SetColor("_SkyTint", Color.Lerp(Color.Lerp(new Color(.35f, .42f, .7f), new Color(.5f, .56f, .65f), day01), new Color(.6f, .62f, .66f), cloud)); sky.SetColor("_GroundColor", Color.Lerp(new Color(.08f, .1f, .16f), new Color(.38f, .4f, .43f), day01)); }
            // Night ambient is a readable blue moonlight: faces and clothes stay visible, not pure silhouettes.
            RenderSettings.ambientSkyColor = Color.Lerp(new Color(.3f, .36f, .46f), new Color(.56f, .65f, .78f), day01) * (1 - cloud * .3f);
            RenderSettings.ambientEquatorColor = Color.Lerp(new Color(.26f, .31f, .4f), new Color(.45f, .49f, .55f), day01);
            RenderSettings.ambientGroundColor = Color.Lerp(new Color(.15f, .18f, .24f), new Color(.24f, .25f, .28f), day01);
            // Runtime glTF renderers need an up-to-date ambient probe as the sky changes.
            var ambient = new UnityEngine.Rendering.SphericalHarmonicsL2();
            ambient.AddAmbientLight(Color.Lerp(new Color(.16f, .2f, .27f), new Color(.32f, .35f, .39f), day01));
            ambient.AddDirectionalLight(Vector3.up, RenderSettings.ambientSkyColor, .5f);
            RenderSettings.ambientProbe = ambient;
            RenderSettings.fogColor = Color.Lerp(new Color(.12f, .17f, .24f), Color.Lerp(new Color(.69f, .77f, .85f), new Color(.72f, .76f, .8f), cloud), day01);
            // Weather (Ishwar's WeatherSystem) thickens the haze in rain and fog.
            RenderSettings.fogDensity = (day01 > .5f ? .0015f : .0013f) + Rain * .004f + Fog * .014f;
            Shader.SetGlobalFloat(NightId, Night); Shader.SetGlobalFloat(PowerId, PowerCut ? 0 : 1);
            Shader.SetGlobalFloat(WetId, Wetness);
            var near = PowerCut ? new List<LampInfo>() : lamps.Where(l => !damaged.Contains(l.id)).OrderBy(l => (l.position - focus).sqrMagnitude).Take(lampLights.Count).ToList();
            for (int i = 0; i < lampLights.Count; i++)
            {
                bool on = Night > .05f && i < near.Count; lampLights[i].enabled = on;
                if (on) { lampLights[i].transform.position = near[i].position + new Vector3(1, 5.4f, 0); lampLights[i].intensity = 2.8f * Night; }
            }
        }
    }
}
