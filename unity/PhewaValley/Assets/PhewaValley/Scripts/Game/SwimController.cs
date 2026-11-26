using UnityEngine;

namespace PhewaValley
{
    public class SwimController : MonoBehaviour
    {
        PlayerController player;
        WaterSample lastWater;
        bool swimming, diving;
        float breath = 18f;
        ParticleSystem splashes;
        AudioSource splashAudio;
        AudioClip splashClip;
        public float breathCapacity = 18f, normalSwimSpeed = 2.7f, sprintSwimSpeed = 4.8f;
        public float staminaDrain = 20f, staminaRecovery = 13f, currentMultiplier = 1f;
        public float buoyancyStrength = 2.6f, maximumBuoyancy = 2.8f;

        public bool IsSwimming => swimming;
        public bool IsDiving => swimming && diving;
        public float Breath => breath;
        public float StaminaCapacity => Game.Instance && Game.Instance.economy != null && Game.Instance.economy.Has("stamina") ? 150f : 100f;
        public float Stamina => Game.Instance ? Game.Instance.progress.swimStamina : 100f;

        public void Init(PlayerController player)
        {
            this.player = player;
            var effects = new GameObject("Swim Effects");
            effects.transform.SetParent(transform, false);
            splashes = effects.AddComponent<ParticleSystem>();
            var main = splashes.main;
            main.playOnAwake = false;
            main.startLifetime = .7f;
            main.startSpeed = 2.4f;
            main.startSize = .1f;
            main.startColor = new Color(.72f, .9f, 1f, .8f);
            main.maxParticles = 48;
            var emission = splashes.emission;
            emission.enabled = false;
            var shape = splashes.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = .45f;
            splashAudio = effects.AddComponent<AudioSource>();
            splashAudio.spatialBlend = .25f;
            splashAudio.playOnAwake = false;
            splashClip = CreateSplashClip();
        }

        public bool Tick(float dt, Transform camera, ref float vertical, ref Vector3 planar)
        {
            var body = player.body;
            Vector3 position = player.transform.position;
            bool hasWater = WaterSystem.TrySample(position, out var water);
            float chest = position.y + body.height * .55f;
            if (!swimming && (!hasWater || chest > water.surface + .05f)) return false;

            if (!swimming)
            {
                swimming = true;
                diving = false;
                breath = breathCapacity;
                vertical = 0;
                planar = Vector3.zero;
                Splash(position, water.surface);
                Game.Instance?.Notify($"Swimming in {water.name}. Space rises; Ctrl dives.", false);
            }
            if (hasWater) lastWater = water;
            else water = lastWater;

            bool submerged = position.y + body.height * .9f < water.surface - .1f;
            breath = submerged ? Mathf.Max(0, breath - dt) : Mathf.Min(breathCapacity, breath + dt * .7f);
            var G = Game.Instance;
            float staminaCapacity = StaminaCapacity;
            if (G && G.progress.swimStamina < staminaCapacity && !Input.GetKey(KeyCode.LeftShift))
                G.progress.swimStamina = Mathf.Min(staminaCapacity, G.progress.swimStamina + dt * staminaRecovery);

            if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl)) diving = !diving;
            if (breath <= 0) diving = false;

            float exitHeight = water.surface + .42f;
            if (!hasWater && (body.isGrounded || position.y > water.surface + .15f) || hasWater && chest > water.surface + .75f)
            {
                swimming = false;
                diving = false;
                vertical = -1f;
                planar *= .5f;
                Game.Instance?.Notify("Back on shore.", false);
                Splash(position, water.surface);
                return false;
            }

            Vector3 forward = Vector3.ProjectOnPlane(camera.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < .01f) forward = player.transform.forward;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            Vector3 direction = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
            if (diving)
            {
                if (Input.GetKey(KeyCode.Space)) direction += Vector3.up;
                if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) direction += Vector3.down;
            }
            else if (Input.GetKey(KeyCode.Space)) direction += Vector3.up * .55f;

            bool sprinting = Input.GetKey(KeyCode.LeftShift) && G && G.progress.swimStamina > 0;
            float speed = sprinting ? sprintSwimSpeed : normalSwimSpeed;
            if (sprinting) G.progress.swimStamina = Mathf.Max(0, G.progress.swimStamina - dt * staminaDrain);
            Vector3 target = direction.normalized * speed + water.current * currentMultiplier;
            planar = Vector3.MoveTowards(planar, new Vector3(target.x, 0, target.z), dt * 4f);

            float desiredFeet = water.surface - (diving ? body.height + .25f : .85f);
            float buoyancy = Mathf.Clamp((desiredFeet - position.y) * buoyancyStrength, -maximumBuoyancy, maximumBuoyancy);
            if (!diving && breath < 2f) buoyancy = Mathf.Max(buoyancy, 1.8f);
            vertical = Mathf.Lerp(vertical, buoyancy + direction.y * speed, Mathf.Clamp01(dt * 3f));
            player.MoveSwimming(planar + Vector3.up * vertical, dt);
            player.figure.Airborne = false;
            player.figure.Climbing = false;
            player.figure.ArmOut = direction.sqrMagnitude > .05f ? 16f : 0f;
            return true;
        }

        public void Reset()
        {
            swimming = diving = false;
            breath = breathCapacity;
        }

        void Splash(Vector3 position, float surface)
        {
            if (splashes)
            {
                splashes.transform.position = new Vector3(position.x, surface, position.z);
                splashes.Emit(18);
            }
            if (splashAudio && splashClip)
            {
                splashAudio.PlayOneShot(splashClip, .55f);
            }
        }

        static AudioClip CreateSplashClip()
        {
            const int rate = 22050;
            int count = rate / 2;
            var samples = new float[count];
            var random = new System.Random(231);
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float envelope = Mathf.Exp(-t * 12f);
                samples[i] = ((float)random.NextDouble() * 2f - 1f) * envelope * .35f;
            }
            var clip = AudioClip.Create("Procedural splash", count, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
