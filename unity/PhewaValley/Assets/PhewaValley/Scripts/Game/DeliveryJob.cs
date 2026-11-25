using UnityEngine;

namespace PhewaValley
{
    [CreateAssetMenu(menuName = "Aurora/Candy Delivery Job")]
    public class DeliveryJob : ScriptableObject
    {
        public int sequence;
        public string id, customer, location;
        [TextArea(2, 5)] public string story;
        [TextArea(1, 3)] public string greeting, thanks;
        public float destinationX, destinationZ;
        [Min(0)] public int reward = 80, reputation = 1;
        [Min(0)] public float timeLimitSeconds;

        public Vector3 Position => new Vector3(destinationX, World.TerrainHeight(destinationX, destinationZ), destinationZ);
    }
}
