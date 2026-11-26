import { Vec3 } from '../math.js';
import { poiPosition, POIS, terrainHeight, distanceXZ } from '../world/util.js';

const talk = (target, text, place) => ({ kind: 'talk', target, text, place });
const place = (target, text) => ({ kind: 'place', target, text, place: target });
export const REPAIR_LAMPS = Object.freeze([
  { id: '4:1:lamp:0', x: 334, z: 91 }, { id: '4:0:lamp:1', x: 386, z: 69 }, { id: '3:1:lamp:0', x: 254, z: 91 }
]);

export const MISSION_DEFINITIONS = Object.freeze([
  { id: 'arrival', title: 'First day in Aurora', category: 'STORY', description: 'Find your feet on Courthouse Square, say hey to Maya, walk over to the Bluebonnet Diner and bring Earl’s news back. Then take your pickup for an easy first drive.', reward: 120, reputation: 4, giver: 'mira', steps: [talk('mira', 'Meet Maya on Courthouse Square. Walk up and press E to introduce yourself.', 'plaza'), { kind: 'reach', target: 'cafe', place: 'cafe', text: 'Follow the sidewalk to the Bluebonnet Diner. M opens the map; J shows this story.' }, talk('leo', 'Press E beside Earl at the diner and say howdy.', 'cafe'), talk('mira', 'Return to Maya on Courthouse Square and tell her you met Earl.', 'plaza')] },
  { id: 'courier', title: 'The neighborhood route', category: 'WORK', description: 'Collect a parcel at Lone Star Courier and deliver it safely. Routes change between shifts.', reward: 95, reputation: 2, giver: 'tess', repeatable: true },
  { id: 'cafe', title: 'The breakfast rush', category: 'WORK', description: 'Work a three-order shift at the diner: pour the coffee, plate the pie, and serve each order before the shift ends.', reward: 85, reputation: 2, giver: 'leo', repeatable: true },
  { id: 'voices', title: 'Voices of Aurora', category: 'STORY', description: 'Listen to Rosa, Eli and Juno. What happened to the pier lights?', reward: 150, reputation: 4, giver: 'mira', steps: [{ kind: 'voices', targets: ['rosa', 'eli', 'juno'], place: 'market', text: 'Speak with Rosa, Eli and Juno about the pier.' }, talk('mira', 'Tell Maya what you learned.', 'plaza')] },
  { id: 'repair', title: 'Keep the lights on', category: 'WORK', description: 'Collect Sam’s tools, repair three damaged streetlights, and light up the evening pier.', reward: 180, reputation: 5, giver: 'sanjay' },
  { id: 'shipment', title: 'The missing manifest', category: 'STORY', description: 'Help Tess trace a misrouted clinic shipment through Grain Elevator No. 8.', reward: 250, reputation: 6, giver: 'tess', requirement: 'Build 4 reputation to earn Tess’s trust.', steps: [talk('tess', 'Ask Tess about the missing shipment.', 'depot'), place('warehouse', 'Inspect the shipping manifest at Grain Elevator No. 8.'), talk('sanjay', 'Ask Sam what arrived at the marina.', 'harbor'), talk('tess', 'Bring the corrected manifest back to Tess.', 'depot')] },
  { id: 'lookout', title: 'The town from above', category: 'EXPLORATION', description: 'Climb Water Tower Ridge and frame a postcard of Aurora at sunset.', reward: 80, reputation: 1, giver: 'juno', steps: [{ kind: 'reach', target: 'lookout', place: 'lookout', text: 'Reach Water Tower Ridge.' }, { kind: 'photo', target: 'lookout', place: 'lookout', text: 'Press V at the lookout to frame a postcard.' }] },
  // ── Main story: The Lights over Cedar Lake ──
  // 'marker' = read a Texas historical marker; 'night' = be at the place after dark (21:00-04:00).
  { id: 'lights1', title: 'The Lights over Cedar Lake', category: 'MAIN STORY', after: 'arrival', description: 'Juno swears she photographed lights hanging over the lake last night. Help her prove it.', reward: 160, reputation: 4, giver: 'juno', requirement: 'Finish “First day in Aurora” first.', steps: [talk('juno', 'Ask Juno about the lights at Cedar Lake Pier.', 'waterfront'), { kind: 'night', target: 'waterfront', place: 'waterfront', text: 'Wait at Cedar Lake Pier after dark (21:00 to 04:00).' }, { kind: 'photo', target: 'waterfront', place: 'waterfront', text: 'Press P on the pier and photograph the lights over the water.' }, talk('juno', 'Show Juno your photograph.', 'waterfront')] },
  { id: 'lights2', title: 'The Airship of 1897', category: 'MAIN STORY', after: 'lights1', description: 'Eli knows the old story better than anyone. Read what the town wrote down about it.', reward: 180, reputation: 4, giver: 'eli', requirement: 'Finish “The Lights over Cedar Lake” first.', steps: [talk('eli', 'Ask Eli about the 1897 airship on Cemetery Hill.', 'park'), { kind: 'marker', target: 'jyajima', place: 'park', text: 'Read the historical marker about the airship of 1897 on Cemetery Hill.' }, { kind: 'marker', target: 'talbarahi', place: 'waterfront', text: 'Read the marker about the lights at Cedar Lake Pier.' }, talk('eli', 'Tell Eli what the markers say.', 'park')] },
  { id: 'lights3', title: 'Rivets in the Lake', category: 'MAIN STORY', after: 'lights2', description: 'Sam dragged a piece of riveted metal out of Cedar Lake. By morning, somebody had already shipped it away.', reward: 220, reputation: 5, giver: 'sanjay', requirement: 'Finish “The Airship of 1897” first.', steps: [talk('sanjay', 'Ask Sam what he pulled out of the lake.', 'harbor'), place('warehouse', 'Search Grain Elevator No. 8 for the crate it was shipped in.'), talk('tess', 'Ask Tess who signed for the crate.', 'depot')] },
  { id: 'lights4', title: 'Night Watch', category: 'MAIN STORY', after: 'lights3', description: 'Tess thinks the lights come back on the clear nights. From Water Tower Ridge you can see the whole lake.', reward: 240, reputation: 5, giver: 'tess', requirement: 'Finish “Rivets in the Lake” first.', steps: [{ kind: 'night', target: 'lookout', place: 'lookout', text: 'Climb Water Tower Ridge after dark (21:00 to 04:00).' }, { kind: 'photo', target: 'lookout', place: 'lookout', text: 'Press P and photograph the lights over Cedar Lake from the ridge.' }, talk('mira', 'Bring everything you found to Maya on Courthouse Square.', 'plaza')] },
  { id: 'lights5', title: 'The Town Remembers', category: 'MAIN STORY', after: 'lights4', description: 'Maya calls the people who know the story together. Whatever the lights are, Aurora should see them together.', reward: 400, reputation: 8, giver: 'mira', requirement: 'Finish “Night Watch” first.', steps: [{ kind: 'voices', targets: ['eli', 'juno', 'sanjay'], place: 'plaza', text: 'Ask Eli, Juno and Sam to come to Cemetery Hill tonight.' }, { kind: 'night', target: 'park', place: 'park', text: 'Meet everyone on Cemetery Hill after dark (21:00 to 04:00).' }, talk('mira', 'Hear what Maya has to say.', 'plaza')] }
]);

