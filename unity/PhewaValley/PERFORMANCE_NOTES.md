# Performance notes

- The existing `ChunkStreamer` remains the terrain streaming and LOD mechanism: it prioritizes nearby chunks, builds at most two chunks per frame by default, reduces far-chunk detail, and exposes Near/Normal/Far draw-distance settings.
- Mountain relief is sampled procedurally by the current mesh generator; it does not allocate Unity Terrain heightmaps or per-chunk terrain textures. Snow, rock, forest, and valley colors are vertex blended.
- The existing vertex-color and water materials enable GPU instancing. Procedural tree/boulder scatter remains bounded by the current chunk plans and tree-line/slope rules.
- Built-in camera post-processing and the sky reflection probe are already part of the project. The probe updates every 3–8 seconds depending on quality, at 128-pixel resolution.
- The rain emitter is localized around the player/camera and capped at 600 particles. Procedural shader detail fades with distance; water ambience and rain audio are crossfaded by proximity/weather.
- Graphics settings map to Low, Medium, High, and Ultra. The game caps its target frame rate at 60 FPS; this cap is not a measured performance guarantee.
- The new candy world uses a small fixed number of primitive props with shared materials. No per-frame object creation or new pooling system was added.
- No benchmark was run on a mid-range PC in this environment. Profile chunk generation, draw distance, post-processing, rain, and reflection-probe cost on the target hardware before shipping.
