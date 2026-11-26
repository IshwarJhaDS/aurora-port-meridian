# Open-world update

## What changed

- Preserved the existing chunk-streamed world, player controller, story missions, save format, and Built-in Render Pipeline.
- Added seeded ridged-noise mountain relief, slope/height coloring, a tree line and snow line to the existing rural terrain. Settings live in a `TerrainGenerator` profile.
- Added river carving and water-height/current queries, lake and river ambience, underwater tint/fog/audio filtering, shoreline exit handling, and a procedural water shader with animated ripples, depth-based color, shallow-water foam, Fresnel, and probe reflections.
- Extended the existing `CharacterController` with swimming, buoyancy, current, sprint stamina, diving/breath, entry/exit splashes, and a swim HUD.
- Added the candy-delivery route, a depot, customer markers, a candy factory and tycoon estate, quality/time outcomes, saved upgrades, and a generated-job option after the authored route.
- Added four graphics presets and a changing clear/cloudy/rain/fog weather system. No render-pipeline migration was performed.

The world is deliberately still built from streamed chunk meshes rather than converted to Unity Terrain. This avoids replacing the existing world-generation and collision setup.

## Open and play

1. Open `unity/PhewaValley` in Unity **6000.6.6f1**.
2. Open `Assets/PhewaValley/Scenes/Main.unity`. The scene is intentionally lightweight; `Game` builds the playable world at runtime.
3. Press **Play**. The first candy parcel is available at the existing Sajha Courier depot, now dressed as Sweet Start Candy Depot.

## Regenerate and tune the mountains

1. Open **Tools > World Generator**.
2. Change the seed, mountain start/height, noise scale, octaves, ridge sharpness, smoothing, tree line, or snow line.
3. Save the profile, exit Play mode if needed, then press Play again. The streamed chunks are rebuilt using the new profile.

The editor tool creates `Assets/PhewaValley/Resources/TerrainGenerator.asset` the first time it is opened. Runtime fallback values are available if the profile has not yet been created.

## Add or edit candy deliveries

- Starter jobs are individual `DeliveryJob` ScriptableObjects in `Assets/Resources/CandyMissions/`.
- Use **Assets > Create > Aurora > Candy Delivery Job**, then set a unique `id`, a unique sequence number, customer, location, story, greeting, thanks, destination X/Z, reward, reputation, and optional time limit.
- Save the new asset under `Assets/Resources/CandyMissions/`. The `MissionManager` loads and sorts authored jobs by sequence.
- Use **Tools > Candy Delivery > Create Starter Mission Assets** to restore any missing starter asset files; existing assets are not overwritten.
- Jobs can be retried at the depot after failure. After all authored deliveries are complete, the depot generates deterministic random jobs. Quality, timer, money, reputation, upgrades, player position, and mission state are saved with the existing PlayerPrefs save.

## Controls

- Walk: **WASD**; run: **Shift**; interact/pick up/deliver: **E**.
- Drop a carried candy box: **B**. Recover it by returning to the dropped package and pressing **E**.
- Swim: move with **WASD**; **Space** rises; **Ctrl** toggles diving; hold **Shift** to sprint-swim and drain stamina.
- Open courier upgrades: **U**. The shop also appears in the Escape menu.
- Map: **M**; journal and delivery list: **J**; hide/show HUD: **F1**.
- The existing vehicle, camera, dialogue, and story-mission controls remain available.

The swim controller uses the existing character figure's locomotion plus procedural arm posing because no swim animation clips are included in the project.

## Packages and assets

- No additional package or paid asset is required.
- `com.unity.postprocessing` **3.5.4** is already in `Packages/manifest.json`; the existing color grading, ACES tonemapping, bloom, ambient occlusion, grain, and reflection-probe setup are retained.
- Terrain, candy structures, markers, splashes, rain, and water ambience use generated content and Unity built-ins. Optional higher-quality art can be added later without changing the gameplay code.
- The Built-in pipeline has no true screen-space water refraction or caustics in this implementation. Water uses depth-aware color/foam and reflection probes instead.

## Testing checklist

- [ ] Walk from town into the northern mountain chunks; check ridgelines, forest/tree line, snow line, and the road-to-hills transition.
- [ ] Follow either carved river downhill and verify the current nudges the player.
- [ ] Enter Cedar Lake, swim across, dive briefly, surface before the breath meter empties, and walk out on the east shore ramp.
- [ ] Visit Sweet Start Candy Depot; pick up and complete the first three deliveries.
- [ ] Drop and recover a box with **B**; compare its quality and reward with an undropped delivery.
- [ ] Swim with an unprotected order, then buy the waterproof box and repeat. Try a timed order and let one expire.
- [ ] Buy each upgrade and check the money, reputation rank, movement, candy quality, and stamina changes.
- [ ] Save from the Escape menu, restart the game, and confirm player position, cash, upgrades, and delivery states persist.

## Validation status

The Unity 6000.6.6f1 batch import/C# compilation and Mac development-player build completed successfully after the terrain/swimming, candy delivery, and weather/graphics integrations. The rebuilt player passed all 102 automated runtime checks (`-phewa-verify`, 0 failures). The automated checks are in `Scripts/Tools/ControllerChecks.cs`; a playable Editor pass is still needed for the checklist above.
