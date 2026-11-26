// Gives runtime-loaded glTF characters a Unity Humanoid avatar so they can play motion-captured
// Humanoid clips (the Kevin Iglesias packs) through Mecanim retargeting. Tripo exports use either
// Mixamo bone names ("mixamorig:LeftArm") or Unreal mannequin names ("upperarm_l"); both are mapped.
// The skeleton's bind pose (a T-pose for Tripo rigs) is used as the avatar's reference pose.
using System.Collections.Generic;
using UnityEngine;

namespace PhewaValley
{
    public static class HumanoidAvatar
    {
        static readonly (HumanBodyBones bone, bool required, string[] names)[] Map =
        {
            (HumanBodyBones.Hips, true, new[] { "Hips", "pelvis" }),
            (HumanBodyBones.Spine, true, new[] { "Spine", "spine_01" }),
            (HumanBodyBones.Chest, false, new[] { "Spine1", "spine_02" }),
            (HumanBodyBones.UpperChest, false, new[] { "Spine2", "spine_04", "spine_03" }),
            (HumanBodyBones.Neck, false, new[] { "Neck", "neck_01" }),
            (HumanBodyBones.Head, true, new[] { "Head", "head" }),
            (HumanBodyBones.LeftShoulder, false, new[] { "LeftShoulder", "clavicle_l" }),
            (HumanBodyBones.LeftUpperArm, true, new[] { "LeftArm", "upperarm_l" }),
            (HumanBodyBones.LeftLowerArm, true, new[] { "LeftForeArm", "lowerarm_l" }),
            (HumanBodyBones.LeftHand, true, new[] { "LeftHand", "hand_l" }),
            (HumanBodyBones.RightShoulder, false, new[] { "RightShoulder", "clavicle_r" }),
            (HumanBodyBones.RightUpperArm, true, new[] { "RightArm", "upperarm_r" }),
            (HumanBodyBones.RightLowerArm, true, new[] { "RightForeArm", "lowerarm_r" }),
            (HumanBodyBones.RightHand, true, new[] { "RightHand", "hand_r" }),
            (HumanBodyBones.LeftUpperLeg, true, new[] { "LeftUpLeg", "thigh_l" }),
            (HumanBodyBones.LeftLowerLeg, true, new[] { "LeftLeg", "calf_l" }),
            (HumanBodyBones.LeftFoot, true, new[] { "LeftFoot", "foot_l" }),
            (HumanBodyBones.LeftToes, false, new[] { "LeftToeBase", "ball_l" }),
            (HumanBodyBones.RightUpperLeg, true, new[] { "RightUpLeg", "thigh_r" }),
            (HumanBodyBones.RightLowerLeg, true, new[] { "RightLeg", "calf_r" }),
            (HumanBodyBones.RightFoot, true, new[] { "RightFoot", "foot_r" }),
            (HumanBodyBones.RightToes, false, new[] { "RightToeBase", "ball_r" }),
        };

        // Tripo character ids that should move like the female clip set.
        static readonly HashSet<string> Female = new HashSet<string> { "mira", "anika", "tess", "juno", "resident_f" };

        static RuntimeAnimatorController male, female; static bool loaded;
        /// <summary>True when the Kevin Iglesias controllers were built into this game.</summary>
        public static bool Available { get { Load(); return male || female; } }
        static void Load()
        {
            if (loaded) return; loaded = true;
            male = Resources.Load<RuntimeAnimatorController>("KevinHumanoid_M"); female = Resources.Load<RuntimeAnimatorController>("KevinHumanoid_F");
        }

        /// <summary>Builds a Humanoid avatar for the skeleton under <paramref name="root"/>, or null if the bones are not recognised.</summary>
        public static Avatar Build(Transform root)
        {
            var all = root.GetComponentsInChildren<Transform>(true);
            Transform Find(string[] names)
            {
                foreach (var n in names) foreach (var t in all) { var s = t.name; int c = s.LastIndexOf(':'); if ((c >= 0 ? s.Substring(c + 1) : s).Equals(n, System.StringComparison.OrdinalIgnoreCase)) return t; }
                return null;
            }
            var human = new List<HumanBone>(); var used = new HashSet<Transform>();
            foreach (var (bone, required, names) in Map)
            {
                var t = Find(names);
                if (t == null || used.Contains(t)) { if (required) return null; continue; }
                used.Add(t); human.Add(new HumanBone { boneName = t.name, humanName = HumanTrait.BoneName[(int)bone], limit = new HumanLimit { useDefaultValues = true } });
            }
            // Bone names must be unique for the avatar to resolve them.
            var names2 = new HashSet<string>(); foreach (var h in human) if (!names2.Add(h.boneName)) return null;
            var skeleton = new List<SkeletonBone>();
            foreach (var t in all) skeleton.Add(new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale });
            var description = new HumanDescription
            {
                human = human.ToArray(), skeleton = skeleton.ToArray(),
                upperArmTwist = .5f, lowerArmTwist = .5f, upperLegTwist = .5f, lowerLegTwist = .5f, armStretch = .05f, legStretch = .05f, feetSpacing = 0, hasTranslationDoF = false
            };
            var avatar = AvatarBuilder.BuildHumanAvatar(root.gameObject, description);
            if (avatar == null || !avatar.isValid || !avatar.isHuman) return null;
            avatar.name = root.name + " (humanoid)"; return avatar;
        }

        /// <summary>
        /// Adds an Animator playing the Kevin Iglesias motion capture to a character template.
        /// Returns false (and leaves the model untouched) when the controllers or bones are missing.
        /// </summary>
        public static bool TryAttach(Transform root, string id)
        {
            Load(); var controller = Female.Contains(id) ? female ?? male : male ?? female; if (!controller) return false;
            var avatar = Build(root); if (!avatar) return false;
            var animator = root.gameObject.AddComponent<Animator>();
            animator.avatar = avatar; animator.runtimeAnimatorController = controller; animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms; // off-screen people cost almost nothing
            root.gameObject.AddComponent<HumanoidLook>();
            return true;
        }
    }

    /// <summary>Head and eyes follow a point (a conversation partner, the player walking by) through Mecanim IK.</summary>
    public class HumanoidLook : MonoBehaviour
    {
        public Vector3? Target; Animator animator; float weight;
        void Awake() => animator = GetComponent<Animator>();
        void OnAnimatorIK(int layer)
        {
            if (!animator) return;
            weight = Mathf.MoveTowards(weight, Target.HasValue ? 1 : 0, Time.deltaTime * 2);
            animator.SetLookAtWeight(weight * .9f, .2f, .85f, 1, .6f);
            if (Target.HasValue) animator.SetLookAtPosition(Target.Value);
        }
    }
}