export class MissionSystem {
  constructor(store, { notify = () => {}, onChange = () => {} } = {}) {
    this.store = store; this.notify = notify; this.onChange = onChange;
    if (!store.state.missions.arrival) store.state.missions.arrival = { status: 'active', step: 0, flags: [], remaining: 150, variant: 0 };
  }
  get progress() { return this.store.state; }
  definition(id) { return MISSION_DEFINITIONS.find(m => m.id === id); }
  unlocked(id) {
    const def = this.definition(id);
    if (def?.after && this.progress.missions[def.after]?.status !== 'completed') return false; // story chapters unlock in order
    return id !== 'shipment' || this.progress.reputation >= 4;
  }
  steps(id) {
    const def = this.definition(id); if (!def) return [];
    const state = this.progress.missions[id];
    if (id === 'courier') { const target = ['clinic', 'market', 'harbor'][state?.variant || 0]; return [place('depot', 'Collect your parcel at Lone Star Courier.'), place(target, `Deliver the parcel to ${POIS.find(p => p.id === target).name}.`)]; }
    if (id === 'cafe') return Array.from({ length: 9 }, (_, i) => ({ kind: 'work', target: ['brew', 'pack', 'serve'][i % 3], place: 'cafe', text: `Order ${Math.floor(i / 3) + 1} of 3 · ${['pour the coffee', 'plate the pie', 'serve the customer'][i % 3]}.` }));
    if (id === 'repair') return [place('harbor', 'Collect Sam’s tool kit at the boat works.'), ...REPAIR_LAMPS.map((lamp, i) => ({ kind: 'repair', target: lamp.id, place: 'harbor', position: new Vec3(lamp.x, terrainHeight(lamp.x, lamp.z), lamp.z), text: `Repair streetlight ${i + 1} of 3. Hold E beside the lamp.` })), talk('sanjay', 'Return the tool kit to Sam.', 'harbor')];
    return def.steps;
  }
  accept(id) {
    const def = this.definition(id), old = this.progress.missions[id];
    if (!def || !this.unlocked(id)) { this.notify('Build a little more reputation around town first.'); return false; }
    if (id === 'cafe' && (this.progress.minutes < 420 || this.progress.minutes >= 1320)) { this.notify('Café shifts are available from 07:00 to 22:00.'); return false; }
    if (old?.status === 'active') { this.progress.tracked = id; this.onChange(); return true; }
    if (old?.status === 'completed' && !def.repeatable) { this.notify('You have already completed this story.'); return false; }
    this.progress.missions[id] = { status: 'active', step: 0, flags: [], remaining: 150, variant: id === 'courier' ? this.progress.courierCycle % 3 : 0 };
    this.progress.tracked = id; this.notify(`Started · ${def.title}`); this.store.save(); this.onChange(); return true;
  }
  track(id) { if (this.progress.missions[id]?.status !== 'active') return false; this.progress.tracked = id; this.onChange(); return true; }
  tracked() {
    let id = this.progress.tracked;
    if (this.progress.missions[id]?.status !== 'active') id = Object.keys(this.progress.missions).find(k => this.progress.missions[k].status === 'active');
    if (!id) return null;
    const state = this.progress.missions[id], def = this.definition(id); if (!def) return null;
    return { id, state, definition: def, step: this.steps(id)[state.step] };
  }
  objectivePosition(citizens = null) {
    const active = this.tracked(); if (!active?.step) return null;
    const step = active.step;
    if (step.kind === 'talk' && citizens?.get(step.target)) return citizens.get(step.target).position.clone();
    if (step.kind === 'voices') {
      const next = step.targets.find(id => !active.state.flags.includes(id)); return citizens?.get(next)?.position.clone() || poiPosition(step.place);
    }
    return step.position?.clone() || poiPosition(step.place);
  }
  event(kind, target, data = {}) {
    let progressed = false;
    for (const [id, state] of Object.entries(this.progress.missions)) {
      if (state.status !== 'active') continue;
      const steps = this.steps(id), step = steps[state.step]; if (!step) continue;
      let match = step.kind === kind && step.target === target;
      if (step.kind === 'place') match = kind === 'interact' && target === step.target || kind === 'talk' && data.place === step.target;
      if (step.kind === 'work') match = kind === 'work' && target === step.target && data.place === 'cafe';
      if (step.kind === 'voices' && kind === 'talk' && step.targets.includes(target)) {
        if (!state.flags.includes(target)) { state.flags.push(target); this.notify(`Voices of Aurora · ${state.flags.length}/3`); progressed = true; }
        match = step.targets.every(x => state.flags.includes(x));
      }
      if (!match) continue;
      if (step.kind === 'repair' && !this.progress.repaired.includes(target)) this.progress.repaired.push(target);
      state.step++; progressed = true;
      if (state.step >= steps.length) this.complete(id);
      else this.notify(`Objective updated · ${steps[state.step].text}`);
    }
    if (progressed) { this.store.save(); this.onChange(); }
    return progressed;
  }
  complete(id) {
    const state = this.progress.missions[id], def = this.definition(id); if (!state || state.status !== 'active') return;
    state.status = 'completed';
    const cycle = def.repeatable ? (id === 'courier' ? this.progress.courierCycle++ : this.progress.jobCount++) : 0;
    this.store.reward(`mission:${id}:${cycle}`, def.reward, def.reputation);
    this.notify(`Completed · ${def.title}   +$${def.reward}   +${def.reputation} reputation`, 'success');
  }
  update(dt, playerPosition, canAct = true) {
    for (const [id, state] of Object.entries(this.progress.missions)) {
      if (state.status !== 'active') continue;
      const step = this.steps(id)[state.step]; if (!step) continue;
      if (step.kind === 'reach' && distanceXZ(playerPosition, poiPosition(step.target)) < 8) this.event('reach', step.target);
      if (id === 'cafe' && canAct) {
        state.remaining -= dt;
        if (state.remaining <= 0) { delete this.progress.missions.cafe; this.notify('The diner shift ended. Talk to Earl to try another shift.'); this.store.save(); this.onChange(); }
      }
    }
  }
  repairNear(position) {
    const state = this.progress.missions.repair; if (state?.status !== 'active') return null;
    const step = this.steps('repair')[state.step]; return step?.kind === 'repair' && distanceXZ(position, step.position) < 2.8 ? step : null;
  }
}
