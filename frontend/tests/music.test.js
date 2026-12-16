import { describe, it, expect } from "vitest";
import { midiToFreq, PROGRESSION } from "../src/core/music.js";

describe("music", () => {
  it("la 4 (nota 69) suena a 440 Hz", () => {
    expect(midiToFreq(69)).toBe(440);
  });
  it("subir 12 notas duplica la frecuencia (una octava)", () => {
    expect(midiToFreq(81)).toBeCloseTo(880);
  });
  it("el do central (nota 60) mide ~261.63 Hz", () => {
    expect(midiToFreq(60)).toBeCloseTo(261.63, 1);
  });
  it("cada acorde tiene notas válidas", () => {
    for (const chord of PROGRESSION) {
      expect(chord.length).toBeGreaterThan(0);
      for (const n of chord) expect(n).toBeGreaterThan(0);
    }
  });
});
