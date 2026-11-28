import { describe, it, expect } from "vitest";
import { clamp, lerp, progress, easeOutCubic } from "../src/core/easing.js";

describe("easing", () => {
  it("clamp limita entre 0 y 1", () => {
    expect(clamp(-2)).toBe(0);
    expect(clamp(5)).toBe(1);
  });
  it("lerp interpola", () => {
    expect(lerp(0, 100, 0.25)).toBe(25);
  });
  it("progress mide el avance de una fase", () => {
    expect(progress(0.5, 1, 2)).toBe(0); // aún no empieza
    expect(progress(2, 1, 2)).toBe(0.5); // a la mitad
    expect(progress(9, 1, 2)).toBe(1);   // terminó
  });
  it("las curvas empiezan en 0 y terminan en 1", () => {
    expect(easeOutCubic(0)).toBe(0);
    expect(easeOutCubic(1)).toBe(1);
  });
});