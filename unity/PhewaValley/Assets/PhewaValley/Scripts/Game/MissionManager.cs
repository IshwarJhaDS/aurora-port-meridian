using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PhewaValley
{
    public class MissionManager
    {
        readonly Game game;
        readonly List<DeliveryJob> jobs = new List<DeliveryJob>();
        readonly Dictionary<string, DeliveryJob> generatedJobs = new Dictionary<string, DeliveryJob>();
        static readonly Dictionary<Color, Material> candyMaterials = new Dictionary<Color, Material>();
        Transform worldContent;
        Vector3 depot;

        static readonly (string id, string customer, string location, string story, string greeting, string thanks,
            float x, float z, int reward, int reputation, float timeLimit)[] Starter =
        {
            ("candy-01", "Lila Patel", "Bluebonnet Village", "Your first candy parcel is for a village picnic. Lila has promised to share it with the children after school.", "The whole lane has been waiting for the candy cart.", "The kids say this is the best delivery in the valley!", 40, 360, 85, 1, 0),
            ("candy-02", "Mateo Ruiz", "Cedar Lake Cabin", "Mateo is repairing his fishing boat and asked for a box of caramel chews to keep the crew cheerful.", "You made it across town before the afternoon breeze.", "These will be perfect for the boat crew. Thanks, courier!", 410, 40, 105, 2, 150),
            ("candy-03", "Nora Kim", "Oak Hollow Market", "Nora runs a tiny fruit stall. She is adding cinnamon candy to her family recipe and needs a fresh sample.", "I saved the best place on the counter for your parcel.", "The cinnamon candy is a hit already. Come by again!", -216, 40, 115, 2, 0),
            ("candy-04", "Ravi Singh", "Bluebonnet River Crossing", "A bridge crew is working late on the river road. Ravi ordered a tin of peppermints for the night shift.", "The bridge crew could use a little sweetness tonight.", "The whole crew says thank you. That was a tricky route.", 320, 270, 145, 3, 240),
            ("candy-05", "Elena Torres", "Red Mesa Lodge", "Elena manages a mountain lodge and wants a welcome basket for hikers reaching the ridge.", "The lodge guests have been asking about the local candy.", "The hikers found the basket right as the sun came out.", 120, 430, 165, 3, 0),
            ("candy-06", "Benji Walker", "Shoreline Cabin", "Benji's family is celebrating their first summer at Cedar Lake. A box of fruit drops is the surprise dessert.", "We can see the lake from the porch. What a day for a delivery.", "The kids are already choosing their favorite colors. Much appreciated!", 410, 190, 175, 4, 210),
            ("candy-07", "Asha Rai", "Tycoon Estate Gate", "Asha works at the old candy factory and has a private invitation for the estate. The gold gate is rarely opened for couriers.", "The tycoon's staff said to expect a careful delivery.", "A perfect box. The gatekeeper even smiled at a courier.", 112, 520, 240, 5, 0),
            ("candy-08", "Victor Vale", "Summit Candy Mansion", "The candy tycoon himself ordered a tasting box. A flawless delivery could earn you a place among the valley's famous couriers.", "You reached the summit. The tycoon is ready for the tasting.", "Impressive work. You have the instincts of a famous courier.", 280, 520, 360, 8, 300)
        };

        public MissionManager(Game game) { this.game = game; }

        public void Init()
        {
            var loaded = Resources.LoadAll<DeliveryJob>("CandyMissions").OrderBy(job => job.sequence).ToList();
            if (loaded.Count == 0) loaded = CreateStarterJobs().ToList();
            jobs.AddRange(loaded);
            depot = game.data.PoiPosition("depot");
            EnsureStates();
            BuildCandyWorld();
        }

        public IReadOnlyList<DeliveryJob> Jobs => jobs;
        public CandyJobState ActiveState => game.progress.candyJobs.FirstOrDefault(state => state.status == "active");
        public DeliveryJob ActiveJob => ActiveState == null ? null : FindJob(ActiveState.id);
        public Vector3? Target
        {
            get
            {
                var state = ActiveState;
                var job = ActiveJob;
                if (state == null || job == null) return null;
                if (state.dropped) return state.droppedPosition;
                return state.pickedUp ? job.Position : depot;
            }
        }

        public string Objective
        {
            get
            {
                var state = ActiveState;
                var job = ActiveJob;
                if (state == null || job == null) return "Visit the candy depot to start a delivery.";
                if (state.dropped) return "Pick up the dropped candy box.";
                if (!state.pickedUp) return "Pick up the candy package at the depot.";
                if (job.timeLimitSeconds > 0) return $"{job.location} · {Mathf.CeilToInt(job.timeLimitSeconds - state.elapsed)}s left · candy quality {state.quality}%";
                return $"{job.location} · candy quality {state.quality}%";
            }
        }

        public string PromptAt(Vector3 position)
        {
            var state = ActiveState;
            var job = ActiveJob;
            if (state != null && job != null)
            {
                if (state.dropped && World.DistanceXZ(position, state.droppedPosition) < 3.5f) return "Pick up the dropped candy box";
                if (!state.pickedUp && !state.dropped && World.DistanceXZ(position, depot) < 4.5f) return $"Pick up {job.customer}'s candy package";
                if (state.pickedUp && World.DistanceXZ(position, job.Position) < 4.5f) return $"Deliver candy to {job.customer}";
                return null;
            }
            if (World.DistanceXZ(position, depot) >= 4.5f) return null;
            var next = NextOffer();
            return next != null ? $"Start candy delivery · {next.customer}" : "Generate a random candy delivery";
        }

        public bool Interact(Vector3 position)
        {
            var state = ActiveState;
            var job = ActiveJob;
            if (state != null && job != null)
            {
                if (state.dropped && World.DistanceXZ(position, state.droppedPosition) < 3.5f)
                {
                    state.dropped = false;
                    state.pickedUp = true;
                    Save();
                    game.Notify($"Candy box recovered · quality {state.quality}%", false);
                    return true;
                }
                if (!state.pickedUp && !state.dropped && World.DistanceXZ(position, depot) < 4.5f)
                {
                    state.pickedUp = true;
                    state.elapsed = 0;
                    game.progress.tracked = job.id;
                    Save();
                    game.Notify($"{job.greeting}  ·  {job.story}", false);
                    return true;
                }
                if (state.pickedUp && World.DistanceXZ(position, job.Position) < 4.5f)
                {
                    Deliver(state, job);
                    return true;
                }
                return false;
            }

            if (World.DistanceXZ(position, depot) >= 4.5f) return false;
            var offer = NextOffer() ?? GenerateRandomJob();
            if (offer == null) return false;
            state = game.progress.candyJobs.FirstOrDefault(candidate => candidate.id == offer.id);
            if (state == null)
            {
                state = new CandyJobState { id = offer.id, status = "not started" };
                game.progress.candyJobs.Add(state);
            }
            state.status = "active";
            state.elapsed = 0;
            state.quality = 100;
            state.pickedUp = true;
            state.dropped = false;
            game.progress.tracked = offer.id;
            Save();
            game.Notify($"{offer.greeting}  ·  {offer.story}", false);
            return true;
        }

        public void DropPackage()
        {
            var state = ActiveState;
            if (state == null || !state.pickedUp) return;
            state.pickedUp = false;
            state.dropped = true;
            state.droppedPosition = game.player.transform.position;
            state.quality = Mathf.Max(0, state.quality - 20);
            Save();
            game.Notify($"Candy box dropped · quality −20% · return to it and press E", false);
        }

        public void Tick(float dt)
        {
            var state = ActiveState;
            var job = ActiveJob;
            if (state == null || job == null || !state.pickedUp) return;
            state.elapsed += dt;
            float qualityLoss = dt * (game.economy.Has("backpack") ? .18f : .32f);
            if (game.player.IsSwimming && !game.economy.Has("waterproof"))
                qualityLoss += dt * 2.4f;
            state.quality = Mathf.Clamp(Mathf.FloorToInt(state.quality - qualityLoss), 0, 100);
            if (job.timeLimitSeconds > 0 && state.elapsed >= job.timeLimitSeconds)
            {
                Fail(state, "The candy order arrived too late. Return to the depot to try again.");
            }
            else if (state.quality <= 0)
            {
                Fail(state, "The candy was damaged beyond saving. Return to the depot to try again.");
            }
        }

        public DeliveryJob FindJob(string id)
        {
            var authored = jobs.FirstOrDefault(job => job.id == id);
            if (authored) return authored;
            if (id == null || !id.StartsWith("random-", StringComparison.Ordinal)) return null;
            if (generatedJobs.TryGetValue(id, out var generated)) return generated;
            if (!int.TryParse(id.Substring("random-".Length), out var index)) return null;
            generated = MakeRandomJob(index);
            generatedJobs[id] = generated;
            return generated;
        }

        public void Save()
        {
            game.progress.Save();
        }

        public static DeliveryJob[] CreateStarterJobs()
        {
            var result = new DeliveryJob[Starter.Length];
            for (int i = 0; i < Starter.Length; i++)
            {
                var seed = Starter[i];
                var job = ScriptableObject.CreateInstance<DeliveryJob>();
                job.sequence = i + 1;
                job.id = seed.id;
                job.customer = seed.customer;
                job.location = seed.location;
                job.story = seed.story;
                job.greeting = seed.greeting;
                job.thanks = seed.thanks;
                job.destinationX = seed.x;
                job.destinationZ = seed.z;
                job.reward = seed.reward;
                job.reputation = seed.reputation;
                job.timeLimitSeconds = seed.timeLimit;
                result[i] = job;
            }
            return result;
        }

        void EnsureStates()
        {
            game.progress.candyJobs ??= new List<CandyJobState>();
            foreach (var job in jobs)
                if (!game.progress.candyJobs.Any(state => state.id == job.id))
                    game.progress.candyJobs.Add(new CandyJobState { id = job.id, status = "not started", quality = 100 });
            if (game.progress.randomJobCount > 0)
            {
                int last = game.progress.randomJobCount - 1;
                string id = $"random-{last}";
                if (game.progress.candyJobs.Any(state => state.id == id)) FindJob(id);
            }
        }

        DeliveryJob NextOffer()
        {
            foreach (var job in jobs)
            {
                var state = game.progress.candyJobs.FirstOrDefault(candidate => candidate.id == job.id);
                if (state == null || state.status != "completed") return job;
            }
            return null;
        }

        DeliveryJob GenerateRandomJob()
        {
            int index = game.progress.randomJobCount++;
            var job = MakeRandomJob(index);
            generatedJobs[job.id] = job;
            return job;
        }

        DeliveryJob MakeRandomJob(int index)
        {
            var source = jobs.Count == 0 ? CreateStarterJobs()[0] : jobs[index % jobs.Count];
            var random = new SeededRandom(World.Hash(index, 117, 41));
            var job = ScriptableObject.CreateInstance<DeliveryJob>();
            job.sequence = jobs.Count + index + 1;
            job.id = $"random-{index}";
            job.customer = new[] { "Sam Flores", "Priya Shah", "Noah James", "Tenzin Rai", "Mina Cole" }[Mathf.FloorToInt(random.Next() * 5)];
            job.location = source.location;
            job.story = $"A new candy order arrived from {job.customer}. Keep the box fresh and bring it to {job.location}.";
            job.greeting = $"{job.customer} is expecting a fresh candy parcel.";
            job.thanks = "The customer is delighted with the delivery.";
            job.destinationX = source.destinationX + random.Range(-14, 15);
            job.destinationZ = source.destinationZ + random.Range(-14, 15);
            job.reward = Mathf.RoundToInt(source.reward * random.Range(.8f, 1.3f));
            job.reputation = Mathf.Max(1, source.reputation);
            job.timeLimitSeconds = random.Next() > .55f ? 180 : 0;
            return job;
        }

        void Deliver(CandyJobState state, DeliveryJob job)
        {
            state.status = "completed";
            state.pickedUp = state.dropped = false;
            int qualityTip = Mathf.RoundToInt(job.reward * (state.quality / 100f) * .2f);
            int speedTip = job.timeLimitSeconds > 0 && state.elapsed < job.timeLimitSeconds * .55f
                ? Mathf.RoundToInt(job.reward * .15f) : 0;
            int reward = job.reward + qualityTip + speedTip;
            int reputation = job.reputation + (state.quality >= 85 ? 1 : 0);
            game.economy.AwardDelivery($"delivery:{job.id}", reward, reputation);
            game.Notify($"{job.customer}: {job.thanks} · quality {state.quality}% · tip Rs {qualityTip + speedTip}", false);
            Save();
        }

        void Fail(CandyJobState state, string message)
        {
            state.status = "failed";
            state.pickedUp = state.dropped = false;
            Save();
            game.Notify(message, false);
        }

        void BuildCandyWorld()
        {
            worldContent = new GameObject("Candy Delivery World").transform;
            worldContent.SetParent(game.transform, false);
            CreateDepot();
            foreach (var job in jobs) CreateCustomerMarker(job.Position, job.location, job.sequence);
            CreateFactory(new Vector3(355, World.TerrainHeight(355, 190), 190));
            CreateMansion(new Vector3(112, World.TerrainHeight(112, 520), 520));
            CreateBillboard(new Vector3(220, World.TerrainHeight(220, 210), 210));
        }

        void CreateDepot()
        {
            var basePosition = depot;
            CreateBlock("Candy Depot", basePosition + Vector3.up * 1.2f, new Vector3(8, 2.4f, 6), new Color(.83f, .22f, .2f));
            CreateBlock("Candy Depot awning", basePosition + Vector3.up * 2.55f + Vector3.forward * 3.1f, new Vector3(8.4f, .35f, .5f), new Color(.98f, .78f, .24f));
            CreateSign("SWEET START · CANDY DEPOT", basePosition + Vector3.up * 3.2f + Vector3.forward * 3.2f, new Color(.28f, .08f, .04f));
            CreateLollipop(basePosition + new Vector3(-3.3f, 2.2f, 3.2f), Color.magenta);
        }

        void CreateFactory(Vector3 position)
        {
            CreateBlock("Vale Candy Works", position + Vector3.up * 3, new Vector3(18, 6, 14), new Color(.68f, .18f, .12f));
            CreateBlock("Factory chimney", position + new Vector3(6, 7, -4), new Vector3(2, 8, 2), new Color(.87f, .79f, .65f));
            CreateSign("VALE CANDY WORKS", position + Vector3.up * 6.5f + Vector3.forward * 7.2f, new Color(.24f, .05f, .03f));
        }

        void CreateMansion(Vector3 position)
        {
            var setBack = position + Vector3.forward * 12;
            CreateBlock("Tycoon mansion", setBack + Vector3.up * 3, new Vector3(20, 6, 16), new Color(.73f, .68f, .56f));
            CreateBlock("Gold-wrapped gate left", position + new Vector3(-7, 1.5f, 2), new Vector3(1, 3, 1), new Color(.95f, .7f, .12f));
            CreateBlock("Gold-wrapped gate right", position + new Vector3(7, 1.5f, 2), new Vector3(1, 3, 1), new Color(.95f, .7f, .12f));
            CreateBlock("Gold-wrapped gate", position + new Vector3(0, 1.2f, 2), new Vector3(13, .25f, .3f), new Color(.95f, .7f, .12f));
            CreateSign("VALE ESTATE · PRIVATE", setBack + Vector3.up * 7f + Vector3.forward * 8.5f, new Color(.28f, .08f, .04f));
        }

        void CreateBillboard(Vector3 position)
        {
            CreateBlock("Candy billboard post", position + Vector3.up * 2.8f, new Vector3(.35f, 5.6f, .35f), new Color(.33f, .22f, .12f));
            CreateBlock("Candy billboard", position + Vector3.up * 5.1f, new Vector3(8, 3.1f, .4f), new Color(.95f, .28f, .19f));
            CreateSign("CANDY IS THE SWEETEST DEAL", position + Vector3.up * 5.2f + Vector3.forward * .23f, Color.white);
        }

        void CreateCustomerMarker(Vector3 position, string label, int sequence)
        {
            var porch = CreateBlock($"Delivery porch {sequence}", position + Vector3.forward * 2.3f + Vector3.up * .32f, new Vector3(3.2f, .45f, 2.2f), new Color(.48f, .3f, .19f));
            var porchCollider = porch.GetComponent<Collider>();
            if (porchCollider) UnityEngine.Object.Destroy(porchCollider);
            var customer = Figure.Create(worldContent, sequence % 2 == 0 ? "resident_m" : "resident_f",
                sequence % 2 == 0 ? new Color(.18f, .42f, .68f) : new Color(.72f, .24f, .4f),
                new Color(.55f, .35f, .22f), new Color(.02f, .02f, .02f), null, game.models, 1.68f);
            customer.transform.position = position + Vector3.forward * .9f;
            customer.transform.rotation = Quaternion.LookRotation(Vector3.back);
            CreateLollipop(position + Vector3.up * 2.2f, sequence % 2 == 0 ? new Color(.2f, .7f, .86f) : new Color(.96f, .24f, .48f));
            CreateSign(label, position + Vector3.forward * 2.3f + Vector3.up * 3.3f, new Color(.26f, .1f, .06f));
        }

        void CreateLollipop(Vector3 position, Color color)
        {
            var stick = CreatePrimitive("Candy stick", PrimitiveType.Cylinder, position + Vector3.down * .42f, new Vector3(.09f, .55f, .09f), Color.white);
            stick.transform.SetParent(worldContent, true);
            var sweet = CreatePrimitive("Candy marker", PrimitiveType.Sphere, position + Vector3.up * .15f, new Vector3(.72f, .72f, .72f), color);
            sweet.transform.SetParent(worldContent, true);
        }

        void CreateSign(string text, Vector3 position, Color color)
        {
            var sign = new GameObject($"Sign · {text}");
            sign.transform.SetParent(worldContent, false);
            sign.transform.position = position;
            var mesh = sign.AddComponent<TextMesh>();
            mesh.text = text;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.fontSize = 42;
            mesh.characterSize = .12f;
            mesh.color = color;
            sign.transform.rotation = Quaternion.Euler(0, 180, 0);
        }

        GameObject CreateBlock(string name, Vector3 position, Vector3 size, Color color)
        {
            var block = CreatePrimitive(name, PrimitiveType.Cube, position, size, color);
            block.transform.SetParent(worldContent, true);
            return block;
        }

        static GameObject CreatePrimitive(string name, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
        {
            var item = GameObject.CreatePrimitive(type);
            item.name = name;
            item.transform.SetPositionAndRotation(position, Quaternion.identity);
            item.transform.localScale = scale;
            var renderer = item.GetComponent<Renderer>();
            if (!candyMaterials.TryGetValue(color, out var material))
            {
                material = new Material(Shader.Find("Standard")) { color = color, enableInstancing = true };
                candyMaterials.Add(color, material);
            }
            renderer.sharedMaterial = material;
            if (type == PrimitiveType.Sphere || type == PrimitiveType.Cylinder)
            {
                var collider = item.GetComponent<Collider>();
                if (collider) UnityEngine.Object.Destroy(collider);
            }
            return item;
        }
    }
}
