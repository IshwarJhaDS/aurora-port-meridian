using UnityEngine;

namespace PhewaValley
{
    public class EconomyManager
    {
        readonly Game game;

        static readonly (string id, string name, int cost)[] Upgrades =
        {
            ("scooter", "Faster delivery ride", 350),
            ("backpack", "Insulated backpack", 180),
            ("waterproof", "Waterproof candy box", 250),
            ("stamina", "Swim stamina boost", 220)
        };

        public EconomyManager(Game game) { this.game = game; }

        public bool Has(string id) => id switch
        {
            "scooter" => game.progress.scooterUpgrade,
            "backpack" => game.progress.backpackUpgrade,
            "waterproof" => game.progress.waterproofBox,
            "stamina" => game.progress.swimStaminaUpgrade,
            _ => false
        };

        public string UpgradeName(string id)
        {
            foreach (var upgrade in Upgrades) if (upgrade.id == id) return upgrade.name;
            return "Upgrade";
        }

        public string ReputationTitle => game.progress.reputation >= 50 ? "Famous Courier"
            : game.progress.reputation >= 25 ? "Master Courier"
            : game.progress.reputation >= 12 ? "Trusted Courier"
            : game.progress.reputation >= 5 ? "Local Courier" : "Newbie Courier";

        public int UpgradeCost(string id)
        {
            foreach (var upgrade in Upgrades) if (upgrade.id == id) return upgrade.cost;
            return 0;
        }

        public bool Purchase(string id)
        {
            if (Has(id)) return false;
            int cost = UpgradeCost(id);
            if (cost <= 0) return false;
            if (game.progress.cash < cost)
            {
                game.Notify($"You need Rs {cost} for the {UpgradeName(id)}.", false);
                return false;
            }

            game.progress.cash -= cost;
            switch (id)
            {
                case "scooter": game.progress.scooterUpgrade = true; break;
                case "backpack": game.progress.backpackUpgrade = true; break;
                case "waterproof": game.progress.waterproofBox = true; break;
                case "stamina": game.progress.swimStaminaUpgrade = true; game.progress.swimStamina = 150; break;
                default: return false;
            }
            game.progress.Save();
            game.Notify($"Upgrade purchased · {UpgradeName(id)}", true);
            return true;
        }

        public void AwardDelivery(string receipt, int reward, int reputation)
        {
            float before = game.progress.cash;
            if (game.progress.Reward(receipt, reward, reputation))
            {
                game.progress.Save();
                game.Notify($"Candy delivered · +Rs {Mathf.RoundToInt(game.progress.cash - before)} · +{reputation} reputation", true);
            }
        }
    }
}
