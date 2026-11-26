#!/usr/bin/env node
// Writes docs/TRIPO_PROMPTS.md: a copy-paste sheet for generating every model on the
// Tripo website by hand. File names match what the Unity build loads.
//   npm run tripo:prompts
import { writeFile } from 'node:fs/promises';
import path from 'node:path';
import { MODELS, CHARACTERS } from '../src/assets/catalog.js';
import { ROOT } from './lib/common.mjs';

// Texas props for upcoming updates (not placed in the world yet).
const UPCOMING = [
  ['water_tower', 'Tall small-town Texas water tower on four steel legs with cross-bracing, a round silver tank with AURORA painted on it in big blue letters, a ladder up one leg'],
  ['grain_elevator', 'Concrete grain elevator from a Texas farm town: a row of tall round silos joined by a headhouse on top, a metal conveyor chute, faded painted number 8'],
  ['gas_station', 'Old roadside Texas gas station: small white brick office with a flat canopy on two posts, two vintage red gas pumps, an oil-can rack, a tall price sign'],
  ['school_bus', 'Classic yellow American school bus, slightly dusty, black stripes, stop-sign arm folded, single vehicle'],
  ['pickup_traffic', 'Weathered 1990s American pickup truck, faded blue paint, a little rust, a toolbox in the bed, single vehicle'],
  ['oil_pumpjack', 'Texas oil pumpjack (nodding donkey) on a concrete pad, dark steel beam with a horse-head, counterweights, small fenced base'],
  ['windmill', 'Classic American farm windmill water pump: steel lattice tower with a multi-blade wheel and a tail vane, a round metal stock tank at its base'],
  ['longhorn', 'Texas longhorn steer standing, reddish-brown and white patched coat, very long curving horns'],
  ['jukebox', '1950s diner jukebox with a rounded top, glowing amber and red plastic panels, chrome trim and a window showing vinyl records'],
  ['hay_bales', 'Stack of three round hay bales wrapped in twine, one leaning, on dry grass']
];

// Recommended Tripo face limits (triangles). Residents repeat 48 times, so keep them lean.
const CHAR_FACES = { player: 25000, resident_m: 10000, resident_f: 10000, car: 20000 };
const charFaces = id => CHAR_FACES[id] ?? 20000;
const UPCOMING_FACES = { water_tower: 30000, grain_elevator: 40000, gas_station: 40000, school_bus: 25000, pickup_traffic: 20000, oil_pumpjack: 20000, windmill: 20000, longhorn: 15000, hay_bales: 8000, jukebox: 15000 };
const upcomingFaces = id => UPCOMING_FACES[id] ?? 15000;
const CHAR_NOTE = 'In Tripo: Generate → then **Rig** (humanoid) → **Animate**, adding an *idle* and a *walk* animation → Export **GLB** (with animation). Unrigged models still work; they just do not animate.';
const lines = [
  '# Tripo prompts for AURORA (Cedar Mesa County, Texas)', '',
  'Copy each prompt into [Tripo](https://www.tripo3d.ai) (Text to 3D), download as **GLB**, and save it with the exact file name shown.', '',
  '**The file names are fixed.** They come from the original build, so a file name may not match what it now is (`pagoda.glb` is now the courthouse). Each heading says what the model represents.', '',
  '**Where the files go (Unity):** `unity/PhewaValley/Assets/StreamingAssets/PhewaValley/models/<file>.glb`. In the editor, use **Phewa Valley ▸ Open Tripo models folder**. Press Play; the game picks them up automatically and anything missing keeps its built-in look.', '',
  '**Settings that work well:** Text to 3D, latest model, Texture **on**, PBR **on**, Download format **GLB**. Do not choose Draco or mesh compression.', '',
  '**Polycount:** set Tripo’s *Face limit* (in the advanced generation settings) to the number shown for each model. All numbers are **triangles**: keep Tripo’s topology on *Triangle*. Quad mode counts quads (2 triangles each) and exports FBX, which the game cannot load. Smart Low Poly caps out at about 20,000 triangles, so use the normal generation for the 40k–60k landmarks (courthouse, chapel, live oak, cyber cafe). If a model comes out heavier, run Tripo’s *Smart Low Poly* or *Retopology* before downloading. Keep textures at 2K; detail mostly comes from the texture, not the triangles. With every model installed, the worst case (all 48 residents in view) is about 1.4 M triangles, which a mid-range desktop GPU handles comfortably.', '',
  '## 1. Landmarks and props (placed in the world now)', '',
  '| File | Now represents | Face limit | In-game height | Where it appears |', '|---|---|---|---|---|',
  ...MODELS.map(m => `| \`${m.id}.glb\` | ${m.label || ''} | ${m.faceLimit.toLocaleString('en-US')} | ${m.height} m | ${m.placements.length} placement${m.placements.length > 1 ? 's' : ''}${m.replaces ? ` · replaces the built-in ${m.replaces}` : ''} |`), '',
  ...MODELS.flatMap(m => [`### ${m.id}.glb${m.label ? ` (now: ${m.label})` : ''}`, '', `Face limit: **${m.faceLimit.toLocaleString('en-US')}**`, '', '```text', m.prompt, '```', '']),
  '## 2. Characters and the pickup truck', '', CHAR_NOTE, '',
  '| File | Face limit | Who |', '|---|---|---|',
  ...CHARACTERS.map(c => `| \`${c.id}.glb\` | ${charFaces(c.id).toLocaleString('en-US')} | ${c.label || c.id}${c.id === 'car' ? ' (not rigged)' : ''} |`), '',
  ...CHARACTERS.flatMap(c => [`### ${c.id}.glb${c.label ? ` (${c.label})` : ''}`, '', `Face limit: **${charFaces(c.id).toLocaleString('en-US')}**`, '', '```text', c.prompt, '```', '']),
  '## 3. Texas set for upcoming updates', '',
  'Not placed in the world yet. Generate them whenever you like and keep them in the same folder; a later update will place them.', '',
  ...UPCOMING.flatMap(([id, prompt]) => [`### ${id}.glb`, '', `Face limit: **${upcomingFaces(id).toLocaleString('en-US')}**`, '', '```text', `${prompt}. small-town Texas, realistic materials, game-ready prop, single object, no background`, '```', ''])
];
const file = path.join(ROOT, 'docs', 'TRIPO_PROMPTS.md');
await writeFile(file, lines.join('\n'));
console.log(`Wrote ${path.relative(ROOT, file)} (${MODELS.length + CHARACTERS.length + UPCOMING.length} prompts).`);
