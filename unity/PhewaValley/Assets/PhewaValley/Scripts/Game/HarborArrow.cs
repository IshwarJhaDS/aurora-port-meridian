// An arrow from Dhane's bow in HarborCombat: flies fast with a little drop, damages the first guard it
// passes close to, and sticks into walls and crates (then fades away).
using UnityEngine;

namespace PhewaValley
{
    public class HarborArrow : MonoBehaviour
    {
        HarborCombat owner; Vector3 velocity; float life = 2.5f; bool stuck;
        const float Speed = 34, Drop = 4, Damage = 30, HitRadius = .6f;

        public void Init(HarborCombat owner, Vector3 direction) { this.owner = owner; velocity = direction.normalized * Speed; }

        void Update()
        {
            float dt = Time.deltaTime; life -= dt;
            if (life <= 0 || owner == null) { Destroy(gameObject); return; }
            if (stuck) return;
            velocity += Vector3.down * Drop * dt;
            var from = transform.position; var step = velocity * dt;
            // Guards: the first living one the shaft passes close to.
            foreach (var enemy in owner.Enemies)
            {
                if (!enemy || !enemy.Alive) continue;
                var centre = enemy.transform.position + Vector3.up * 1.1f;
                float t = Mathf.Clamp01(Vector3.Dot(centre - from, step) / Mathf.Max(1e-6f, step.sqrMagnitude));
                if ((from + step * t - centre).sqrMagnitude < HitRadius * HitRadius) { enemy.TakeDamage(Damage); Destroy(gameObject); return; }
            }
            // Scenery: stick where it lands.
            if (Physics.Raycast(from, step.normalized, out var hit, step.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            { transform.position = hit.point; stuck = true; life = Mathf.Min(life, 2); return; }
            transform.position = from + step;
            if (velocity.sqrMagnitude > .01f) transform.rotation = Quaternion.LookRotation(velocity);
        }
    }
}
