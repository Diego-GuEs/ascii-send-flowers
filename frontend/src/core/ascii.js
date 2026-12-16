import { clamp } from "./easing.js";

// de menos a más "tinta": cada carácter cubre más área del recuadro que el anterior
export const RAMP = " .:-=+*#%@";

// pesos de percepción humana: el verde pesa mucho más que el azul
export const luminance = (r, g, b) => (0.2126 * r + 0.7152 * g + 0.0722 * b) / 255;

// gamma < 1 aclara los tonos medios; sin ella un rojo oscuro casi no se vería
export function charFor(lum, ramp = RAMP, gamma = 0.6) {
  const boosted = clamp(lum) ** gamma;
  return ramp[Math.round(boosted * (ramp.length - 1))];
}
