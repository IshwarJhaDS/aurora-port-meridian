using UnityEditor;
using UnityEngine;

namespace PhewaValley.EditorTools
{
    public class WorldGeneratorWindow : EditorWindow
    {
        const string ProfilePath = "Assets/PhewaValley/Resources/TerrainGenerator.asset";
        TerrainGenerator profile;

        [MenuItem("Tools/World Generator")]
        static void Open() => GetWindow<WorldGeneratorWindow>("World Generator");

        void OnEnable() => LoadProfile();

        void LoadProfile()
        {
            profile = AssetDatabase.LoadAssetAtPath<TerrainGenerator>(ProfilePath);
            if (profile) return;
            var folder = System.IO.Path.GetDirectoryName(ProfilePath);
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/PhewaValley", "Resources");
            profile = CreateInstance<TerrainGenerator>();
            AssetDatabase.CreateAsset(profile, ProfilePath);
            AssetDatabase.SaveAssets();
            TerrainGenerator.ReloadProfile();
        }

        void OnGUI()
        {
            if (!profile) LoadProfile();
            EditorGUILayout.HelpBox("The game builds this seeded mountain terrain through its existing chunk streamer. Save changes, then enter Play mode to regenerate the world.", MessageType.Info);
            Undo.RecordObject(profile, "Change World Generator Settings");
            EditorGUI.BeginChangeCheck();
            profile.seed = EditorGUILayout.IntField("Seed", profile.seed);
            profile.mountainStart = EditorGUILayout.Slider("Mountain Start (m)", profile.mountainStart, 180, 420);
            profile.peakHeight = EditorGUILayout.Slider("Peak Height (m)", profile.peakHeight, 100, 700);
            profile.scale = EditorGUILayout.Slider("Noise Scale", profile.scale, .001f, .025f);
            profile.octaves = EditorGUILayout.IntSlider("Octaves", profile.octaves, 3, 8);
            profile.ridgeSharpness = EditorGUILayout.Slider("Ridge Sharpness", profile.ridgeSharpness, 1, 5);
            profile.erosionSmoothing = EditorGUILayout.Slider("Erosion Smoothing", profile.erosionSmoothing, 0, 1);
            profile.treeLine = EditorGUILayout.Slider("Tree Line (m)", profile.treeLine, 80, 420);
            profile.snowLine = EditorGUILayout.Slider("Snow Line (m)", profile.snowLine, 150, 700);
            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(profile);
            }
            if (GUILayout.Button("Save Terrain Profile"))
            {
                AssetDatabase.SaveAssets();
                TerrainGenerator.ReloadProfile();
            }
        }
    }
}
