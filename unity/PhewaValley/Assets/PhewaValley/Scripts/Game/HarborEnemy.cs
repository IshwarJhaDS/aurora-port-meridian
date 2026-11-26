// A harbor guard for HarborCombat. It stands watch until it notices the player (close and in view,
// or once its start delay runs out), then closes in, telegraphs each strike with a wind-up the player
// can read and answer (guard, dodge, or hit first), and strikes through HarborCombat.ReceiveHit.
// Taking damage alerts it; at zero health it drops and stops counting as a threat.
using UnityEngine;

namespace PhewaValley
{
    public class HarborEnemy : MonoBehaviour
    {
        public Figure figure;
        public float Health { get; private set; }
        public float MaxHealth { get; private set; }
        public bool Alive => Health > 0;
        /// <summary>True once the guard has noticed the player (stealth takedowns only work before this).</summary>
        public bool Aware { get; private set; }
        /// <summary>True during the telegraphed wind-up before a strike.</summary>
        public bool WindingUp => windUp > 0;

        HarborCombat owner; float delay, windUp, cooldown, flinch, deadTime;
        const float SightRange = 9, StrikeRange = 1.7f, WindUpTime = .6f, Damage = 12, MoveSpeed = 2.4f;

        public void Init(HarborCombat owner, ModelLibrary models, float health, float delay)
        {
            this.owner = owner; this.delay = delay; Health = MaxHealth = health; cooldown = 1;
            figure = Figure.Create(transform, "resident_m", new Color(.18f, .2f, .24f), new Color(.5f, .33f, .22f), Color.black, null, models);
        }

        public void TakeDamage(float amount)
        {
            if (!Alive) return;
            Health = Mathf.Max(0, Health - amount); Aware = true; windUp = 0; flinch = .35f; cooldown = Mathf.Max(cooldown, .5f);
            if (Health > 0) { figure.Action("hit_to_side", 0, 1.25f, 1.6f, Act.WhileMoving); return; }
            figure.Speed = 0; figure.Combat = false; deadTime = 0;
            figure.Action("fall", .3f, 2.9f, 1.2f, Act.PinXZ | Act.NoPlant);
        }

        void Update()
        {
            var G = Game.Instance; if (!G || owner == null || !G.player) return;
            float dt = Time.deltaTime;
            if (!Alive) { deadTime += dt; return; }
            if (!owner.Simulating) { figure.Speed = 0; windUp = 0; return; }

            var player = G.player.transform.position; var to = player - transform.position; to.y = 0; float distance = to.magnitude;
            if (!Aware)
            {
                delay -= dt;
                bool seen = distance < SightRange && Vector3.Dot(transform.forward, to.normalized) > .3f &&
                            HarborCombat.ClearPath(transform.position + Vector3.up * 1.6f, player + Vector3.up * 1.4f, transform, G.player.transform);
                if (seen || delay <= 0) Aware = true; else { figure.Speed = 0; return; }
            }
            figure.Combat = true; // guard up once the fight is on

            if (distance > .1f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), dt * 6);
            flinch -= dt; cooldown -= dt;
            if (flinch > 0) { figure.Speed = 0; return; }

            if (windUp > 0)
            {
                windUp -= dt; figure.Speed = 0;
                if (windUp <= 0) { cooldown = 1.6f; if (distance < StrikeRange + .4f) owner.ReceiveHit(Damage, transform.position); }
                return;
            }
            if (distance > StrikeRange)
            {
                // Close the gap at a jog, stopping just short of the player.
                float step = Mathf.Min(MoveSpeed * dt, distance - StrikeRange * .9f);
                transform.position += to.normalized * Mathf.Max(0, step); figure.Speed = MoveSpeed;
            }
            else
            {
                figure.Speed = 0;
                if (cooldown <= 0) { windUp = WindUpTime; figure.Action("box_01", 0, 1.2f, 1.4f, Act.WhileMoving); }
            }
        }
    }
}
