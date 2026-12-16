import { midiToFreq, PROGRESSION } from "../core/music.js";

const CHORD_SECONDS = 6;
const VOLUME = 0.25;

export function createAmbient() {
  let ctx, master, timer;
  let muted = false;
  let chordIndex = 0;
  let nextTime = 0;

  function playChord(notes, when) {
    for (const note of notes) {
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.type = "sine";
      osc.frequency.value = midiToFreq(note);
      osc.detune.value = (Math.random() - 0.5) * 8; // desafinación mínima: suena más cálido

      // envolvente: sube despacio (ataque) y se apaga despacio (liberación)
      gain.gain.setValueAtTime(0, when);
      gain.gain.linearRampToValueAtTime(0.12, when + 1.5);
      gain.gain.linearRampToValueAtTime(0, when + CHORD_SECONDS + 1.5);

      osc.connect(gain).connect(master);
      osc.start(when);
      osc.stop(when + CHORD_SECONDS + 1.6);
    }
  }

  // programa los acordes con anticipación, usando el reloj del audio
  function schedule() {
    while (nextTime < ctx.currentTime + 12) {
      playChord(PROGRESSION[chordIndex % PROGRESSION.length], nextTime);
      nextTime += CHORD_SECONDS;
      chordIndex++;
    }
    timer = setTimeout(schedule, 4000);
  }

  return {
    start() {
      if (ctx) return;
      ctx = new AudioContext();
      master = ctx.createGain();
      master.gain.setValueAtTime(0, ctx.currentTime);
      master.gain.linearRampToValueAtTime(VOLUME, ctx.currentTime + 3); // entrada suave
      master.connect(ctx.destination);
      nextTime = ctx.currentTime + 0.1;
      schedule();
    },
    toggle() {
      muted = !muted;
      master.gain.setTargetAtTime(muted ? 0 : VOLUME, ctx.currentTime, 0.3);
      return muted;
    },
  };
}
