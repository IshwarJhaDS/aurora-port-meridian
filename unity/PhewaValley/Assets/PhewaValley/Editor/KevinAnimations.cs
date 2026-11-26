// Kevin Iglesias animation packs (Human Basic Motions, Melee, Archer; Unity Asset Store, free):
//  · imports every HumanM@ / HumanF@ FBX in ThirdParty/KevinIglesias as a Humanoid clip named after
//    the part after '@' (e.g. "Walk01_Forward"), looping where it should, with root motion baked into
//    the pose so characters stay on their controllers;
//  · builds Resources/KevinHumanoid_M and _F animator controllers the game loads at runtime.
// The FBX files are not committed (the repository is public); without them nothing is generated
// and characters keep the procedural animator.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace PhewaValley.EditorTools
{
    public class KevinAnimationImport : AssetPostprocessor
    {
        public const string Folder = "Assets/PhewaValley/ThirdParty/KevinIglesias";

        static readonly string[] Looping = { "Idle01", "Idle02", "Idle03", "Idle04", "Walk01_Forward", "Walk01_Backward", "Run01_Forward", "Run01_Backward", "Sprint01_Forward",
            "CombatIdle01", "CombatIdle1H01", "CombatIdle2H01", "CombatIdlePolearm01", "BowIdle01", "BowIdle02", "Talk01", "BowShot01 - Hold", "WeaponHold2H01", "WeaponHoldPolearm01" };

        public static string ClipName(string path) { var file = Path.GetFileNameWithoutExtension(path); int at = file.IndexOf('@'); return at >= 0 ? file.Substring(at + 1) : file; }

        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(Folder)) return;
            var m = (ModelImporter)assetImporter;
            m.materialImportMode = ModelImporterMaterialImportMode.None;
            m.animationType = ModelImporterAnimationType.Human; m.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            m.importAnimation = true;
        }

        void OnPreprocessAnimation()
        {
            if (!assetPath.StartsWith(Folder)) return;
            var m = (ModelImporter)assetImporter; var clips = m.defaultClipAnimations; if (clips == null || clips.Length == 0) return;
            string name = ClipName(assetPath); bool loop = Looping.Contains(name);
            foreach (var c in clips)
            {
                c.name = name; c.loopTime = loop; c.loopPose = loop;
                // Bake root motion into the pose: the character controller moves the body.
                c.lockRootRotation = true; c.lockRootHeightY = true; c.lockRootPositionXZ = true;
                c.keepOriginalOrientation = true; c.keepOriginalPositionY = true; c.keepOriginalPositionXZ = true;
            }
            m.clipAnimations = clips;
        }
    }

    public static class KevinAnimations
    {
        public const string ControllerFolder = "Assets/PhewaValley/Resources";

        /// <summary>Builds the male and female controllers when the animation files are present (only if missing, unless forced).</summary>
        public static void Ensure(bool force = false)
        {
            if (!Directory.Exists(KevinAnimationImport.Folder)) return;
            foreach (var g in new[] { "M", "F" })
                if (force || !File.Exists($"{ControllerFolder}/KevinHumanoid_{g}.controller")) Build(g);
        }

        [MenuItem("Phewa Valley/Rebuild Kevin Iglesias animators")]
        static void Rebuild() => Ensure(true);

        static Dictionary<string, AnimationClip> Clips(string gender)
        {
            var map = new Dictionary<string, AnimationClip>();
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { KevinAnimationImport.Folder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!Path.GetFileName(path).StartsWith($"Human{gender}@")) continue;
                foreach (var clip in AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>())
                    if (!clip.name.StartsWith("__preview__")) map[KevinAnimationImport.ClipName(path)] = clip;
            }
            return map;
        }

        static void Build(string gender)
        {
            var clips = Clips(gender);
            AnimationClip C(string n) => clips.TryGetValue(n, out var c) ? c : null;
            if (C("Idle01") == null || C("Walk01_Forward") == null || C("Run01_Forward") == null) { Debug.LogWarning($"[Kevin] {gender}: basic motions missing, controller not built"); return; }

            Directory.CreateDirectory(ControllerFolder);
            string path = $"{ControllerFolder}/KevinHumanoid_{gender}.controller";
            AssetDatabase.DeleteAsset(path);
            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
            foreach (var b in new[] { "Talking", "Combat" }) ctrl.AddParameter(b, AnimatorControllerParameterType.Bool);
            foreach (var t in new[] { "Attack", "Heavy", "Block", "Hit", "Die", "GetUp", "Jump", "Bow", "Fidget" }) ctrl.AddParameter(t, AnimatorControllerParameterType.Trigger);
            var layers = ctrl.layers; layers[0].iKPass = true; ctrl.layers = layers; // head look-at
            var sm = ctrl.layers[0].stateMachine;

            // Locomotion: idle → walk → run → sprint by ground speed (m/s).
            var loco = ctrl.CreateBlendTreeInController("Locomotion", out var tree, 0);
            tree.blendParameter = "Speed"; tree.useAutomaticThresholds = false;
            tree.AddChild(C("Idle01"), 0); tree.AddChild(C("Walk01_Forward"), 1.5f); tree.AddChild(C("Run01_Forward"), 3.8f);
            if (C("Sprint01_Forward")) tree.AddChild(C("Sprint01_Forward"), 6.5f);
            sm.defaultState = loco;

            // Combat stance: guard-up idle, running when moving.
            var combatIdle = C("CombatIdle1H01") ?? C("CombatIdle01");
            if (combatIdle)
            {
                var combat = ctrl.CreateBlendTreeInController("Combat", out var ct, 0);
                ct.blendParameter = "Speed"; ct.useAutomaticThresholds = false; ct.AddChild(combatIdle, 0); ct.AddChild(C("Run01_Forward"), 3.8f);
                Link(loco, combat, .25f, ("Combat", AnimatorConditionMode.If, 0));
                Link(combat, loco, .3f, ("Combat", AnimatorConditionMode.IfNot, 0));
            }

            // Talking while standing.
            if (C("Talk01"))
            {
                var talk = sm.AddState("Talk"); talk.motion = C("Talk01");
                Link(loco, talk, .3f, ("Talking", AnimatorConditionMode.If, 0), ("Speed", AnimatorConditionMode.Less, .3f));
                Link(talk, loco, .3f, ("Talking", AnimatorConditionMode.IfNot, 0));
                Link(talk, loco, .2f, ("Speed", AnimatorConditionMode.Greater, .4f));
            }

            // One-shot actions from any state, returning to locomotion.
            void Action(string trigger, string clip, float blend = .1f)
            {
                var motion = C(clip); if (!motion) return;
                var s = sm.AddState(trigger + " · " + clip); s.motion = motion;
                var t = sm.AddAnyStateTransition(s); t.AddCondition(AnimatorConditionMode.If, 0, trigger); t.duration = blend; t.hasExitTime = false; t.canTransitionToSelf = false;
                var back = s.AddTransition(loco); back.hasExitTime = true; back.exitTime = .88f; back.duration = .18f;
            }
            Action("Attack", "Attack1H01_R"); Action("Heavy", "Attack2H01"); Action("Block", "AttackShield01");
            Action("Hit", "CombatDamage01", .06f); Action("Jump", "Jump01"); Action("Bow", "BowShot01 - Release"); Action("Fidget", "Idle02", .3f);

            // Death stays down until "GetUp".
            if (C("Death01"))
            {
                var die = sm.AddState("Die · Death01"); die.motion = C("Death01");
                var t = sm.AddAnyStateTransition(die); t.AddCondition(AnimatorConditionMode.If, 0, "Die"); t.duration = .1f; t.hasExitTime = false; t.canTransitionToSelf = false;
                var up = die.AddTransition(loco); up.AddCondition(AnimatorConditionMode.If, 0, "GetUp"); up.hasExitTime = false; up.duration = .6f;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[Kevin] built {path} from {clips.Count} clips");
        }

        static void Link(AnimatorState from, AnimatorState to, float duration, params (string p, AnimatorConditionMode mode, float value)[] conditions)
        {
            var t = from.AddTransition(to); t.hasExitTime = false; t.duration = duration;
            foreach (var (p, mode, value) in conditions) t.AddCondition(mode, value, p);
        }
    }
}
