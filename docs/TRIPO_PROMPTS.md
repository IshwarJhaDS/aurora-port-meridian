# Tripo prompts for AURORA (Cedar Mesa County, Texas)

Copy each prompt into [Tripo](https://www.tripo3d.ai) (Text to 3D), download as **GLB**, and save it with the exact file name shown.

**The file names are fixed.** They come from the original build, so a file name may not match what it now is (`pagoda.glb` is now the courthouse). Each heading says what the model represents.

**Where the files go (Unity):** `unity/PhewaValley/Assets/StreamingAssets/PhewaValley/models/<file>.glb`. In the editor, use **Phewa Valley ▸ Open Tripo models folder**. Press Play; the game picks them up automatically and anything missing keeps its built-in look.

**Settings that work well:** Text to 3D, latest model, Texture **on**, PBR **on**, Download format **GLB**. Do not choose Draco or mesh compression.

**Polycount:** set Tripo’s *Face limit* (in the advanced generation settings) to the number shown for each model. All numbers are **triangles**: keep Tripo’s topology on *Triangle*. Quad mode counts quads (2 triangles each) and exports FBX, which the game cannot load. Smart Low Poly caps out at about 20,000 triangles, so use the normal generation for the 40k–60k landmarks (courthouse, chapel, live oak, cyber cafe). If a model comes out heavier, run Tripo’s *Smart Low Poly* or *Retopology* before downloading. Keep textures at 2K; detail mostly comes from the texture, not the triangles. With every model installed, the worst case (all 48 residents in view) is about 1.4 M triangles, which a mid-range desktop GPU handles comfortably.

## 1. Landmarks and props (placed in the world now)

| File | Now represents | Face limit | In-game height | Where it appears |
|---|---|---|---|---|
| `pagoda.glb` | Cedar Mesa County Courthouse (Courthouse Square) | 60,000 | 15 m | 1 placement · replaces the built-in pagoda |
| `stupa.glb` | Old chapel on Cemetery Hill | 60,000 | 17 m | 1 placement · replaces the built-in stupa |
| `prayer_wheels.glb` | Town-square bench | 15,000 | 2.3 m | 4 placements |
| `chautari.glb` | The great live oak (square and ridge) | 40,000 | 9 m | 2 placements · replaces the built-in chautari |
| `shrine.glb` | Street-corner newsstand | 15,000 | 2.6 m | 3 placements |
| `tea_stall.glb` | Bluebonnet Diner | 25,000 | 4.5 m | 1 placement |
| `doonga.glb` | Fishing boat on Cedar Lake | 15,000 | 1.3 m | 5 placements · replaces the built-in boats |
| `cyber_cafe.glb` | Starlight Internet Café | 40,000 | 4.2 m | 1 placement · replaces the built-in cyber |
| `salon_chair.glb` | Hank's Barbershop chair | 20,000 | 1.25 m | 1 placement · replaces the built-in salon_chair |
| `cassette_player.glb` | Boombox on the diner counter | 8,000 | 0.34 m | 2 placements · replaces the built-in cassette |
| `lattu.glb` | Spinning top | 8,000 | 0.12 m | 0 placement |
| `building_newari.glb` | Downtown brick storefront | 45,000 | 8 m | 0 placement |
| `building_concrete.glb` | Small-town house | 45,000 | 5.5 m | 0 placement |
| `building_village.glb` | Hill Country farmhouse | 30,000 | 6.5 m | 0 placement |
| `kite_changa.glb` | Kite | 8,000 | 1 m | 0 placement |

### pagoda.glb (now: Cedar Mesa County Courthouse (Courthouse Square))

Face limit: **60,000**

```text
Small-town Texas county courthouse from the 1890s: three storeys of pale limestone blocks on a raised base with a wide front staircase, tall arched windows, a central square clock tower with four white clock faces and a copper dome, a Texas flag on a pole at the top. small-town Texas, American Southwest, sun-bleached and weathered, realistic materials, game-ready prop, single object, no ground plane, no background
```

### stupa.glb (now: Old chapel on Cemetery Hill)

Face limit: **60,000**

```text
Small 1880s white clapboard country chapel with a pointed bell steeple, a wooden front porch with two steps, narrow arched windows, a weathered shingle roof, sitting on a low limestone foundation. small-town Texas, American Southwest, sun-bleached and weathered, realistic materials, game-ready prop, single object, no ground plane, no background
```

### prayer_wheels.glb (now: Town-square bench)

Face limit: **15,000**

```text
Cast-iron and oak park bench with a small round brass dedication plaque on the backrest, beside a square stone planter with wildflowers. small-town Texas, American Southwest, sun-bleached and weathered, realistic materials, game-ready prop, single object, no ground plane, no background
```

### chautari.glb (now: The great live oak (square and ridge))

Face limit: **40,000**

```text
Huge old Texas live oak tree with a wide twisted trunk and long sprawling low branches, dense dark-green canopy, surrounded by a ring of low limestone blocks people sit on. small-town Texas, American Southwest, sun-bleached and weathered, realistic materials, game-ready prop, single object, no ground plane, no background
```

### shrine.glb (now: Street-corner newsstand)

Face limit: **15,000**

```text
Street-corner cluster: a vintage red soda vending machine, two coin-operated newspaper boxes (blue and yellow) and a metal trash can, slightly rusty. small-town Texas, American Southwest, sun-bleached and weathered, realistic materials, game-ready prop, single object, no ground plane, no background
```

### tea_stall.glb (now: Bluebonnet Diner)

Face limit: **25,000**

```text
1950s roadside Texas diner: stainless-steel and chrome railcar body with a long row of windows, a neon sign reading BLUEBONNET DINER with a painted bluebonnet flower, red vinyl booths visible inside, a small entrance vestibule with a glass door. small-town Texas, American Southwest, sun-bleached and weathered, realistic materials, game-ready prop, single object, no ground plane, no background
```

### doonga.glb (now: Fishing boat on Cedar Lake)

Face limit: **15,000**

```text
Small aluminium flat-bottom fishing boat (jon boat) with a little outboard motor, two bench seats, a tackle box and fishing rods resting inside, faded green paint. small-town Texas, American Southwest, sun-bleached and weathered, realistic materials, game-ready prop, single object, no ground plane, no background
```

### cyber_cafe.glb (now: Starlight Internet Café)

Face limit: **40,000**

```text
Small-town Texas storefront internet cafe from the early 2000s: brick facade, big front window showing beige CRT computers on desks, a hand-lettered "STARLIGHT INTERNET CAFE" sign, a striped awning. small-town Texas, realistic materials, game-ready prop, no background
```

### salon_chair.glb (now: Hank's Barbershop chair)

Face limit: **20,000**

```text
Vintage red leather barber chair with a chrome hydraulic base and footrest, from an old small-town Texas barbershop, single object. realistic materials, game-ready prop, no background
```

### cassette_player.glb (now: Boombox on the diner counter)

Face limit: **8,000**

```text
1990s silver portable boombox stereo with two big speakers, a cassette deck, a carry handle and an antenna, single object. realistic materials, game-ready prop, no background
```

### lattu.glb (now: Spinning top)

Face limit: **8,000**

```text
Old-fashioned wooden spinning top with a metal tip, painted red and blue rings, with a coiled cotton string, single object. realistic materials, game-ready prop, no background
```

### building_newari.glb (now: Downtown brick storefront)

Face limit: **45,000**

```text
Two-storey 1900s Texas downtown commercial building: red brick facade with a decorative cornice and the date 1907 at the top, tall upper windows, a ground-floor shopfront with big glass windows, a recessed door and a canvas awning. realistic materials, game-ready building, no background
```

### building_concrete.glb (now: Small-town house)

Face limit: **45,000**

```text
Single-storey 1950s Texas ranch house: painted wood siding (pale blue or cream), a low-pitched roof, a front porch with a swing, a window AC unit, a mailbox on a post. realistic materials, game-ready building, no background
```

### building_village.glb (now: Hill Country farmhouse)

Face limit: **30,000**

```text
Texas Hill Country farmhouse: limestone lower walls, white wooden upper storey, a wraparound porch with rocking chairs, a red metal roof, a windmill water pump beside it. realistic materials, game-ready building, no background
```

### kite_changa.glb (now: Kite)

Face limit: **8,000**

```text
Diamond-shaped paper kite, bright red and yellow with a white star, light wooden cross frame, a ribbon tail and a wooden spool of string, single object. realistic materials, game-ready prop, no background
```

## 2. Characters and the pickup truck

In Tripo: Generate → then **Rig** (humanoid) → **Animate**, adding an *idle* and a *walk* animation → Export **GLB** (with animation). Unrigged models still work; they just do not animate.

| File | Face limit | Who |
|---|---|---|
| `player.glb` | 25,000 | Wyatt Carter (you) |
| `mira.glb` | 20,000 | Maya Reyes, town organizer |
| `leo.glb` | 20,000 | Earl Whitaker, Bluebonnet Diner owner |
| `anika.glb` | 20,000 | Dr. Annie Shaw, town doctor |
| `tess.glb` | 20,000 | Tess Delgado, courier dispatcher |
| `sanjay.glb` | 20,000 | Sam Rourke, marina electrician |
| `rosa.glb` | 20,000 | Rosa Montoya, Trade Days vendor |
| `eli.glb` | 20,000 | Eli Hargrove, cemetery caretaker |
| `juno.glb` | 20,000 | Juno Park, photographer |
| `dhane.glb` | 20,000 | Caleb Reyes, trail guide (Harbor Shadows) |
| `resident_m.glb` | 10,000 | Townsmen (wandering residents) |
| `resident_f.glb` | 10,000 | Townswomen (wandering residents) |
| `car.glb` | 20,000 | Your pickup truck (not rigged) |

### player.glb (Wyatt Carter (you))

Face limit: **25,000**

```text
Young Texan man in his early twenties, college student, short dark hair, faded blue jeans, plain white t-shirt under an open checked flannel shirt, worn sneakers, small backpack. full body, standing in T-pose, arms out, stylized realistic game character, clean topology, neutral background
```

### mira.glb (Maya Reyes, town organizer)

Face limit: **20,000**

```text
Mexican-American woman in her thirties, town organizer, long dark hair in a braid, denim shirt with rolled sleeves over a white top, khaki trousers, brown cowboy boots, a clipboard. full body, standing in T-pose, arms out, stylized realistic game character, clean topology, neutral background
```

### leo.glb (Earl Whitaker, Bluebonnet Diner owner)

Face limit: **20,000**

```text
Friendly Texan diner owner in his late fifties, grey moustache, white paper diner cap, short-sleeved white shirt with a red apron, black trousers, a dish towel over one shoulder. full body, standing in T-pose, arms out, stylized realistic game character, clean topology, neutral background
```

### anika.glb (Dr. Annie Shaw, town doctor)

Face limit: **20,000**

```text
Woman doctor in her forties from small-town Texas, auburn hair in a bun, white doctor coat over a teal blouse, stethoscope around the neck, reading glasses, comfortable shoes. full body, standing in T-pose, arms out, stylized realistic game character, clean topology, neutral background
```

### tess.glb (Tess Delgado, courier dispatcher)

Face limit: **20,000**

```text
Latina woman in her thirties, courier dispatcher, short hair under a ball cap, red quilted vest over a grey hoodie, cargo trousers, work boots, a clipboard in hand. full body, standing in T-pose, arms out, stylized realistic game character, clean topology, neutral background
```

### sanjay.glb (Sam Rourke, marina electrician)

Face limit: **20,000**

```text
Texan electrician in his forties, short beard, sun-faded orange work overalls, tool belt with pliers and tape, rubber boots, cap pushed back. full body, standing in T-pose, arms out, stylized realistic game character, clean topology, neutral background
```

### rosa.glb (Rosa Montoya, Trade Days vendor)

Face limit: **20,000**

```text
Mexican-American market vendor in her fifties, dark hair with grey streaks, embroidered colourful blouse, long skirt, turquoise jewellery, sandals, a woven market bag. full body, standing in T-pose, arms out, stylized realistic game character, clean topology, neutral background
```

### eli.glb (Eli Hargrove, cemetery caretaker)

Face limit: **20,000**

```text
Weathered Texan caretaker in his sixties, white stubble, straw cowboy hat, brown work jacket, khaki trousers, worn boots, gardening gloves. full body, standing in T-pose, arms out, stylized realistic game character, clean topology, neutral background
```

### juno.glb (Juno Park, photographer)

Face limit: **20,000**

```text
Korean-American woman photographer in her twenties, shoulder-length hair, denim jacket, yellow scarf, black jeans, sneakers, a film camera on a strap. full body, standing in T-pose, arms out, stylized realistic game character, clean topology, neutral background
```

### dhane.glb (Caleb Reyes, trail guide (Harbor Shadows))

Face limit: **20,000**

```text
Caleb Reyes, a young Texan trail guide, lean build, short dark hair, olive canvas jacket, rugged trousers, hiking boots, a leather belt with a knife sheath. full body, standing in T-pose, arms out, stylized realistic game character, clean topology, neutral background
```

### resident_m.glb (Townsmen (wandering residents))

Face limit: **10,000**

```text
Ordinary Texan man in his forties, ball cap, plaid button-up shirt tucked into jeans, big belt buckle, work boots. full body, standing in T-pose, arms out, stylized realistic game character, clean topology, neutral background
```

### resident_f.glb (Townswomen (wandering residents))

Face limit: **10,000**

```text
Ordinary Texan woman in her forties, hair tied back, light summer blouse, jeans, sneakers, cloth shopping bag. full body, standing in T-pose, arms out, stylized realistic game character, clean topology, neutral background
```

### car.glb (Your pickup truck)

Face limit: **20,000**

```text
Early-2000s American full-size pickup truck, two-tone white and maroon paint, chrome bumpers and grille, slightly dusty, Texas licence plate, realistic, single vehicle, no background
```

## 3. Texas set for upcoming updates

Not placed in the world yet. Generate them whenever you like and keep them in the same folder; a later update will place them.

### water_tower.glb

Face limit: **30,000**

```text
Tall small-town Texas water tower on four steel legs with cross-bracing, a round silver tank with AURORA painted on it in big blue letters, a ladder up one leg. small-town Texas, realistic materials, game-ready prop, single object, no background
```

### grain_elevator.glb

Face limit: **40,000**

```text
Concrete grain elevator from a Texas farm town: a row of tall round silos joined by a headhouse on top, a metal conveyor chute, faded painted number 8. small-town Texas, realistic materials, game-ready prop, single object, no background
```

### gas_station.glb

Face limit: **40,000**

```text
Old roadside Texas gas station: small white brick office with a flat canopy on two posts, two vintage red gas pumps, an oil-can rack, a tall price sign. small-town Texas, realistic materials, game-ready prop, single object, no background
```

### school_bus.glb

Face limit: **25,000**

```text
Classic yellow American school bus, slightly dusty, black stripes, stop-sign arm folded, single vehicle. small-town Texas, realistic materials, game-ready prop, single object, no background
```

### pickup_traffic.glb

Face limit: **20,000**

```text
Weathered 1990s American pickup truck, faded blue paint, a little rust, a toolbox in the bed, single vehicle. small-town Texas, realistic materials, game-ready prop, single object, no background
```

### oil_pumpjack.glb

Face limit: **20,000**

```text
Texas oil pumpjack (nodding donkey) on a concrete pad, dark steel beam with a horse-head, counterweights, small fenced base. small-town Texas, realistic materials, game-ready prop, single object, no background
```

### windmill.glb

Face limit: **20,000**

```text
Classic American farm windmill water pump: steel lattice tower with a multi-blade wheel and a tail vane, a round metal stock tank at its base. small-town Texas, realistic materials, game-ready prop, single object, no background
```

### longhorn.glb

Face limit: **15,000**

```text
Texas longhorn steer standing, reddish-brown and white patched coat, very long curving horns. small-town Texas, realistic materials, game-ready prop, single object, no background
```

### jukebox.glb

Face limit: **15,000**

```text
1950s diner jukebox with a rounded top, glowing amber and red plastic panels, chrome trim and a window showing vinyl records. small-town Texas, realistic materials, game-ready prop, single object, no background
```

### hay_bales.glb

Face limit: **8,000**

```text
Stack of three round hay bales wrapped in twine, one leaning, on dry grass. small-town Texas, realistic materials, game-ready prop, single object, no background
```
