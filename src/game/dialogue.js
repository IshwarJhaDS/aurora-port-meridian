import { POIS, clockText } from '../world/util.js';

// Fixed lines are exported so tools/generate-audio.mjs can voice every one of them.
export const VOICES = {
  rosa: 'Those pier lamps went dark right after the big storm. Sam said he could fix them if someone carried his tools.',
  eli: 'The lights matter to people walking home after a late shift. A practical kindness goes a long way.',
  juno: 'I photographed a courier van near Grain Elevator No. 8. The clinic labels were swapped with a routine marina order.',
  sanjay: 'That clinic consignment never left the marina. The crate number is right, but the destination label is wrong. Tell Tess to check manifest 08.',
  tess: 'Elevator 8 logged the medicine consignment under the marina repair order. Check the paperwork by the service entrance.',
  mira: 'Start with Earl at the Bluebonnet Diner. Then meet folks at Oak Hollow Trade Days, up on Cemetery Hill, and down at the pier. They know what this town needs.'
};
export const GREETINGS = Object.freeze({ again: 'Hey there, good to see you again.', morning: 'Mornin’. Welcome to Aurora.', afternoon: 'Howdy! Good to meet you.', evening: 'Evenin’. Nice night for a walk.' });
export const LINES = Object.freeze({
  fleeing: 'Whoa! That was a little too close for comfort.',
  idle: 'Just heading between work and home. Always something going on around here.',
  later: 'Come back when you have a little more experience around town.',
  thanks: 'Thanks for helping.',
  rain: 'Storms roll in fast out here. I would stay off the low roads and wait under an awning until it passes.',
  evening: 'Folks are finishing their shifts. The pier looks pretty under the lights.',
  day: 'The diner, the clinic, the courier office and the marina keep this town running.',
  jobsFallback: 'Tess has delivery routes, Earl needs help at the diner, and Sam has repairs down at the marina.',
  weatherRain: 'Spring storms blow through quick. Take it slow on the wet roads.',
  weatherClear: 'Clear skies for now. From Water Tower Ridge you can see three counties.',
  askOthers: 'Ask Tess at the courier office or Sam at the boat works. They know what happened.',
  welcome: 'Well, thank you kindly. Nice to have another friendly face around here.',
  topics: 'You can ask me about work, directions, the weather, or the lights over the lake.',
  unknown: 'I mostly know this town and the places I work.'
});
const JOBS = { mira: ['arrival', 'voices', 'lights5'], leo: ['cafe'], tess: ['courier', 'shipment', 'lights4'], sanjay: ['repair', 'lights3'], juno: ['lookout', 'lights1'], eli: ['lights2'] };
export const jobsFor = id => JOBS[id] || [];

export class DialogueSystem {
  constructor(citizens, missions, store, { navigate = () => {}, changed = () => {} } = {}) {
    this.citizens = citizens; this.missions = missions; this.store = store; this.navigate = navigate; this.changed = changed; this.current = null;
  }
  open(agent, minutes, weather) {
    if (!agent) return null;
    this.close(); this.citizens.setTalking(agent.id, true);
    const count = this.store.state.conversations[agent.id] || 0;
    this.store.state.conversations[agent.id] = count + 1;
    const greeting = count ? GREETINGS.again : minutes < 720 ? GREETINGS.morning : minutes < 1080 ? GREETINGS.afternoon : GREETINGS.evening;
    this.current = { agent, minutes, weather, text: `${greeting} ${agent.line || (agent.state === 'Fleeing' ? LINES.fleeing : LINES.idle)}`, options: [] };
    this.missions.event('talk', agent.id, { place: agent.place }); this.menu(); this.changed(this.current); return this.current;
  }
  menu() {
    if (!this.current) return;
    const a = this.current.agent, options = [];
    for (const id of jobsFor(a.id)) {
      const def = this.missions.definition(id), state = this.store.state.missions[id];
      if (state?.status === 'completed' && !def.repeatable) continue;
      options.push({ id: `mission:${id}`, text: state?.status === 'active' ? `About “${def.title}”…` : `${def.category === 'WORK' ? 'Take a job' : 'Help out'} · ${def.title}`, disabled: !this.missions.unlocked(id) });
    }
    options.push({ id: 'local', text: 'What’s happening around here?' }, { id: 'directions', text: 'Point me toward somewhere useful.' }, { id: 'goodbye', text: 'See you around.' });
    this.current.options = options.slice(0, 6);
  }
  choose(id) {
    const current = this.current; if (!current) return;
    const option = current.options.find(x => x.id === id); if (!option || option.disabled) return;
    if (id === 'goodbye') { this.close(); return; }
    if (id.startsWith('mission:')) {
      const mission = id.slice(8), accepted = this.missions.accept(mission);
      current.text = accepted ? `${this.missions.definition(mission).description} ${this.missions.steps(mission)[this.store.state.missions[mission].step]?.text || LINES.thanks}` : LINES.later;
      if (accepted) this.missions.event('talk', current.agent.id, { place: current.agent.place });
    } else if (id === 'local') {
      current.text = VOICES[current.agent.id] || (current.weather.rain > .3 ? LINES.rain : `It is ${clockText(current.minutes)}. ${current.minutes > 1080 ? LINES.evening : LINES.day}`);
      this.missions.event('talk', current.agent.id, { place: current.agent.place });
    } else if (id === 'directions') {
      const p = POIS.find(p => p.id === (current.agent.place || 'plaza'));
      this.navigate(p.id); current.text = `${p.name} is marked on your map. ${p.description}`;
    }
    this.menu(); this.changed(current);
  }
  say(text) {
    if (!this.current) return;
    const input = text.trim().toLowerCase().slice(0, 200), a = this.current.agent;
    if (/\b(jobs?|work|money|shifts?|missions?|help)\b/.test(input)) {
      const id = JOBS[a.id]?.find(id => this.missions.unlocked(id));
      this.current.text = id ? `I can help you with “${this.missions.definition(id).title}”. Choose the job below and I will explain the next step.` : LINES.jobsFallback;
    } else if (/\b(weather|rain|storm|sun)\b/.test(input)) this.current.text = this.current.weather.rain > .3 ? LINES.weatherRain : LINES.weatherClear;
    else if (/\b(shipment|manifest|light|lights|harbor|marina|pier|lake|airship)\b/.test(input)) { this.current.text = VOICES[a.id] || LINES.askOthers; this.missions.event('talk', a.id, { place: a.place }); }
    else if (/\b(where|direction|map|cafe|diner|coffee|pie|clinic|cemetery|courthouse)\b/.test(input)) { this.choose('directions'); return; }
    else if (/\b(bye|goodbye|later)\b/.test(input)) { this.close(); return; }
    else if (/\b(hi|hello|hey|howdy|thanks|thank)\b/.test(input)) this.current.text = LINES.welcome;
    else this.current.text = `${a.line || LINES.unknown} ${LINES.topics}`;
    this.changed(this.current);
  }
  close() { if (this.current) this.citizens.setTalking(this.current.agent.id, false); this.current = null; this.changed(null); }
}
