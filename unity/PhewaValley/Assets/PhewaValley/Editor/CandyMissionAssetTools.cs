using System.IO;
using UnityEditor;
using UnityEngine;

namespace PhewaValley.Editor
{
    public static class CandyMissionAssetTools
    {
        const string Folder = "Assets/Resources/CandyMissions";

        [MenuItem("Tools/Candy Delivery/Create Starter Mission Assets")]
        public static void CreateStarterAssets()
        {
            Directory.CreateDirectory(Folder);
            foreach (var job in MissionManager.CreateStarterJobs())
            {
                string path = $"{Folder}/{job.sequence:00}_{job.id}.asset";
                if (AssetDatabase.LoadAssetAtPath<DeliveryJob>(path))
                {
                    Object.DestroyImmediate(job);
                    continue;
                }
                AssetDatabase.CreateAsset(job, path);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Candy delivery mission assets are ready in Assets/Resources/CandyMissions.");
        }
    }
}
