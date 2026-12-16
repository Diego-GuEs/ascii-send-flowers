import { describe, it, expect } from "vitest";
import { luminance, charFor, RAMP } from "../src/core/ascii.js";

describe("ascii", () => {
  it("la luminancia va de 0 (negro) a 1 (blanco)", () => {
    expect(luminance(0, 0, 0)).toBe(0);
    expect(luminance(255, 255, 255)).toBeCloseTo(1);
  });
  it("el ojo ve el verde más brillante que el azul", () => {
    expect(luminance(0, 255, 0)).toBeGreaterThan(luminance(0, 0, 255));
  });
  it("negro es espacio y blanco es el carácter más denso", () => {
    expect(charFor(0)).toBe(" ");
    expect(charFor(1)).toBe(RAMP.at(-1));
  });
  it("valores fuera de rango no rompen nada", () => {
    expect(charFor(-5)).toBe(" ");
    expect(charFor(99)).toBe(RAMP.at(-1));
  });
});
